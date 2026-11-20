package com.taskflow.android.incidencias.ui

import android.content.Context
import android.net.Uri
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.incidencias.data.CrearIncidenciaDto
import com.taskflow.android.incidencias.data.IncidenciasRepository
import com.taskflow.android.incidencias.domain.CrearIncidenciaUseCase
import com.taskflow.android.tareas.data.TareaDto
import com.taskflow.android.tareas.data.TareasRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import okhttp3.MediaType
import okhttp3.MultipartBody
import okhttp3.RequestBody
import retrofit2.HttpException
import java.io.IOException
import javax.inject.Inject

@HiltViewModel
class CrearIncidenciaViewModel @Inject constructor(
    private val crearIncidenciaUseCase: CrearIncidenciaUseCase,
    private val repository: IncidenciasRepository,
    private val tareasRepository: TareasRepository
) : ViewModel() {

    private val _guardando = MutableStateFlow(false)
    val guardando: StateFlow<Boolean> = _guardando

    private val _creadaCorrectamente = MutableStateFlow(false)
    val creadaCorrectamente: StateFlow<Boolean> = _creadaCorrectamente

    private val _idIncidenciaCreada = MutableStateFlow<Int?>(null)
    val idIncidenciaCreada: StateFlow<Int?> = _idIncidenciaCreada

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error

    // --------------------------------------------------
    // TAREAS ASIGNADAS AL EMPLEADO
    // --------------------------------------------------

    private val _tareas =
        MutableStateFlow<List<TareaDto>>(emptyList())
    val tareas: StateFlow<List<TareaDto>> = _tareas

    private val _cargandoTareas = MutableStateFlow(false)
    val cargandoTareas: StateFlow<Boolean> = _cargandoTareas

    private val _errorTareas = MutableStateFlow<String?>(null)
    val errorTareas: StateFlow<String?> = _errorTareas

    fun cargarTareas(token: String) {
        if (_cargandoTareas.value) return

        viewModelScope.launch {
            _cargandoTareas.value = true
            _errorTareas.value = null

            try {
                // La API devuelve únicamente las tareas
                // asignadas al empleado autenticado.
                _tareas.value = tareasRepository.getTareas(token)

            } catch (e: Exception) {
                _tareas.value = emptyList()
                _errorTareas.value =
                    "No se pudieron cargar las tareas asignadas."

            } finally {
                _cargandoTareas.value = false
            }
        }
    }

    // --------------------------------------------------
    // CREAR INCIDENCIA
    // --------------------------------------------------

    fun crearIncidencia(
        token: String,
        titulo: String,
        descripcion: String,
        prioridad: String,
        idTarea: Int?,
        fotografiaUri: Uri?,
        context: Context
    ) {
        if (_guardando.value || _creadaCorrectamente.value) return

        val tituloLimpio = titulo.trim()
        val descripcionLimpia = descripcion.trim()

        if (tituloLimpio.isEmpty()) {
            _error.value = "Debes introducir un título."
            return
        }

        if (tituloLimpio.length > 200) {
            _error.value =
                "El título no puede superar los 200 caracteres."
            return
        }

        if (descripcionLimpia.isEmpty()) {
            _error.value = "Debes introducir una descripción."
            return
        }

        if (prioridad !in listOf("BAJA", "MEDIA", "ALTA")) {
            _error.value =
                "La prioridad seleccionada no es válida."
            return
        }

        // Validar que la tarea seleccionada está en
        // la lista recibida para el empleado.
        // La API vuelve a comprobar este permiso.
        if (idTarea != null &&
            _tareas.value.none { it.idTarea == idTarea }
        ) {
            _error.value =
                "La tarea seleccionada no está disponible."
            return
        }

        viewModelScope.launch {
            _guardando.value = true
            _error.value = null

            try {
                // 1. Crear la incidencia en SQL Server
                val dto = CrearIncidenciaDto(
                    titulo = tituloLimpio,
                    descripcion = descripcionLimpia,
                    prioridad = prioridad,
                    idTarea = idTarea
                )

                val incidenciaCreada = crearIncidenciaUseCase(
                    token = token,
                    dto = dto
                )

                val id = incidenciaCreada.idIncidencia
                _idIncidenciaCreada.value = id

                // 2. Subir fotografía, si se seleccionó
                if (fotografiaUri != null) {
                    try {
                        val parte = withContext(Dispatchers.IO) {
                            val resolver = context.contentResolver

                            val tipo = resolver.getType(fotografiaUri)
                                ?: "image/jpeg"

                            if (tipo !in listOf(
                                    "image/jpeg",
                                    "image/png",
                                    "image/webp"
                                )
                            ) {
                                throw IOException(
                                    "Formato de fotografía no permitido."
                                )
                            }

                            val bytes = resolver
                                .openInputStream(fotografiaUri)
                                ?.use { stream ->
                                    val limite = 5 * 1024 * 1024
                                    val buffer = ByteArray(limite + 1)
                                    var total = 0

                                    while (total < buffer.size) {
                                        val leidos = stream.read(
                                            buffer,
                                            total,
                                            buffer.size - total
                                        )

                                        if (leidos == -1) break

                                        total += leidos
                                    }

                                    if (total > limite) {
                                        throw IOException(
                                            "La fotografía supera los 5 MB."
                                        )
                                    }

                                    buffer.copyOf(total)
                                }
                                ?: throw IOException(
                                    "No se pudo leer la fotografía."
                                )

                            val extension = when (tipo) {
                                "image/png" -> "png"
                                "image/webp" -> "webp"
                                else -> "jpg"
                            }

                            @Suppress("DEPRECATION")
                            val cuerpo = RequestBody.create(
                                MediaType.parse(tipo),
                                bytes
                            )

                            MultipartBody.Part.createFormData(
                                "fotografia",
                                "incidencia.$extension",
                                cuerpo
                            )
                        }

                        repository.subirFotografia(
                            id = id,
                            token = token,
                            fotografia = parte
                        )

                    } catch (e: Exception) {
                        _error.value =
                            "La incidencia #$id se ha creado, " +
                                    "pero no se pudo adjuntar la fotografía. " +
                                    "Podrás añadirla posteriormente desde su detalle."

                        // Mantener el comportamiento existente.
                        _creadaCorrectamente.value = false
                        return@launch
                    }
                }

                _creadaCorrectamente.value = true

            } catch (e: HttpException) {
                _error.value =
                    "Error del servidor (${e.code()}). " +
                            "No se pudo crear la incidencia."

            } catch (e: IOException) {
                _error.value =
                    "No se pudo conectar con el servidor."

            } catch (e: Exception) {
                _error.value =
                    "Ha ocurrido un error al crear la incidencia."

            } finally {
                _guardando.value = false
            }
        }
    }
}

package com.taskflow.android.incidencias.ui

import android.content.Context
import android.net.Uri
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.incidencias.data.IncidenciaDto
import com.taskflow.android.incidencias.data.IncidenciasRepository
import com.taskflow.android.incidencias.domain.GetIncidenciaUseCase
import com.taskflow.android.tareas.data.TareaDto
import com.taskflow.android.tareas.data.TareasRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.CancellationException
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
class DetalleIncidenciaViewModel @Inject constructor(
    private val getIncidenciaUseCase: GetIncidenciaUseCase,
    private val repository: IncidenciasRepository,
    private val tareasRepository: TareasRepository
) : ViewModel() {

    // DATOS DE LA INCIDENCIA

    private val _incidencia = MutableStateFlow<IncidenciaDto?>(null)
    val incidencia: StateFlow<IncidenciaDto?> = _incidencia

    private val _cargando = MutableStateFlow(false)
    val cargando: StateFlow<Boolean> = _cargando

    // TAREAS RELACIONADAS

    private val _tareasDisponibles =
        MutableStateFlow<List<TareaDto>>(emptyList())

    val tareasDisponibles: StateFlow<List<TareaDto>> =
        _tareasDisponibles

    private val _guardandoTarea = MutableStateFlow(false)
    val guardandoTarea: StateFlow<Boolean> = _guardandoTarea

    // FOTOGRAFÍA

    private val _guardandoFotografia = MutableStateFlow(false)
    val guardandoFotografia: StateFlow<Boolean> =
        _guardandoFotografia

    private val _fotografia = MutableStateFlow<ByteArray?>(null)
    val fotografia: StateFlow<ByteArray?> = _fotografia

    // RESOLUCIÓN DE INCIDENCIAS

    private val _resolviendo = MutableStateFlow(false)
    val resolviendo: StateFlow<Boolean> = _resolviendo

    // MENSAJES Y ERRORES

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error

    private val _mensaje = MutableStateFlow<String?>(null)
    val mensaje: StateFlow<String?> = _mensaje

    // CARGAR INCIDENCIA

    fun cargarIncidencia(
        id: Int,
        token: String
    ) {
        viewModelScope.launch {
            _cargando.value = true
            _error.value = null
            _incidencia.value = null
            _fotografia.value = null

            try {
                val resultado = getIncidenciaUseCase(
                    id = id,
                    token = token
                )

                _incidencia.value = resultado

                if (!resultado.rutaFotografia.isNullOrBlank()) {
                    try {
                        _fotografia.value = withContext(Dispatchers.IO) {
                            repository.obtenerFotografia(id, token)
                        }
                    } catch (e: Exception) {
                        if (e is CancellationException) throw e

                        _error.value =
                            "La incidencia se ha cargado, pero no se pudo mostrar su fotografía."
                    }
                }

            } catch (e: HttpException) {
                _error.value = when (e.code()) {
                    401 -> "Tu sesión no es válida o ha caducado."
                    403 -> "No tienes permisos para consultar esta incidencia."
                    404 -> "La incidencia no existe o no tienes acceso a ella."
                    else -> "Error del servidor: ${e.code()}"
                }

            } catch (e: IOException) {
                _error.value =
                    "No se ha podido conectar con el servidor."

            } catch (e: CancellationException) {
                throw e

            } catch (e: Exception) {
                _error.value =
                    "Ha ocurrido un error al cargar la incidencia."

            } finally {
                _cargando.value = false
            }
        }
    }

    // CARGAR TAREAS DISPONIBLES

    fun cargarTareasDisponibles(token: String) {
        viewModelScope.launch {
            try {
                _tareasDisponibles.value =
                    tareasRepository.getTareas(token)

            } catch (e: CancellationException) {
                throw e

            } catch (e: Exception) {
                _tareasDisponibles.value = emptyList()
                _error.value =
                    "No se pudieron cargar las tareas disponibles."
            }
        }
    }

    // ACTUALIZAR TAREA RELACIONADA

    fun actualizarTareaRelacionada(
        id: Int,
        token: String,
        idTarea: Int?
    ) {
        if (_guardandoTarea.value) return

        if (_incidencia.value?.estado == "RESUELTA") {
            _error.value =
                "No puedes modificar una incidencia resuelta."
            return
        }

        viewModelScope.launch {
            _guardandoTarea.value = true
            _error.value = null
            _mensaje.value = null

            try {
                repository.actualizarTareaRelacionada(
                    id = id,
                    token = token,
                    idTarea = idTarea
                )

                // Recargar solo los datos de la incidencia.
                // Se conserva la fotografía cargada.
                _incidencia.value = getIncidenciaUseCase(
                    id = id,
                    token = token
                )

                _mensaje.value =
                    "Tarea relacionada actualizada correctamente."

            } catch (e: HttpException) {
                _error.value = when (e.code()) {
                    400 -> "La tarea seleccionada no es válida."
                    401 -> "Tu sesión no es válida o ha caducado."
                    403 -> "No tienes permisos para asociar esta tarea."
                    404 -> "La incidencia no existe o no tienes acceso a ella."
                    409 -> "No se puede modificar una incidencia resuelta."
                    else -> "Error del servidor: ${e.code()}"
                }

            } catch (e: IOException) {
                _error.value =
                    "No se ha podido conectar con el servidor."

            } catch (e: CancellationException) {
                throw e

            } catch (e: Exception) {
                _error.value =
                    "No se pudo actualizar la tarea relacionada."

            } finally {
                _guardandoTarea.value = false
            }
        }
    }

    // RESOLVER INCIDENCIA

    fun resolverIncidencia(
        id: Int,
        token: String,
        descripcionResolucion: String
    ) {
        if (_resolviendo.value) return

        if (descripcionResolucion.isBlank()) {
            _error.value =
                "Debes escribir una descripción de la resolución."
            return
        }

        if (_incidencia.value?.estado == "RESUELTA") {
            _error.value = "Esta incidencia ya está resuelta."
            return
        }

        viewModelScope.launch {
            _resolviendo.value = true
            _error.value = null
            _mensaje.value = null

            try {
                repository.resolverIncidencia(
                    id = id,
                    token = token,
                    descripcionResolucion = descripcionResolucion.trim()
                )

                // Actualizar la incidencia después de resolverla.
                // No borramos la fotografía que ya está cargada.
                _incidencia.value = getIncidenciaUseCase(
                    id = id,
                    token = token
                )

                _mensaje.value =
                    "Incidencia resuelta correctamente."

            } catch (e: HttpException) {
                _error.value = when (e.code()) {
                    400 -> "Los datos de resolución no son válidos."
                    401 -> "Tu sesión no es válida o ha caducado."
                    403 -> "No tienes permisos para resolver esta incidencia."
                    404 -> "La incidencia no existe."
                    409 -> "La incidencia no puede resolverse en su estado actual."
                    else -> "Error del servidor: ${e.code()}"
                }

            } catch (e: IOException) {
                _error.value =
                    "No se ha podido conectar con el servidor."

            } catch (e: CancellationException) {
                throw e

            } catch (e: Exception) {
                _error.value =
                    "No se pudo resolver la incidencia."

            } finally {
                _resolviendo.value = false
            }
        }
    }

    // SUBIR O SUSTITUIR FOTOGRAFÍA

    fun subirFotografia(
        id: Int,
        token: String,
        uri: Uri,
        context: Context
    ) {
        if (_guardandoFotografia.value) return

        viewModelScope.launch {
            _guardandoFotografia.value = true
            _error.value = null
            _mensaje.value = null

            try {
                val parte = withContext(Dispatchers.IO) {

                    val resolver = context.contentResolver
                    val tipo = resolver.getType(uri)
                        ?: throw IOException(
                            "No se reconoce el formato."
                        )

                    if (tipo !in listOf(
                            "image/jpeg",
                            "image/png",
                            "image/webp"
                        )
                    ) {
                        throw IOException(
                            "Formato de imagen no permitido."
                        )
                    }

                    val bytes = resolver.openInputStream(uri)?.use { stream ->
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

                        if (total == 0 || total > limite) {
                            throw IOException(
                                "La fotografía debe ocupar entre 1 byte y 5 MB."
                            )
                        }

                        buffer.copyOf(total)

                    } ?: throw IOException(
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

                _mensaje.value =
                    "Fotografía guardada correctamente."

                // Recargar los datos y la fotografía actualizada.
                cargarIncidencia(id, token)

            } catch (e: HttpException) {
                _error.value = when (e.code()) {
                    401 -> "Tu sesión no es válida o ha caducado."
                    403 -> "No tienes permisos para modificar esta incidencia."
                    404 -> "La incidencia no existe."
                    else -> "Error al subir la fotografía: ${e.code()}"
                }

            } catch (e: IOException) {
                _error.value =
                    "No se pudo leer o enviar la fotografía."

            } catch (e: CancellationException) {
                throw e

            } catch (e: Exception) {
                _error.value =
                    "No se pudo guardar la fotografía: ${e.message ?: "error desconocido"}"

            } finally {
                _guardandoFotografia.value = false
            }
        }
    }
}

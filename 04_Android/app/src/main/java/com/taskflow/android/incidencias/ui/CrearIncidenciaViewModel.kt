package com.taskflow.android.incidencias.ui

import android.content.Context
import android.net.Uri
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.incidencias.data.CrearIncidenciaDto
import com.taskflow.android.incidencias.data.IncidenciasRepository
import com.taskflow.android.incidencias.domain.CrearIncidenciaUseCase
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import okhttp3.MultipartBody
import okhttp3.MediaType
import okhttp3.RequestBody
import retrofit2.HttpException
import java.io.IOException
import javax.inject.Inject

@HiltViewModel
class CrearIncidenciaViewModel @Inject constructor(
    private val crearIncidenciaUseCase: CrearIncidenciaUseCase,
    private val repository: IncidenciasRepository
) : ViewModel() {

    private val _guardando = MutableStateFlow(false)
    val guardando: StateFlow<Boolean> = _guardando

    private val _creadaCorrectamente = MutableStateFlow(false)
    val creadaCorrectamente: StateFlow<Boolean> = _creadaCorrectamente

    private val _idIncidenciaCreada = MutableStateFlow<Int?>(null)
    val idIncidenciaCreada: StateFlow<Int?> = _idIncidenciaCreada

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error

    fun crearIncidencia(
        token: String,
        titulo: String,
        descripcion: String,
        prioridad: String,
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
            _error.value = "El título no puede superar los 200 caracteres."
            return
        }

        if (descripcionLimpia.isEmpty()) {
            _error.value = "Debes introducir una descripción."
            return
        }

        if (prioridad !in listOf("BAJA", "MEDIA", "ALTA")) {
            _error.value = "La prioridad seleccionada no es válida."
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
                    prioridad = prioridad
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

                        // No permitir crear otra incidencia duplicada.
                        _creadaCorrectamente.value = false
                        return@launch
                    }
                }

                _creadaCorrectamente.value = true

            } catch (e: HttpException) {
                _error.value =
                    "Error del servidor (${e.code()}). No se pudo crear la incidencia."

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

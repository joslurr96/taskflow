package com.taskflow.android.incidencias.ui

import android.content.Context
import android.net.Uri
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.incidencias.data.IncidenciaDto
import com.taskflow.android.incidencias.data.IncidenciasRepository
import com.taskflow.android.incidencias.domain.GetIncidenciaUseCase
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
class DetalleIncidenciaViewModel @Inject constructor(
    private val getIncidenciaUseCase: GetIncidenciaUseCase,
    private val repository: IncidenciasRepository
) : ViewModel() {

    private val _incidencia = MutableStateFlow<IncidenciaDto?>(null)
    val incidencia: StateFlow<IncidenciaDto?> = _incidencia

    private val _cargando = MutableStateFlow(false)
    val cargando: StateFlow<Boolean> = _cargando

    private val _guardandoFotografia = MutableStateFlow(false)
    val guardandoFotografia: StateFlow<Boolean> = _guardandoFotografia

    private val _fotografia = MutableStateFlow<ByteArray?>(null)
    val fotografia: StateFlow<ByteArray?> = _fotografia

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error

    private val _mensaje = MutableStateFlow<String?>(null)
    val mensaje: StateFlow<String?> = _mensaje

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
                _error.value = "No se ha podido conectar con el servidor."

            } catch (e: Exception) {
                _error.value = "Ha ocurrido un error al cargar la incidencia."

            } finally {
                _cargando.value = false
            }
        }
    }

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
                        ?: throw IOException("No se reconoce el formato.")

                    if (tipo !in listOf(
                            "image/jpeg",
                            "image/png",
                            "image/webp"
                        )
                    ) {
                        throw IOException("Formato de imagen no permitido.")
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
                    } ?: throw IOException("No se pudo leer la fotografía.")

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

                _mensaje.value = "Fotografía guardada correctamente."

                // Volver a consultar la incidencia y su fotografía.
                cargarIncidencia(id, token)

            } catch (e: Exception) {
                _error.value =
                    "No se pudo guardar la fotografía: ${e.message ?: "error desconocido"}"

            } finally {
                _guardandoFotografia.value = false
            }
        }
    }
}

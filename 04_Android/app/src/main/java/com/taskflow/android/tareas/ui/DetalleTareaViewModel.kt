package com.taskflow.android.tareas.ui

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.tareas.data.TareaDto
import com.taskflow.android.tareas.domain.GetTareaUseCase
import com.taskflow.android.tareas.domain.ActualizarEstadoTareaUseCase
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import retrofit2.HttpException
import java.io.IOException
import javax.inject.Inject

@HiltViewModel
class DetalleTareaViewModel @Inject constructor(
    private val getTareaUseCase: GetTareaUseCase,
    private val actualizarEstadoTareaUseCase: ActualizarEstadoTareaUseCase
) : ViewModel() {

    private val _tarea = MutableStateFlow<TareaDto?>(null)
    val tarea: StateFlow<TareaDto?> = _tarea

    private val _cargando = MutableStateFlow(false)
    val cargando: StateFlow<Boolean> = _cargando

    private val _guardando = MutableStateFlow(false)
    val guardando: StateFlow<Boolean> = _guardando

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error

    private val _mensaje = MutableStateFlow<String?>(null)
    val mensaje: StateFlow<String?> = _mensaje

    fun cargarTarea(id: Int, token: String) {

        viewModelScope.launch {

            _cargando.value = true
            _error.value = null
            _tarea.value = null

            try {
                _tarea.value = getTareaUseCase(id, token)

            } catch (e: HttpException) {
                _error.value = obtenerMensajeError(e)

            } catch (e: IOException) {
                _error.value = "No se ha podido conectar con el servidor."

            } catch (e: Exception) {
                _error.value = "Ha ocurrido un error al cargar la tarea."

            } finally {
                _cargando.value = false
            }
        }
    }

    fun actualizarEstado(
        id: Int,
        nuevoEstado: String,
        token: String
    ) {

        if (_guardando.value) return

        viewModelScope.launch {

            _guardando.value = true
            _error.value = null
            _mensaje.value = null

            try {
                // Enviar el nuevo estado a la API
                actualizarEstadoTareaUseCase(
                    id = id,
                    estado = nuevoEstado,
                    token = token
                )

                // Consultar de nuevo la tarea actualizada
                _tarea.value = getTareaUseCase(id, token)

                _mensaje.value = "Estado actualizado correctamente."

            } catch (e: HttpException) {
                _error.value = obtenerMensajeError(e)

            } catch (e: IOException) {
                _error.value = "No se ha podido conectar con el servidor."

            } catch (e: Exception) {
                _error.value = "Ha ocurrido un error al actualizar la tarea."

            } finally {
                _guardando.value = false
            }
        }
    }

    fun limpiarMensaje() {
        _mensaje.value = null
    }

    private fun obtenerMensajeError(e: HttpException): String {
        return when (e.code()) {
            400 -> "El estado seleccionado no es válido."
            401 -> "Tu sesión no es válida o ha caducado."
            403 -> "No tienes permisos para modificar esta tarea."
            404 -> "La tarea no existe o no tienes acceso a ella."
            else -> "Error del servidor: ${e.code()}"
        }
    }
}

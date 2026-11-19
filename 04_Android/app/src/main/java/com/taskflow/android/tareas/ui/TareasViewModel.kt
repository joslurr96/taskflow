package com.taskflow.android.tareas.ui

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.tareas.data.TareaDto
import com.taskflow.android.tareas.domain.GetTareasUseCase
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import retrofit2.HttpException
import java.io.IOException
import javax.inject.Inject

@HiltViewModel
class TareasViewModel @Inject constructor(
    private val getTareasUseCase: GetTareasUseCase
) : ViewModel() {

    private val _tareas = MutableStateFlow<List<TareaDto>>(emptyList())
    val tareas: StateFlow<List<TareaDto>> = _tareas

    private val _cargando = MutableStateFlow(false)
    val cargando: StateFlow<Boolean> = _cargando

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error

    fun cargarTareas(token: String) {

        viewModelScope.launch {

            _cargando.value = true
            _error.value = null

            try {
                _tareas.value = getTareasUseCase(token)

            } catch (e: HttpException) {
                _error.value = when (e.code()) {
                    401 -> "Tu sesión no es válida o ha caducado."
                    403 -> "No tienes permisos para consultar las tareas."
                    else -> "Error del servidor: ${e.code()}"
                }

            } catch (e: IOException) {
                _error.value = "No se ha podido conectar con el servidor."

            } catch (e: Exception) {
                _error.value = "Ha ocurrido un error al cargar las tareas."

            } finally {
                _cargando.value = false
            }
        }
    }
}

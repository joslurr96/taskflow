package com.taskflow.android.incidencias.ui

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.incidencias.data.IncidenciaDto
import com.taskflow.android.incidencias.domain.GetIncidenciasUseCase
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import retrofit2.HttpException
import java.io.IOException
import javax.inject.Inject

@HiltViewModel
class IncidenciasViewModel @Inject constructor(
    private val getIncidenciasUseCase: GetIncidenciasUseCase
) : ViewModel() {

    private val _incidencias =
        MutableStateFlow<List<IncidenciaDto>>(emptyList())

    val incidencias: StateFlow<List<IncidenciaDto>> = _incidencias

    private val _cargando = MutableStateFlow(false)
    val cargando: StateFlow<Boolean> = _cargando

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error

    fun cargarIncidencias(token: String) {

        viewModelScope.launch {

            _cargando.value = true
            _error.value = null

            try {
                _incidencias.value = getIncidenciasUseCase(token)

            } catch (e: HttpException) {
                _error.value = when (e.code()) {
                    401 -> "Tu sesión no es válida o ha caducado."
                    403 -> "No tienes permisos para consultar incidencias."
                    else -> "Error del servidor: ${e.code()}"
                }

            } catch (e: IOException) {
                _error.value = "No se ha podido conectar con el servidor."

            } catch (e: Exception) {
                _error.value = "Ha ocurrido un error al cargar las incidencias."

            } finally {
                _cargando.value = false
            }
        }
    }
}

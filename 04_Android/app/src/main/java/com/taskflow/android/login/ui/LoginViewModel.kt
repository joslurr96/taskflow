package com.taskflow.android.login.ui

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.taskflow.android.login.data.LoginResponseDto
import com.taskflow.android.login.domain.LoginUseCase
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch
import retrofit2.HttpException
import java.io.IOException
import javax.inject.Inject

@HiltViewModel
class LoginViewModel @Inject constructor(
    private val loginUseCase: LoginUseCase
) : ViewModel() {

    private val _cargando = MutableStateFlow(false)
    val cargando: StateFlow<Boolean> = _cargando.asStateFlow()

    private val _error = MutableStateFlow<String?>(null)
    val error: StateFlow<String?> = _error.asStateFlow()

    private val _usuario = MutableStateFlow<LoginResponseDto?>(null)
    val usuario: StateFlow<LoginResponseDto?> = _usuario.asStateFlow()

    fun login(correo: String, password: String) {

        if (correo.isBlank() || password.isBlank()) {
            _error.value = "Introduce el correo y la contraseña."
            return
        }

        viewModelScope.launch {

            _cargando.value = true
            _error.value = null
            _usuario.value = null

            try {
                val respuesta = loginUseCase(correo, password)

                if (respuesta.rol == "EMPLEADO" ||
                    respuesta.rol == "ADMINISTRADOR"
                ) {
                    _usuario.value = respuesta
                } else {
                    _error.value = "El usuario no tiene un rol válido."
                }


            } catch (e: HttpException) {

                _error.value = when (e.code()) {
                    401 -> "Correo o contraseña incorrectos."
                    else -> "Error del servidor (${e.code()})."
                }

            } catch (e: IOException) {

                _error.value =
                    "No se ha podido conectar con el servidor."

            } catch (e: Exception) {

                _error.value =
                    "Ha ocurrido un error inesperado."

            } finally {

                _cargando.value = false
            }
        }
    }
}
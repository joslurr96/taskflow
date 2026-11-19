package com.taskflow.android.login.data

import javax.inject.Inject

class LoginRepository @Inject constructor(
    private val authApiService: AuthApiService
) {

    suspend fun login(
        correo: String,
        password: String
    ): LoginResponseDto {

        val request = LoginRequestDto(
            correo = correo,
            password = password
        )

        return authApiService.login(request)
    }
}

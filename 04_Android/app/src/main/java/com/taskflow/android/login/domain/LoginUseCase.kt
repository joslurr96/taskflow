package com.taskflow.android.login.domain

import com.taskflow.android.login.data.LoginRepository
import com.taskflow.android.login.data.LoginResponseDto
import javax.inject.Inject

class LoginUseCase @Inject constructor(
    private val repository: LoginRepository
) {

    suspend operator fun invoke(
        correo: String,
        password: String
    ): LoginResponseDto {

        return repository.login(
            correo = correo.trim(),
            password = password
        )
    }
}

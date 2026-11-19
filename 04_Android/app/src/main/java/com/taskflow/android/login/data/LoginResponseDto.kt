package com.taskflow.android.login.data

data class LoginResponseDto(
    val idUsuario: Int,
    val nombre: String,
    val apellidos: String,
    val correo: String,
    val rol: String,
    val token: String
)

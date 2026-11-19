package com.taskflow.android.incidencias.data

data class CrearIncidenciaResponse(
    val idIncidencia: Int,
    val titulo: String,
    val estado: String,
    val prioridad: String,
    val idCreador: Int,
    val idResponsable: Int?,
    val idTarea: Int?
)

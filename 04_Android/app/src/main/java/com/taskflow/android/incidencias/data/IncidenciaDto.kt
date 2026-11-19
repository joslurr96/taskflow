package com.taskflow.android.incidencias.data

data class IncidenciaDto(
    val idIncidencia: Int,
    val titulo: String,
    val descripcion: String,
    val prioridad: String,
    val estado: String,
    val fechaCreacion: String,
    val idCreador: Int,
    val idResponsable: Int?,
    val idTarea: Int?,
    val fechaResolucion: String?,
    val descripcionResolucion: String?,
    val rutaFotografia: String?
)

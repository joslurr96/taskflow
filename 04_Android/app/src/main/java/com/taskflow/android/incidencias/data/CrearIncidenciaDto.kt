package com.taskflow.android.incidencias.data

data class CrearIncidenciaDto(
    val titulo: String,
    val descripcion: String,
    val prioridad: String = "MEDIA",
    val idResponsable: Int? = null,
    val idTarea: Int? = null,
    val rutaFotografia: String? = null
)

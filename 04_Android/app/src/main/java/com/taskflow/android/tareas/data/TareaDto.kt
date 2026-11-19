package com.taskflow.android.tareas.data

data class TareaDto(
    val idTarea: Int,
    val titulo: String,
    val descripcion: String?,
    val estado: String,
    val prioridad: String,
    val fechaCreacion: String,
    val idCreador: Int,
    val idAsignado: Int?,
    val area: String,
    val fechaInicioPrevista: String?,
    val fechaLimite: String?,
    val fechaFinalizacion: String?
)

package com.taskflow.android.tareas.data

import javax.inject.Inject

class TareasRepository @Inject constructor(
    private val apiService: TareasApiService
) {

    suspend fun getTareas(token: String): List<TareaDto> {
        return apiService.getTareas("Bearer $token")
    }

    suspend fun getTarea(
        id: Int,
        token: String
    ): TareaDto {
        return apiService.getTarea(id, "Bearer $token")
    }

    suspend fun actualizarEstado(
        id: Int,
        estado: String,
        token: String
    ) {
        val dto = ActualizarEstadoTareaDto(estado)

        apiService.actualizarEstado(
            id = id,
            token = "Bearer $token",
            dto = dto
        )
    }
}

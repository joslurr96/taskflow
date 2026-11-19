package com.taskflow.android.tareas.data

import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.Path
import retrofit2.http.Body
import retrofit2.http.PATCH

interface TareasApiService {

    @GET("api/tareas")
    suspend fun getTareas(
        @Header("Authorization") token: String
    ): List<TareaDto>

    @GET("api/tareas/{id}")
    suspend fun getTarea(
        @Path("id") id: Int,
        @Header("Authorization") token: String
    ): TareaDto


    @PATCH("api/tareas/{id}/estado")
    suspend fun actualizarEstado(
        @Path("id") id: Int,
        @Header("Authorization") token: String,
        @Body dto: ActualizarEstadoTareaDto
    )

}

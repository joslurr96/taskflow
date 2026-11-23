package com.taskflow.android.incidencias.data

import okhttp3.MultipartBody
import okhttp3.ResponseBody
import retrofit2.Response
import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.Multipart
import retrofit2.http.PATCH
import retrofit2.http.POST
import retrofit2.http.Part
import retrofit2.http.Path

interface IncidenciasApiService {

    // Obtener todas las incidencias accesibles para el usuario
    @GET("api/incidencias")
    suspend fun getIncidencias(
        @Header("Authorization") token: String
    ): List<IncidenciaDto>

    // Obtener el detalle de una incidencia
    @GET("api/incidencias/{id}")
    suspend fun getIncidencia(
        @Path("id") id: Int,
        @Header("Authorization") token: String
    ): IncidenciaDto

    // Crear una nueva incidencia
    @POST("api/incidencias")
    suspend fun crearIncidencia(
        @Header("Authorization") token: String,
        @Body dto: CrearIncidenciaDto
    ): Response<CrearIncidenciaResponse>

    // Resolver una incidencia indicando su descripción
    @PATCH("api/incidencias/{id}/resolver")
    suspend fun resolverIncidencia(
        @Path("id") id: Int,
        @Header("Authorization") token: String,
        @Body dto: ResolverIncidenciaDto
    ): Response<ResponseBody>

    // NUEVO: Asociar, cambiar o quitar la tarea relacionada
    @PATCH("api/incidencias/{id}/tarea")
    suspend fun actualizarTareaRelacionada(
        @Path("id") id: Int,
        @Header("Authorization") token: String,
        @Body dto: ActualizarTareaIncidenciaDto
    ): Response<ResponseBody>

    // Subir o sustituir la fotografía de una incidencia
    @Multipart
    @POST("api/incidencias/{id}/fotografia")
    suspend fun subirFotografia(
        @Path("id") id: Int,
        @Header("Authorization") token: String,
        @Part fotografia: MultipartBody.Part
    ): Response<ResponseBody>

    // Obtener la fotografía de una incidencia
    @GET("api/incidencias/{id}/fotografia")
    suspend fun obtenerFotografia(
        @Path("id") id: Int,
        @Header("Authorization") token: String
    ): Response<ResponseBody>
}

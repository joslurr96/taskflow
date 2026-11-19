package com.taskflow.android.incidencias.data

import okhttp3.MultipartBody
import okhttp3.ResponseBody
import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.Multipart
import retrofit2.http.POST
import retrofit2.http.Part
import retrofit2.http.Path

interface IncidenciasApiService {

    @GET("api/incidencias")
    suspend fun getIncidencias(
        @Header("Authorization") token: String
    ): List<IncidenciaDto>

    @GET("api/incidencias/{id}")
    suspend fun getIncidencia(
        @Path("id") id: Int,
        @Header("Authorization") token: String
    ): IncidenciaDto

    @POST("api/incidencias")
    suspend fun crearIncidencia(
        @Header("Authorization") token: String,
        @Body dto: CrearIncidenciaDto
    ): retrofit2.Response<CrearIncidenciaResponse>

    @Multipart
    @POST("api/incidencias/{id}/fotografia")
    suspend fun subirFotografia(
        @Path("id") id: Int,
        @Header("Authorization") token: String,
        @Part fotografia: MultipartBody.Part
    ): retrofit2.Response<ResponseBody>

    @GET("api/incidencias/{id}/fotografia")
    suspend fun obtenerFotografia(
        @Path("id") id: Int,
        @Header("Authorization") token: String
    ): retrofit2.Response<ResponseBody>
}

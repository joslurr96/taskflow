package com.taskflow.android.incidencias.data

import okhttp3.MultipartBody
import okhttp3.ResponseBody
import retrofit2.HttpException
import javax.inject.Inject

class IncidenciasRepository @Inject constructor(
    private val apiService: IncidenciasApiService
) {

    suspend fun getIncidencias(
        token: String
    ): List<IncidenciaDto> {

        return apiService.getIncidencias(
            "Bearer $token"
        )
    }

    suspend fun getIncidencia(
        id: Int,
        token: String
    ): IncidenciaDto {

        return apiService.getIncidencia(
            id = id,
            token = "Bearer $token"
        )
    }

    suspend fun crearIncidencia(
        token: String,
        dto: CrearIncidenciaDto
    ): CrearIncidenciaResponse {

        val respuesta = apiService.crearIncidencia(
            token = "Bearer $token",
            dto = dto
        )

        if (!respuesta.isSuccessful) {
            throw Exception(
                "Error al crear la incidencia: ${respuesta.code()}"
            )
        }

        return respuesta.body()
            ?: throw Exception(
                "La API no devolvió los datos de la incidencia creada."
            )
    }

    suspend fun subirFotografia(
        id: Int,
        token: String,
        fotografia: MultipartBody.Part
    ) {

        val respuesta = apiService.subirFotografia(
            id = id,
            token = "Bearer $token",
            fotografia = fotografia
        )

        if (!respuesta.isSuccessful) {
            throw Exception(
                "Error al subir la fotografía: ${respuesta.code()}"
            )
        }
    }

    suspend fun obtenerFotografia(
        id: Int,
        token: String
    ): ByteArray {

        val respuesta = apiService.obtenerFotografia(
            id = id,
            token = "Bearer $token"
        )

        if (!respuesta.isSuccessful) {
            throw Exception(
                "Error al obtener la fotografía: ${respuesta.code()}"
            )
        }

        val cuerpo: ResponseBody = respuesta.body()
            ?: throw Exception(
                "La API no devolvió ninguna fotografía."
            )

        return cuerpo.use {
            it.bytes()
        }
    }

    suspend fun resolverIncidencia(
        id: Int,
        token: String,
        descripcionResolucion: String
    ) {

        val respuesta = apiService.resolverIncidencia(
            id = id,
            token = "Bearer $token",
            dto = ResolverIncidenciaDto(
                descripcionResolucion = descripcionResolucion
            )
        )

        if (!respuesta.isSuccessful) {
            throw HttpException(respuesta)
        }
    }

    // NUEVO: Asociar, cambiar o quitar la tarea relacionada
    suspend fun actualizarTareaRelacionada(
        id: Int,
        token: String,
        idTarea: Int?
    ) {

        val respuesta = apiService.actualizarTareaRelacionada(
            id = id,
            token = "Bearer $token",
            dto = ActualizarTareaIncidenciaDto(
                idTarea = idTarea
            )
        )

        if (!respuesta.isSuccessful) {
            throw HttpException(respuesta)
        }
    }
}

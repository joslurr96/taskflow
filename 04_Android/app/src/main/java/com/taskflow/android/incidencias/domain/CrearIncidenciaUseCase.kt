package com.taskflow.android.incidencias.domain

import com.taskflow.android.incidencias.data.CrearIncidenciaDto
import com.taskflow.android.incidencias.data.CrearIncidenciaResponse
import com.taskflow.android.incidencias.data.IncidenciasRepository
import javax.inject.Inject

class CrearIncidenciaUseCase @Inject constructor(
    private val repository: IncidenciasRepository
) {

    suspend operator fun invoke(
        token: String,
        dto: CrearIncidenciaDto
    ): CrearIncidenciaResponse {

        return repository.crearIncidencia(
            token = token,
            dto = dto
        )
    }
}

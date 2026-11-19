package com.taskflow.android.incidencias.domain

import com.taskflow.android.incidencias.data.IncidenciaDto
import com.taskflow.android.incidencias.data.IncidenciasRepository
import javax.inject.Inject

class GetIncidenciaUseCase @Inject constructor(
    private val repository: IncidenciasRepository
) {

    suspend operator fun invoke(
        id: Int,
        token: String
    ): IncidenciaDto {

        return repository.getIncidencia(
            id = id,
            token = token
        )
    }
}

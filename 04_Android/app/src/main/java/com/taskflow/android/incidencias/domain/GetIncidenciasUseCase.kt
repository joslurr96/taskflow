package com.taskflow.android.incidencias.domain

import com.taskflow.android.incidencias.data.IncidenciaDto
import com.taskflow.android.incidencias.data.IncidenciasRepository
import javax.inject.Inject

class GetIncidenciasUseCase @Inject constructor(
    private val repository: IncidenciasRepository
) {

    suspend operator fun invoke(
        token: String
    ): List<IncidenciaDto> {

        return repository.getIncidencias(token)
    }
}

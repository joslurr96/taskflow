package com.taskflow.android.tareas.domain

import com.taskflow.android.tareas.data.TareasRepository
import javax.inject.Inject

class ActualizarEstadoTareaUseCase @Inject constructor(
    private val repository: TareasRepository
) {

    suspend operator fun invoke(
        id: Int,
        estado: String,
        token: String
    ) {
        repository.actualizarEstado(
            id = id,
            estado = estado,
            token = token
        )
    }
}

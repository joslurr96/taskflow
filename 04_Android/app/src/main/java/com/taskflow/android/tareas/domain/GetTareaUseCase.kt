package com.taskflow.android.tareas.domain

import com.taskflow.android.tareas.data.TareaDto
import com.taskflow.android.tareas.data.TareasRepository
import javax.inject.Inject

class GetTareaUseCase @Inject constructor(
    private val repository: TareasRepository
) {

    suspend operator fun invoke(
        id: Int,
        token: String
    ): TareaDto {
        return repository.getTarea(id, token)
    }
}

package com.taskflow.android.tareas.domain

import com.taskflow.android.tareas.data.TareaDto
import com.taskflow.android.tareas.data.TareasRepository
import javax.inject.Inject

class GetTareasUseCase @Inject constructor(
    private val repository: TareasRepository
) {

    suspend operator fun invoke(token: String): List<TareaDto> {
        return repository.getTareas(token)
    }
}

package com.taskflow.android.tareas.ui

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import com.taskflow.android.tareas.data.TareaDto
import androidx.compose.foundation.clickable

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun TareasScreen(
    token: String,
    onVolver: () -> Unit,
    onTareaClick: (Int) -> Unit,
    viewModel: TareasViewModel = hiltViewModel()
) {

    val tareas by viewModel.tareas.collectAsState()
    val cargando by viewModel.cargando.collectAsState()
    val error by viewModel.error.collectAsState()

    // Cargar las tareas al entrar en la pantalla
    LaunchedEffect(token) {
        viewModel.cargarTareas(token)
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text("Mis tareas") },
                navigationIcon = {
                    TextButton(onClick = onVolver) {
                        Text("Volver")
                    }
                }
            )
        }
    ) { paddingValues ->

        Box(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
        ) {

            when {
                cargando -> {
                    CircularProgressIndicator(
                        modifier = Modifier.align(Alignment.Center)
                    )
                }

                error != null -> {
                    Column(
                        modifier = Modifier
                            .align(Alignment.Center)
                            .padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally
                    ) {
                        Text(error ?: "Error desconocido")

                        Spacer(modifier = Modifier.height(16.dp))

                        Button(
                            onClick = { viewModel.cargarTareas(token) }
                        ) {
                            Text("Reintentar")
                        }
                    }
                }

                tareas.isEmpty() -> {
                    Text(
                        text = "No tienes tareas disponibles.",
                        modifier = Modifier.align(Alignment.Center)
                    )
                }

                else -> {
                    LazyColumn(
                        modifier = Modifier.fillMaxSize(),
                        contentPadding = PaddingValues(16.dp),
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {
                        items(
                            items = tareas,
                            key = { it.idTarea }
                        ) { tarea ->
                            TareaCard(
                                tarea = tarea,
                                onClick = { onTareaClick(tarea.idTarea) }
                            )
                        }
                    }
                }
            }
        }
    }
}

@Composable
fun TareaCard(
    tarea: TareaDto,
    onClick: () -> Unit
) {

    Card(
        modifier = Modifier
            .fillMaxWidth()
            .clickable { onClick() }
    ) {
        Column(
            modifier = Modifier.padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(8.dp)
        ) {

            Text(
                text = tarea.titulo,
                style = MaterialTheme.typography.titleLarge
            )

            Text(
                text = "Estado: ${tarea.estado}"
            )

            Text(
                text = "Prioridad: ${tarea.prioridad}"
            )

            Text(
                text = "Área: ${tarea.area}"
            )

            if (!tarea.descripcion.isNullOrBlank()) {
                HorizontalDivider()

                Text(
                    text = tarea.descripcion,
                    style = MaterialTheme.typography.bodyMedium
                )
            }
        }
    }
}

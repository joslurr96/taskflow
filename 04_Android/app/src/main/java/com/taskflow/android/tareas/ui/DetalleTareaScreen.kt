package com.taskflow.android.tareas.ui

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun DetalleTareaScreen(
    idTarea: Int,
    token: String,
    onVolver: () -> Unit,
    viewModel: DetalleTareaViewModel = hiltViewModel()
) {
    val tarea by viewModel.tarea.collectAsState()
    val cargando by viewModel.cargando.collectAsState()
    val guardando by viewModel.guardando.collectAsState()
    val error by viewModel.error.collectAsState()
    val mensaje by viewModel.mensaje.collectAsState()

    var estadoSeleccionado by remember { mutableStateOf("PENDIENTE") }
    var menuExpandido by remember { mutableStateOf(false) }

    val estados = listOf(
        "PENDIENTE",
        "EN PROGRESO",
        "COMPLETADA"
    )

    LaunchedEffect(idTarea, token) {
        viewModel.cargarTarea(idTarea, token)
    }

    LaunchedEffect(tarea?.estado) {
        tarea?.let {
            estadoSeleccionado = it.estado
        }
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text("Detalle de tarea") },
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

                tarea == null -> {
                    Column(
                        modifier = Modifier
                            .align(Alignment.Center)
                            .padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally
                    ) {
                        Text(error ?: "No se ha podido cargar la tarea.")

                        Spacer(modifier = Modifier.height(16.dp))

                        Button(
                            onClick = {
                                viewModel.cargarTarea(idTarea, token)
                            }
                        ) {
                            Text("Reintentar")
                        }
                    }
                }

                else -> {
                    val tareaActual = tarea!!

                    Column(
                        modifier = Modifier
                            .fillMaxSize()
                            .verticalScroll(rememberScrollState())
                            .padding(20.dp),
                        verticalArrangement = Arrangement.spacedBy(16.dp)
                    ) {

                        Text(
                            text = tareaActual.titulo,
                            style = MaterialTheme.typography.headlineMedium
                        )

                        HorizontalDivider()

                        DatoTarea("Estado actual", tareaActual.estado)
                        DatoTarea("Prioridad", tareaActual.prioridad)
                        DatoTarea("Área", tareaActual.area)

                        DatoTarea(
                            "Descripción",
                            tareaActual.descripcion ?: "Sin descripción"
                        )

                        HorizontalDivider()

                        Text(
                            text = "Actualizar estado",
                            style = MaterialTheme.typography.titleLarge
                        )

                        ExposedDropdownMenuBox(
                            expanded = menuExpandido,
                            onExpandedChange = {
                                if (!guardando) {
                                    menuExpandido = !menuExpandido
                                }
                            }
                        ) {
                            OutlinedTextField(
                                value = estadoSeleccionado,
                                onValueChange = {},
                                readOnly = true,
                                enabled = !guardando,
                                label = { Text("Nuevo estado") },
                                trailingIcon = {
                                    ExposedDropdownMenuDefaults.TrailingIcon(
                                        expanded = menuExpandido
                                    )
                                },
                                modifier = Modifier
                                    .fillMaxWidth()
                                    .menuAnchor(
                                        ExposedDropdownMenuAnchorType.PrimaryNotEditable
                                    )
                            )

                            ExposedDropdownMenu(
                                expanded = menuExpandido,
                                onDismissRequest = {
                                    menuExpandido = false
                                }
                            ) {
                                estados.forEach { estado ->
                                    DropdownMenuItem(
                                        text = { Text(estado) },
                                        onClick = {
                                            estadoSeleccionado = estado
                                            menuExpandido = false
                                        }
                                    )
                                }
                            }
                        }

                        Button(
                            onClick = {
                                viewModel.actualizarEstado(
                                    id = idTarea,
                                    nuevoEstado = estadoSeleccionado,
                                    token = token
                                )
                            },
                            modifier = Modifier.fillMaxWidth(),
                            enabled = !guardando &&
                                    estadoSeleccionado != tareaActual.estado
                        ) {
                            if (guardando) {
                                CircularProgressIndicator(
                                    modifier = Modifier.size(20.dp),
                                    strokeWidth = 2.dp
                                )
                            } else {
                                Text("Guardar estado")
                            }
                        }

                        if (mensaje != null) {
                            Text(
                                text = mensaje!!,
                                color = MaterialTheme.colorScheme.primary
                            )
                        }

                        if (error != null) {
                            Text(
                                text = error!!,
                                color = MaterialTheme.colorScheme.error
                            )
                        }

                        HorizontalDivider()

                        DatoTarea(
                            "Fecha de creación",
                            tareaActual.fechaCreacion
                        )

                        DatoTarea(
                            "Inicio previsto",
                            tareaActual.fechaInicioPrevista ?: "No establecido"
                        )

                        DatoTarea(
                            "Fecha límite",
                            tareaActual.fechaLimite ?: "No establecida"
                        )

                        DatoTarea(
                            "Fecha de finalización",
                            tareaActual.fechaFinalizacion ?: "No finalizada"
                        )

                        HorizontalDivider()

                        DatoTarea(
                            "ID de tarea",
                            tareaActual.idTarea.toString()
                        )

                        DatoTarea(
                            "ID del creador",
                            tareaActual.idCreador.toString()
                        )

                        DatoTarea(
                            "ID del empleado asignado",
                            tareaActual.idAsignado?.toString()
                                ?: "Sin asignar"
                        )
                    }
                }
            }
        }
    }
}

@Composable
private fun DatoTarea(
    etiqueta: String,
    valor: String
) {
    Column(
        verticalArrangement = Arrangement.spacedBy(4.dp)
    ) {
        Text(
            text = etiqueta,
            style = MaterialTheme.typography.labelLarge,
            color = MaterialTheme.colorScheme.primary
        )

        Text(
            text = valor,
            style = MaterialTheme.typography.bodyLarge
        )
    }
}

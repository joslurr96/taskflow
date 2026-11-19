package com.taskflow.android.incidencias.ui

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import com.taskflow.android.incidencias.data.IncidenciaDto

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun IncidenciasScreen(
    token: String,
    onVolver: () -> Unit,
    onIncidenciaClick: (Int) -> Unit,
    onNuevaIncidencia: () -> Unit,
    viewModel: IncidenciasViewModel = hiltViewModel()
) {

    val incidencias by viewModel.incidencias.collectAsState()
    val cargando by viewModel.cargando.collectAsState()
    val error by viewModel.error.collectAsState()

    LaunchedEffect(token) {
        viewModel.cargarIncidencias(token)
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = {
                    Text("Mis incidencias")
                },
                navigationIcon = {
                    TextButton(onClick = onVolver) {
                        Text("Volver")
                    }
                },
                actions = {
                    TextButton(
                        onClick = {
                            viewModel.cargarIncidencias(token)
                        },
                        enabled = !cargando
                    ) {
                        Text("Actualizar")
                    }
                }
            )
        },

        // Botón flotante para crear una incidencia
        floatingActionButton = {
            FloatingActionButton(
                onClick = onNuevaIncidencia
            ) {
                Text(
                    text = "+",
                    style = MaterialTheme.typography.headlineMedium
                )
            }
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

                        Text(
                            text = error ?: "Error desconocido",
                            color = MaterialTheme.colorScheme.error
                        )

                        Spacer(
                            modifier = Modifier.height(16.dp)
                        )

                        Button(
                            onClick = {
                                viewModel.cargarIncidencias(token)
                            }
                        ) {
                            Text("Reintentar")
                        }
                    }
                }

                incidencias.isEmpty() -> {
                    Text(
                        text = "No tienes incidencias registradas.",
                        modifier = Modifier.align(Alignment.Center)
                    )
                }

                else -> {
                    LazyColumn(
                        modifier = Modifier.fillMaxSize(),
                        contentPadding = PaddingValues(
                            start = 16.dp,
                            top = 16.dp,
                            end = 16.dp,
                            bottom = 88.dp
                        ),
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {

                        items(
                            items = incidencias,
                            key = { it.idIncidencia }
                        ) { incidencia ->

                            IncidenciaCard(
                                incidencia = incidencia,
                                onClick = {
                                    onIncidenciaClick(
                                        incidencia.idIncidencia
                                    )
                                }
                            )
                        }
                    }
                }
            }
        }
    }
}

@Composable
private fun IncidenciaCard(
    incidencia: IncidenciaDto,
    onClick: () -> Unit
) {

    Card(
        modifier = Modifier
            .fillMaxWidth()
            .clickable(onClick = onClick)
    ) {

        Column(
            modifier = Modifier.padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(8.dp)
        ) {

            Text(
                text = incidencia.titulo,
                style = MaterialTheme.typography.titleMedium
            )

            Text(
                text = "Estado: ${incidencia.estado}",
                style = MaterialTheme.typography.bodyMedium
            )

            Text(
                text = "Prioridad: ${incidencia.prioridad}",
                style = MaterialTheme.typography.bodyMedium
            )

            Text(
                text = incidencia.descripcion,
                style = MaterialTheme.typography.bodySmall,
                maxLines = 3
            )
        }
    }
}

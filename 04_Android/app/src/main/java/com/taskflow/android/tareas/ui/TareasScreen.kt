package com.taskflow.android.tareas.ui

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import com.taskflow.android.tareas.data.TareaDto

private val AzulMarinoLista = Color(0xFF071B3D)
private val AzulCorporativoLista = Color(0xFF244A8F)
private val FondoLista = Color(0xFFF3F6FB)
private val GrisLista = Color(0xFF64748B)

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

    LaunchedEffect(token) {
        viewModel.cargarTareas(token)
    }

    Scaffold(
        containerColor = FondoLista,
        topBar = {
            TopAppBar(
                title = {
                    Text(
                        text = "Mis tareas",
                        fontWeight = FontWeight.SemiBold
                    )
                },
                navigationIcon = {
                    TextButton(onClick = onVolver) {
                        Text(
                            text = "Volver",
                            color = Color.White
                        )
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = AzulMarinoLista,
                    titleContentColor = Color.White
                )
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
                        modifier = Modifier.align(Alignment.Center),
                        color = AzulCorporativoLista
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

                        Spacer(modifier = Modifier.height(16.dp))

                        Button(
                            onClick = {
                                viewModel.cargarTareas(token)
                            },
                            colors = ButtonDefaults.buttonColors(
                                containerColor = AzulCorporativoLista
                            )
                        ) {
                            Text("Reintentar")
                        }
                    }
                }

                tareas.isEmpty() -> {
                    Column(
                        modifier = Modifier
                            .align(Alignment.Center)
                            .padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally,
                        verticalArrangement = Arrangement.spacedBy(8.dp)
                    ) {
                        Text(
                            text = "No tienes tareas disponibles",
                            style = MaterialTheme.typography.titleMedium,
                            fontWeight = FontWeight.SemiBold,
                            color = AzulMarinoLista
                        )

                        Text(
                            text = "Las tareas que te asignen aparecerán aquí.",
                            style = MaterialTheme.typography.bodyMedium,
                            color = GrisLista
                        )
                    }
                }

                else -> {
                    LazyColumn(
                        modifier = Modifier.fillMaxSize(),
                        contentPadding = PaddingValues(
                            start = 16.dp,
                            end = 16.dp,
                            top = 8.dp,
                            bottom = 24.dp
                        ),
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {
                        item {
                            Text(
                                text = if (tareas.size == 1) {
                                    "1 tarea asignada"
                                } else {
                                    "${tareas.size} tareas asignadas"
                                },
                                style = MaterialTheme.typography.labelLarge,
                                color = GrisLista,
                                modifier = Modifier.padding(
                                    start = 4.dp,
                                    bottom = 4.dp
                                )
                            )
                        }

                        items(
                            items = tareas,
                            key = { it.idTarea }
                        ) { tarea ->
                            TareaCard(
                                tarea = tarea,
                                onClick = {
                                    onTareaClick(tarea.idTarea)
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
fun TareaCard(
    tarea: TareaDto,
    onClick: () -> Unit
) {
    Card(
        onClick = onClick,
        modifier = Modifier.fillMaxWidth(),
        shape = RoundedCornerShape(18.dp),
        colors = CardDefaults.cardColors(
            containerColor = Color.White
        ),
        elevation = CardDefaults.cardElevation(
            defaultElevation = 1.dp
        )
    ) {
        Column(
            modifier = Modifier.padding(18.dp),
            verticalArrangement = Arrangement.spacedBy(12.dp)
        ) {
            Text(
                text = tarea.titulo,
                style = MaterialTheme.typography.titleMedium,
                fontWeight = FontWeight.Bold,
                color = AzulMarinoLista
            )

            Row(
                horizontalArrangement = Arrangement.spacedBy(8.dp),
                modifier = Modifier.fillMaxWidth()
            ) {
                // ESTADO
                val colorEstado = when (tarea.estado) {
                    "COMPLETADA" -> Color(0xFFDCFCE7)
                    "PENDIENTE" -> Color(0xFFFFF3CD)
                    "EN PROGRESO", "EN PROCESO" -> Color(0xFFE0EDFF)
                    else -> Color(0xFFE2E8F0)
                }

                val textoEstado = when (tarea.estado) {
                    "COMPLETADA" -> Color(0xFF166534)
                    "PENDIENTE" -> Color(0xFF92400E)
                    "EN PROGRESO", "EN PROCESO" -> Color(0xFF244A8F)
                    else -> Color(0xFF475569)
                }

                EtiquetaListaTarea(
                    texto = tarea.estado,
                    fondo = colorEstado,
                    textoColor = textoEstado
                )

                // PRIORIDAD
                // Solo se muestra si la tarea no está completada.
                if (tarea.estado != "COMPLETADA") {

                    val colorPrioridad = when (tarea.prioridad) {
                        "ALTA" -> Color(0xFFFFE4E6)
                        "MEDIA" -> Color(0xFFFFF3CD)
                        "BAJA" -> Color(0xFFDCFCE7)
                        else -> Color(0xFFE2E8F0)
                    }

                    val textoPrioridad = when (tarea.prioridad) {
                        "ALTA" -> Color(0xFFB91C1C)
                        "MEDIA" -> Color(0xFF92400E)
                        "BAJA" -> Color(0xFF166534)
                        else -> Color(0xFF475569)
                    }

                    EtiquetaListaTarea(
                        texto = "PRIORIDAD ${tarea.prioridad}",
                        fondo = colorPrioridad,
                        textoColor = textoPrioridad
                    )
                }
            }

            HorizontalDivider(
                color = Color(0xFFE2E8F0)
            )

            Column(
                verticalArrangement = Arrangement.spacedBy(4.dp)
            ) {
                Text(
                    text = "Área",
                    style = MaterialTheme.typography.labelMedium,
                    color = AzulCorporativoLista
                )

                Text(
                    text = tarea.area,
                    style = MaterialTheme.typography.bodyMedium,
                    color = AzulMarinoLista
                )
            }

            if (!tarea.descripcion.isNullOrBlank()) {
                Text(
                    text = tarea.descripcion,
                    style = MaterialTheme.typography.bodyMedium,
                    color = GrisLista
                )
            }
        }
    }
}

@Composable
private fun EtiquetaListaTarea(
    texto: String,
    fondo: Color,
    textoColor: Color
) {
    Surface(
        color = fondo,
        shape = RoundedCornerShape(8.dp)
    ) {
        Text(
            text = texto,
            color = textoColor,
            style = MaterialTheme.typography.labelSmall,
            fontWeight = FontWeight.SemiBold,
            modifier = Modifier.padding(
                horizontal = 9.dp,
                vertical = 7.dp
            )
        )
    }
}

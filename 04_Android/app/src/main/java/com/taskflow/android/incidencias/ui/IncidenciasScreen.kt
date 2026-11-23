package com.taskflow.android.incidencias.ui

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
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import com.taskflow.android.incidencias.data.IncidenciaDto

private val AzulMarinoListaInc = Color(0xFF071B3D)
private val AzulCorporativoListaInc = Color(0xFF244A8F)
private val FondoListaInc = Color(0xFFF3F6FB)
private val GrisListaInc = Color(0xFF64748B)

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
    val titulosTareas by viewModel.titulosTareas.collectAsState()
    val cargando by viewModel.cargando.collectAsState()
    val error by viewModel.error.collectAsState()

    LaunchedEffect(token) {
        viewModel.cargarIncidencias(token)
    }

    Scaffold(
        containerColor = FondoListaInc,
        topBar = {
            TopAppBar(
                title = {
                    Text(
                        text = "Mis incidencias",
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
                actions = {
                    TextButton(
                        onClick = {
                            viewModel.cargarIncidencias(token)
                        },
                        enabled = !cargando
                    ) {
                        Text(
                            text = "Actualizar",
                            color = Color.White
                        )
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = AzulMarinoListaInc,
                    titleContentColor = Color.White
                )
            )
        },

        // Botón flotante para crear incidencias
        floatingActionButton = {
            FloatingActionButton(
                onClick = onNuevaIncidencia,
                containerColor = Color(0xFFDCE8FF),
                contentColor = AzulMarinoListaInc,
                shape = RoundedCornerShape(16.dp)
            ) {
                Text(
                    text = "+",
                    style = MaterialTheme.typography.headlineMedium,
                    fontWeight = FontWeight.Medium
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
                        modifier = Modifier.align(Alignment.Center),
                        color = AzulCorporativoListaInc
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
                                viewModel.cargarIncidencias(token)
                            },
                            colors = ButtonDefaults.buttonColors(
                                containerColor = AzulCorporativoListaInc
                            )
                        ) {
                            Text("Reintentar")
                        }
                    }
                }

                incidencias.isEmpty() -> {
                    Column(
                        modifier = Modifier
                            .align(Alignment.Center)
                            .padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally,
                        verticalArrangement = Arrangement.spacedBy(8.dp)
                    ) {
                        Text(
                            text = "No tienes incidencias registradas",
                            style = MaterialTheme.typography.titleMedium,
                            fontWeight = FontWeight.SemiBold,
                            color = AzulMarinoListaInc
                        )

                        Text(
                            text = "Puedes crear una nueva incidencia con el botón +.",
                            style = MaterialTheme.typography.bodyMedium,
                            color = GrisListaInc
                        )
                    }
                }

                else -> {
                    LazyColumn(
                        modifier = Modifier.fillMaxSize(),
                        contentPadding = PaddingValues(
                            start = 16.dp,
                            top = 8.dp,
                            end = 16.dp,
                            bottom = 88.dp
                        ),
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {
                        item {
                            Text(
                                text = if (incidencias.size == 1) {
                                    "1 incidencia registrada"
                                } else {
                                    "${incidencias.size} incidencias registradas"
                                },
                                style = MaterialTheme.typography.labelLarge,
                                color = GrisListaInc,
                                modifier = Modifier.padding(
                                    start = 4.dp,
                                    bottom = 4.dp
                                )
                            )
                        }

                        items(
                            items = incidencias,
                            key = { it.idIncidencia }
                        ) { incidencia ->
                            IncidenciaCard(
                                incidencia = incidencia,
                                tituloTarea = incidencia.idTarea?.let { titulosTareas[it] },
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
    tituloTarea: String?,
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
            // TÍTULO

            Text(
                text = incidencia.titulo,
                style = MaterialTheme.typography.titleMedium,
                fontWeight = FontWeight.Bold,
                color = AzulMarinoListaInc
            )

            // ESTADO Y PRIORIDAD

            Row(
                horizontalArrangement = Arrangement.spacedBy(8.dp),
                modifier = Modifier.fillMaxWidth()
            ) {
                val colorEstado = when (incidencia.estado) {
                    "RESUELTA" -> Color(0xFFDCFCE7)
                    "ABIERTA" -> Color(0xFFFFF3CD)
                    "EN PROCESO", "EN PROGRESO" -> Color(0xFFE0EDFF)
                    else -> Color(0xFFE2E8F0)
                }

                val textoEstado = when (incidencia.estado) {
                    "RESUELTA" -> Color(0xFF166534)
                    "ABIERTA" -> Color(0xFF92400E)
                    "EN PROCESO", "EN PROGRESO" -> Color(0xFF244A8F)
                    else -> Color(0xFF475569)
                }

                EtiquetaListaIncidencia(
                    texto = incidencia.estado,
                    fondo = colorEstado,
                    textoColor = textoEstado
                )

                // Ocultar prioridad cuando esté resuelta
                if (incidencia.estado != "RESUELTA") {

                    val colorPrioridad = when (incidencia.prioridad) {
                        "ALTA" -> Color(0xFFFFE4E6)
                        "MEDIA" -> Color(0xFFFFF3CD)
                        "BAJA" -> Color(0xFFDCFCE7)
                        else -> Color(0xFFE2E8F0)
                    }

                    val textoPrioridad = when (incidencia.prioridad) {
                        "ALTA" -> Color(0xFFB91C1C)
                        "MEDIA" -> Color(0xFF92400E)
                        "BAJA" -> Color(0xFF166534)
                        else -> Color(0xFF475569)
                    }

                    EtiquetaListaIncidencia(
                        texto = "PRIORIDAD ${incidencia.prioridad}",
                        fondo = colorPrioridad,
                        textoColor = textoPrioridad
                    )
                }
            }

            HorizontalDivider(
                color = Color(0xFFE2E8F0)
            )

            // DESCRIPCIÓN

            Text(
                text = incidencia.descripcion,
                style = MaterialTheme.typography.bodyMedium,
                color = GrisListaInc,
                maxLines = 3,
                overflow = TextOverflow.Ellipsis
            )

            if (incidencia.idTarea != null) {
                HorizontalDivider(color = Color(0xFFE2E8F0))

                Column(verticalArrangement = Arrangement.spacedBy(4.dp)) {
                    Text(
                        text = "Tarea relacionada",
                        style = MaterialTheme.typography.labelMedium,
                        color = AzulCorporativoListaInc
                    )
                    Text(
                        text = tituloTarea ?: "Tarea #${incidencia.idTarea}",
                        style = MaterialTheme.typography.bodyMedium,
                        fontWeight = FontWeight.Medium,
                        color = AzulMarinoListaInc
                    )
                }
            }
        }
    }
}

@Composable
private fun EtiquetaListaIncidencia(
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
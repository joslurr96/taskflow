package com.taskflow.android.tareas.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import java.time.LocalDate
import java.time.LocalDateTime
import java.time.format.DateTimeFormatter

private val AzulMarinoTarea = Color(0xFF071B3D)
private val AzulCorporativoTarea = Color(0xFF244A8F)
private val FondoTarea = Color(0xFFF3F6FB)
private val GrisTarea = Color(0xFF64748B)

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
        containerColor = FondoTarea,
        topBar = {
            TopAppBar(
                title = {
                    Text(
                        "Detalle de tarea",
                        fontWeight = FontWeight.SemiBold
                    )
                },
                navigationIcon = {
                    TextButton(onClick = onVolver) {
                        Text("Volver", color = AzulCorporativoTarea)
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = FondoTarea,
                    titleContentColor = AzulMarinoTarea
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
                        color = AzulCorporativoTarea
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
                            .padding(16.dp),
                        verticalArrangement = Arrangement.spacedBy(16.dp)
                    ) {

                        // INFORMACIÓN PRINCIPAL
                        Card(
                            modifier = Modifier.fillMaxWidth(),
                            shape = RoundedCornerShape(18.dp),
                            colors = CardDefaults.cardColors(
                                containerColor = Color.White
                            )
                        ) {
                            Column(
                                modifier = Modifier.padding(20.dp),
                                verticalArrangement = Arrangement.spacedBy(14.dp)
                            ) {
                                Text(
                                    text = tareaActual.titulo,
                                    style = MaterialTheme.typography.headlineSmall,
                                    fontWeight = FontWeight.Bold,
                                    color = AzulMarinoTarea
                                )

                                Row(
                                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                                ) {
                                    EtiquetaTarea(
                                        texto = tareaActual.estado,
                                        fondo = Color(0xFFE0EDFF),
                                        textoColor = AzulCorporativoTarea
                                    )

                                    EtiquetaTarea(
                                        texto = "PRIORIDAD ${tareaActual.prioridad}",
                                        fondo = when (tareaActual.prioridad) {
                                            "ALTA" -> Color(0xFFFFE4E6)
                                            "MEDIA" -> Color(0xFFFFF3CD)
                                            else -> Color(0xFFDCFCE7)
                                        },
                                        textoColor = when (tareaActual.prioridad) {
                                            "ALTA" -> Color(0xFFB91C1C)
                                            "MEDIA" -> Color(0xFF92400E)
                                            else -> Color(0xFF166534)
                                        }
                                    )
                                }

                                HorizontalDivider(color = Color(0xFFE2E8F0))

                                DatoTarea(
                                    "Área",
                                    tareaActual.area
                                )

                                DatoTarea(
                                    "Descripción",
                                    tareaActual.descripcion
                                        ?.takeIf { it.isNotBlank() }
                                        ?: "Sin descripción"
                                )
                            }
                        }

                        // ACTUALIZACIÓN DEL ESTADO
                        Card(
                            modifier = Modifier.fillMaxWidth(),
                            shape = RoundedCornerShape(18.dp),
                            colors = CardDefaults.cardColors(
                                containerColor = Color.White
                            )
                        ) {
                            Column(
                                modifier = Modifier.padding(20.dp),
                                verticalArrangement = Arrangement.spacedBy(16.dp)
                            ) {
                                Text(
                                    text = "Actualizar estado",
                                    style = MaterialTheme.typography.titleLarge,
                                    fontWeight = FontWeight.SemiBold,
                                    color = AzulMarinoTarea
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
                                        label = { Text("Nuevo estado", color = AzulCorporativoTarea) },
                                        textStyle = MaterialTheme.typography.bodyLarge.copy(
                                            color = AzulMarinoTarea,
                                            fontWeight = FontWeight.Medium
                                        ),
                                        colors = OutlinedTextFieldDefaults.colors(
                                            focusedTextColor = AzulMarinoTarea,
                                            unfocusedTextColor = AzulMarinoTarea,
                                            disabledTextColor = GrisTarea,
                                            focusedBorderColor = AzulCorporativoTarea,
                                            unfocusedBorderColor = GrisTarea,
                                            focusedLabelColor = AzulCorporativoTarea,
                                            unfocusedLabelColor = AzulCorporativoTarea,
                                            focusedTrailingIconColor = AzulCorporativoTarea,
                                            unfocusedTrailingIconColor = AzulCorporativoTarea
                                        ),
                                        trailingIcon = {
                                            ExposedDropdownMenuDefaults.TrailingIcon(
                                                expanded = menuExpandido
                                            )
                                        },
                                        shape = RoundedCornerShape(12.dp),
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
                                        },
                                        containerColor = Color.White
                                    ) {
                                        estados.forEach { estado ->
                                            DropdownMenuItem(
                                                text = {
                                                    Text(
                                                        text = estado,
                                                        color = AzulMarinoTarea,
                                                        fontWeight = FontWeight.Medium
                                                    )
                                                },
                                                colors = MenuDefaults.itemColors(
                                                    textColor = AzulMarinoTarea
                                                ),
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
                                    modifier = Modifier
                                        .fillMaxWidth()
                                        .height(50.dp),
                                    enabled = !guardando &&
                                            estadoSeleccionado != tareaActual.estado,
                                    shape = RoundedCornerShape(12.dp),
                                    colors = ButtonDefaults.buttonColors(
                                        containerColor = AzulCorporativoTarea
                                    )
                                ) {
                                    if (guardando) {
                                        CircularProgressIndicator(
                                            modifier = Modifier.size(20.dp),
                                            strokeWidth = 2.dp,
                                            color = Color.White
                                        )
                                    } else {
                                        Text("Guardar estado")
                                    }
                                }

                                if (mensaje != null) {
                                    Text(
                                        text = mensaje!!,
                                        color = Color(0xFF166534)
                                    )
                                }

                                if (error != null) {
                                    Text(
                                        text = error!!,
                                        color = MaterialTheme.colorScheme.error
                                    )
                                }
                            }
                        }

                        // FECHAS
                        Card(
                            modifier = Modifier.fillMaxWidth(),
                            shape = RoundedCornerShape(18.dp),
                            colors = CardDefaults.cardColors(
                                containerColor = Color.White
                            )
                        ) {
                            Column(
                                modifier = Modifier.padding(20.dp),
                                verticalArrangement = Arrangement.spacedBy(16.dp)
                            ) {
                                Text(
                                    text = "Fechas de la tarea",
                                    style = MaterialTheme.typography.titleLarge,
                                    fontWeight = FontWeight.SemiBold,
                                    color = AzulMarinoTarea
                                )

                                DatoTarea(
                                    "Fecha de creación",
                                    formatearFechaTarea(tareaActual.fechaCreacion)
                                )

                                DatoTarea(
                                    "Inicio previsto",
                                    formatearFechaTarea(
                                        tareaActual.fechaInicioPrevista,
                                        "No establecido"
                                    )
                                )

                                DatoTarea(
                                    "Fecha límite",
                                    formatearFechaTarea(
                                        tareaActual.fechaLimite,
                                        "No establecida"
                                    )
                                )

                                DatoTarea(
                                    "Fecha de finalización",
                                    formatearFechaTarea(
                                        tareaActual.fechaFinalizacion,
                                        "No finalizada"
                                    )
                                )
                            }
                        }

                        Spacer(modifier = Modifier.height(8.dp))
                    }
                }
            }
        }
    }
}

@Composable
private fun EtiquetaTarea(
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
            style = MaterialTheme.typography.labelMedium,
            fontWeight = FontWeight.SemiBold,
            modifier = Modifier.padding(
                horizontal = 10.dp,
                vertical = 7.dp
            )
        )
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
            style = MaterialTheme.typography.labelMedium,
            color = AzulCorporativoTarea
        )

        Text(
            text = valor,
            style = MaterialTheme.typography.bodyLarge,
            color = AzulMarinoTarea
        )
    }
}

private fun formatearFechaTarea(
    fecha: String?,
    valorVacio: String = "No disponible"
): String {
    if (fecha.isNullOrBlank()) return valorVacio

    return try {
        val fechaHora = LocalDateTime.parse(fecha)

        fechaHora.format(
            DateTimeFormatter.ofPattern("dd/MM/yyyy · HH:mm")
        )
    } catch (_: Exception) {
        try {
            val soloFecha = LocalDate.parse(fecha)

            soloFecha.format(
                DateTimeFormatter.ofPattern("dd/MM/yyyy")
            )
        } catch (_: Exception) {
            fecha
        }
    }
}
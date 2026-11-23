package com.taskflow.android.incidencias.ui

import android.graphics.BitmapFactory
import android.net.Uri
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import java.time.LocalDate
import java.time.LocalDateTime
import java.time.format.DateTimeFormatter

private val AzulMarinoInc = Color(0xFF071B3D)
private val AzulCorporativoInc = Color(0xFF244A8F)
private val FondoInc = Color(0xFFF3F6FB)
private val GrisInc = Color(0xFF64748B)
private val VerdeInc = Color(0xFF166534)

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun DetalleIncidenciaScreen(
    idIncidencia: Int,
    token: String,
    onVolver: () -> Unit,
    viewModel: DetalleIncidenciaViewModel = hiltViewModel()
) {
    val incidencia by viewModel.incidencia.collectAsState()
    val cargando by viewModel.cargando.collectAsState()
    val error by viewModel.error.collectAsState()
    val mensaje by viewModel.mensaje.collectAsState()
    val fotografia by viewModel.fotografia.collectAsState()
    val guardandoFotografia by viewModel.guardandoFotografia.collectAsState()
    val resolviendo by viewModel.resolviendo.collectAsState()
    val tareasDisponibles by viewModel.tareasDisponibles.collectAsState()
    val guardandoTarea by viewModel.guardandoTarea.collectAsState()

    var tareaSeleccionada by remember(idIncidencia) { mutableStateOf<Int?>(null) }
    var selectorTareaExpandido by remember { mutableStateOf(false) }
    var seleccionTareaModificada by remember(idIncidencia) { mutableStateOf(false) }

    LaunchedEffect(incidencia?.idTarea) {
        if (!seleccionTareaModificada || incidencia?.idTarea == tareaSeleccionada) {
            tareaSeleccionada = incidencia?.idTarea
            seleccionTareaModificada = false
        }
    }

    val context = LocalContext.current

    var descripcionParaResolver by rememberSaveable(idIncidencia) {
        mutableStateOf("")
    }

    var fotografiaSeleccionada by remember(idIncidencia) {
        mutableStateOf<Uri?>(null)
    }

    var subidaIniciada by remember(idIncidencia) {
        mutableStateOf(false)
    }

    val selectorFotografia = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.GetContent()
    ) { uri ->
        if (uri != null) {
            fotografiaSeleccionada = uri
            subidaIniciada = false
        }
    }

    LaunchedEffect(idIncidencia, token) {
        viewModel.cargarIncidencia(idIncidencia, token)
        viewModel.cargarTareasDisponibles(token)
    }

    LaunchedEffect(guardandoFotografia, error, subidaIniciada) {
        if (subidaIniciada && !guardandoFotografia && error != null) {
            subidaIniciada = false
        }
    }

    val imagenMostrada = remember(
        fotografiaSeleccionada,
        fotografia
    ) {
        try {
            if (fotografiaSeleccionada != null) {
                context.contentResolver
                    .openInputStream(fotografiaSeleccionada!!)
                    ?.use { stream ->
                        BitmapFactory.decodeStream(stream)
                    }
            } else {
                fotografia?.let { bytes ->
                    BitmapFactory.decodeByteArray(
                        bytes,
                        0,
                        bytes.size
                    )
                }
            }
        } catch (_: Exception) {
            null
        }
    }

    Scaffold(
        containerColor = FondoInc,
        topBar = {
            TopAppBar(
                title = {
                    Text(
                        text = "Detalle de incidencia",
                        fontWeight = FontWeight.SemiBold
                    )
                },
                navigationIcon = {
                    TextButton(
                        onClick = onVolver,
                        enabled = !guardandoFotografia && !resolviendo && !guardandoTarea
                    ) {
                        Text("Volver", color = AzulCorporativoInc)
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = FondoInc,
                    titleContentColor = AzulMarinoInc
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
                cargando && incidencia == null -> {
                    CircularProgressIndicator(
                        modifier = Modifier.align(Alignment.Center),
                        color = AzulCorporativoInc
                    )
                }

                incidencia == null -> {
                    Column(
                        modifier = Modifier
                            .align(Alignment.Center)
                            .padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally,
                        verticalArrangement = Arrangement.spacedBy(16.dp)
                    ) {
                        Text(
                            text = error
                                ?: "No se ha podido cargar la incidencia."
                        )

                        Button(
                            onClick = {
                                viewModel.cargarIncidencia(
                                    idIncidencia,
                                    token
                                )
                            },
                            colors = ButtonDefaults.buttonColors(
                                containerColor = AzulCorporativoInc
                            )
                        ) {
                            Text("Reintentar")
                        }
                    }
                }

                else -> {
                    val incidenciaActual = incidencia!!

                    Column(
                        modifier = Modifier
                            .fillMaxSize()
                            .verticalScroll(rememberScrollState())
                            .padding(16.dp),
                        verticalArrangement = Arrangement.spacedBy(16.dp)
                    ) {

                        // TARJETA PRINCIPAL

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
                                    text = incidenciaActual.titulo,
                                    style = MaterialTheme.typography.headlineSmall,
                                    fontWeight = FontWeight.Bold,
                                    color = AzulMarinoInc
                                )

                                Row(
                                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                                ) {
                                    val colorEstado = when (incidenciaActual.estado) {
                                        "RESUELTA" -> Color(0xFFDCFCE7)
                                        "ABIERTA" -> Color(0xFFFFF3CD)
                                        "EN PROCESO" -> Color(0xFFE0EDFF)
                                        else -> Color(0xFFE2E8F0)
                                    }

                                    val textoEstado = when (incidenciaActual.estado) {
                                        "RESUELTA" -> VerdeInc
                                        "ABIERTA" -> Color(0xFF92400E)
                                        "EN PROCESO" -> AzulCorporativoInc
                                        else -> GrisInc
                                    }

                                    EtiquetaIncidencia(
                                        texto = incidenciaActual.estado,
                                        fondo = colorEstado,
                                        textoColor = textoEstado
                                    )

                                    val colorPrioridad = when (incidenciaActual.prioridad) {
                                        "ALTA" -> Color(0xFFFFE4E6)
                                        "MEDIA" -> Color(0xFFFFF3CD)
                                        "BAJA" -> Color(0xFFDCFCE7)
                                        else -> Color(0xFFE2E8F0)
                                    }

                                    val textoPrioridad = when (incidenciaActual.prioridad) {
                                        "ALTA" -> Color(0xFFB91C1C)
                                        "MEDIA" -> Color(0xFF92400E)
                                        "BAJA" -> VerdeInc
                                        else -> GrisInc
                                    }

                                    EtiquetaIncidencia(
                                        texto = "PRIORIDAD ${incidenciaActual.prioridad}",
                                        fondo = colorPrioridad,
                                        textoColor = textoPrioridad
                                    )
                                }

                                HorizontalDivider(
                                    color = Color(0xFFE2E8F0)
                                )

                                DatoIncidencia(
                                    "Descripción",
                                    incidenciaActual.descripcion
                                )
                            }
                        }

                        // INFORMACIÓN GENERAL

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
                                    text = "Información general",
                                    style = MaterialTheme.typography.titleLarge,
                                    fontWeight = FontWeight.SemiBold,
                                    color = AzulMarinoInc
                                )

                                DatoIncidencia(
                                    "Fecha de creación",
                                    formatearFechaInc(
                                        incidenciaActual.fechaCreacion
                                    )
                                )

                                val tareaActual = tareasDisponibles.firstOrNull {
                                    it.idTarea == incidenciaActual.idTarea
                                }
                                DatoIncidencia(
                                    "Tarea relacionada",
                                    if (incidenciaActual.idTarea == null) {
                                        "Sin tarea relacionada"
                                    } else {
                                        tareaActual?.titulo ?: "Tarea #${incidenciaActual.idTarea}"
                                    }
                                )

                                if (incidenciaActual.estado != "RESUELTA") {
                                    HorizontalDivider(color = Color(0xFFE2E8F0))

                                    Text(
                                        text = "Cambiar tarea relacionada",
                                        style = MaterialTheme.typography.titleMedium,
                                        fontWeight = FontWeight.SemiBold,
                                        color = AzulMarinoInc
                                    )

                                    ExposedDropdownMenuBox(
                                        expanded = selectorTareaExpandido,
                                        onExpandedChange = {
                                            if (!guardandoTarea && !resolviendo && !guardandoFotografia) {
                                                selectorTareaExpandido = !selectorTareaExpandido
                                            }
                                        },
                                        modifier = Modifier.fillMaxWidth()
                                    ) {
                                        val nombreSeleccionado = if (tareaSeleccionada == null) {
                                            "Sin tarea relacionada"
                                        } else {
                                            tareasDisponibles.firstOrNull {
                                                it.idTarea == tareaSeleccionada
                                            }?.titulo ?: "Tarea #$tareaSeleccionada"
                                        }

                                        OutlinedTextField(
                                            value = nombreSeleccionado,
                                            onValueChange = {},
                                            readOnly = true,
                                            label = { Text("Seleccionar tarea") },
                                            trailingIcon = {
                                                ExposedDropdownMenuDefaults.TrailingIcon(
                                                    expanded = selectorTareaExpandido
                                                )
                                            },
                                            modifier = Modifier
                                                .fillMaxWidth()
                                                .menuAnchor(),
                                            enabled = !guardandoTarea && !resolviendo && !guardandoFotografia,
                                            shape = RoundedCornerShape(12.dp),
                                            textStyle = MaterialTheme.typography.bodyLarge.copy(
                                                color = AzulMarinoInc
                                            ),
                                            colors = OutlinedTextFieldDefaults.colors(
                                                focusedTextColor = AzulMarinoInc,
                                                unfocusedTextColor = AzulMarinoInc,
                                                disabledTextColor = AzulMarinoInc,
                                                focusedLabelColor = AzulCorporativoInc,
                                                unfocusedLabelColor = GrisInc,
                                                focusedBorderColor = AzulCorporativoInc,
                                                unfocusedBorderColor = GrisInc,
                                                focusedTrailingIconColor = AzulCorporativoInc,
                                                unfocusedTrailingIconColor = AzulMarinoInc
                                            )
                                        )

                                        ExposedDropdownMenu(
                                            expanded = selectorTareaExpandido,
                                            onDismissRequest = { selectorTareaExpandido = false },
                                            containerColor = Color.White
                                        ) {
                                            DropdownMenuItem(
                                                text = {
                                                    Text("Sin tarea relacionada", color = AzulMarinoInc)
                                                },
                                                onClick = {
                                                    tareaSeleccionada = null
                                                    seleccionTareaModificada = true
                                                    selectorTareaExpandido = false
                                                }
                                            )
                                            tareasDisponibles.forEach { tarea ->
                                                DropdownMenuItem(
                                                    text = {
                                                        Text(tarea.titulo, color = AzulMarinoInc)
                                                    },
                                                    onClick = {
                                                        tareaSeleccionada = tarea.idTarea
                                                        seleccionTareaModificada = true
                                                        selectorTareaExpandido = false
                                                    }
                                                )
                                            }
                                        }
                                    }

                                    Button(
                                        onClick = {
                                            viewModel.actualizarTareaRelacionada(
                                                id = idIncidencia,
                                                token = token,
                                                idTarea = tareaSeleccionada
                                            )
                                        },
                                        enabled = !guardandoTarea && !resolviendo &&
                                                !guardandoFotografia &&
                                                tareaSeleccionada != incidenciaActual.idTarea,
                                        modifier = Modifier.fillMaxWidth(),
                                        colors = ButtonDefaults.buttonColors(
                                            containerColor = AzulCorporativoInc,
                                            contentColor = Color.White
                                        )
                                    ) {
                                        if (guardandoTarea) {
                                            CircularProgressIndicator(
                                                modifier = Modifier.size(20.dp),
                                                strokeWidth = 2.dp,
                                                color = Color.White
                                            )
                                        } else {
                                            Text("Guardar asociación")
                                        }
                                    }
                                }
                            }
                        }

                        // RESOLUCIÓN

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
                                    text = "Resolución",
                                    style = MaterialTheme.typography.titleLarge,
                                    fontWeight = FontWeight.SemiBold,
                                    color = AzulMarinoInc
                                )

                                if (incidenciaActual.estado == "RESUELTA") {

                                    Surface(
                                        color = Color(0xFFDCFCE7),
                                        shape = RoundedCornerShape(10.dp)
                                    ) {
                                        Text(
                                            text = "Incidencia resuelta",
                                            color = VerdeInc,
                                            fontWeight = FontWeight.SemiBold,
                                            modifier = Modifier.padding(12.dp)
                                        )
                                    }

                                    DatoIncidencia(
                                        "Descripción de resolución",
                                        incidenciaActual.descripcionResolucion
                                            ?: "Sin descripción"
                                    )

                                    DatoIncidencia(
                                        "Fecha de resolución",
                                        formatearFechaInc(
                                            incidenciaActual.fechaResolucion,
                                            "No disponible"
                                        )
                                    )

                                } else {

                                    Text(
                                        text = "Describe cómo se ha solucionado la incidencia.",
                                        style = MaterialTheme.typography.bodyMedium,
                                        color = GrisInc
                                    )

                                    OutlinedTextField(
                                        value = descripcionParaResolver,
                                        onValueChange = {
                                            descripcionParaResolver = it
                                        },
                                        label = {
                                            Text("Descripción de la resolución")
                                        },
                                        placeholder = {
                                            Text("Ej.: Se ha sustituido el componente defectuoso y se ha comprobado su funcionamiento.")
                                        },
                                        modifier = Modifier.fillMaxWidth(),
                                        minLines = 3,
                                        maxLines = 6,
                                        enabled = !resolviendo && !guardandoFotografia,
                                        shape = RoundedCornerShape(12.dp),
                                        textStyle = MaterialTheme.typography.bodyLarge.copy(
                                            color = AzulMarinoInc
                                        ),
                                        colors = OutlinedTextFieldDefaults.colors(
                                            focusedBorderColor = AzulCorporativoInc,
                                            focusedLabelColor = AzulCorporativoInc
                                        )
                                    )

                                    Button(
                                        onClick = {
                                            viewModel.resolverIncidencia(
                                                id = idIncidencia,
                                                token = token,
                                                descripcionResolucion =
                                                    descripcionParaResolver
                                            )
                                        },
                                        enabled = !resolviendo &&
                                                !guardandoFotografia &&
                                                descripcionParaResolver.isNotBlank(),
                                        modifier = Modifier
                                            .fillMaxWidth()
                                            .height(50.dp),
                                        shape = RoundedCornerShape(12.dp),
                                        colors = ButtonDefaults.buttonColors(
                                            containerColor = AzulCorporativoInc
                                        )
                                    ) {
                                        if (resolviendo) {
                                            CircularProgressIndicator(
                                                modifier = Modifier.size(20.dp),
                                                strokeWidth = 2.dp,
                                                color = Color.White
                                            )
                                        } else {
                                            Text("Resolver incidencia")
                                        }
                                    }

                                    Text(
                                        text = "Puedes resolver incidencias asignadas a ti o creadas por ti sin otro responsable.",
                                        style = MaterialTheme.typography.bodySmall,
                                        color = GrisInc
                                    )
                                }
                            }
                        }

                        // FOTOGRAFÍA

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
                                    text = "Fotografía",
                                    style = MaterialTheme.typography.titleLarge,
                                    fontWeight = FontWeight.SemiBold,
                                    color = AzulMarinoInc
                                )

                                if (imagenMostrada != null) {
                                    Image(
                                        bitmap = imagenMostrada.asImageBitmap(),
                                        contentDescription =
                                            "Fotografía de la incidencia",
                                        modifier = Modifier
                                            .fillMaxWidth()
                                            .height(220.dp),
                                        contentScale = ContentScale.Fit
                                    )
                                } else {
                                    Text(
                                        text = if (
                                            incidenciaActual.rutaFotografia.isNullOrBlank()
                                        ) {
                                            "Sin fotografía adjunta"
                                        } else {
                                            "No se ha podido mostrar la fotografía."
                                        },
                                        color = GrisInc
                                    )
                                }

                                if (fotografiaSeleccionada != null) {
                                    Text(
                                        text = when {
                                            guardandoFotografia ->
                                                "Guardando la nueva fotografía..."

                                            subidaIniciada ->
                                                "Fotografía enviada. Vista previa actualizada."

                                            else ->
                                                "Vista previa de la nueva fotografía"
                                        },
                                        color = AzulCorporativoInc,
                                        style = MaterialTheme.typography.labelLarge
                                    )
                                }

                                OutlinedButton(
                                    onClick = {
                                        selectorFotografia.launch("image/*")
                                    },
                                    modifier = Modifier.fillMaxWidth(),
                                    enabled = !guardandoFotografia &&
                                            !cargando && !resolviendo,
                                    shape = RoundedCornerShape(12.dp)
                                ) {
                                    Text(
                                        when {
                                            fotografiaSeleccionada != null &&
                                                    !subidaIniciada ->
                                                "Elegir otra fotografía"

                                            incidenciaActual.rutaFotografia.isNullOrBlank() ->
                                                "Añadir fotografía"

                                            else ->
                                                "Sustituir fotografía"
                                        }
                                    )
                                }

                                if (
                                    fotografiaSeleccionada != null &&
                                    !subidaIniciada
                                ) {
                                    Button(
                                        onClick = {
                                            fotografiaSeleccionada?.let { uri ->
                                                subidaIniciada = true

                                                viewModel.subirFotografia(
                                                    id = idIncidencia,
                                                    token = token,
                                                    uri = uri,
                                                    context = context
                                                )
                                            }
                                        },
                                        modifier = Modifier.fillMaxWidth(),
                                        enabled = !guardandoFotografia &&
                                                !cargando && !resolviendo,
                                        colors = ButtonDefaults.buttonColors(
                                            containerColor = AzulCorporativoInc
                                        )
                                    ) {
                                        Text("Guardar fotografía")
                                    }

                                    TextButton(
                                        onClick = {
                                            fotografiaSeleccionada = null
                                            subidaIniciada = false
                                        },
                                        modifier = Modifier.fillMaxWidth(),
                                        enabled = !guardandoFotografia
                                    ) {
                                        Text("Cancelar cambio")
                                    }
                                }

                                if (guardandoFotografia) {
                                    Row(
                                        verticalAlignment = Alignment.CenterVertically,
                                        horizontalArrangement =
                                            Arrangement.spacedBy(12.dp)
                                    ) {
                                        CircularProgressIndicator(
                                            modifier = Modifier.size(24.dp),
                                            strokeWidth = 2.dp,
                                            color = AzulCorporativoInc
                                        )

                                        Text("Guardando fotografía...")
                                    }
                                }
                            }
                        }

                        // MENSAJES

                        if (mensaje != null) {
                            Surface(
                                color = Color(0xFFDCFCE7),
                                shape = RoundedCornerShape(12.dp),
                                modifier = Modifier.fillMaxWidth()
                            ) {
                                Text(
                                    text = mensaje ?: "",
                                    color = VerdeInc,
                                    modifier = Modifier.padding(16.dp)
                                )
                            }
                        }

                        if (error != null) {
                            Surface(
                                color = Color(0xFFFFE4E6),
                                shape = RoundedCornerShape(12.dp),
                                modifier = Modifier.fillMaxWidth()
                            ) {
                                Text(
                                    text = error ?: "",
                                    color = Color(0xFFB91C1C),
                                    modifier = Modifier.padding(16.dp)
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
private fun EtiquetaIncidencia(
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
                horizontal = 10.dp,
                vertical = 7.dp
            )
        )
    }
}

@Composable
private fun DatoIncidencia(
    etiqueta: String,
    valor: String
) {
    Column(
        verticalArrangement = Arrangement.spacedBy(4.dp)
    ) {
        Text(
            text = etiqueta,
            style = MaterialTheme.typography.labelMedium,
            color = AzulCorporativoInc
        )

        Text(
            text = valor,
            style = MaterialTheme.typography.bodyLarge,
            color = AzulMarinoInc
        )
    }
}

private fun formatearFechaInc(
    fecha: String?,
    valorVacio: String = "No disponible"
): String {
    if (fecha.isNullOrBlank()) return valorVacio

    return try {
        LocalDateTime.parse(fecha).format(
            DateTimeFormatter.ofPattern("dd/MM/yyyy · HH:mm")
        )
    } catch (_: Exception) {
        try {
            LocalDate.parse(fecha).format(
                DateTimeFormatter.ofPattern("dd/MM/yyyy")
            )
        } catch (_: Exception) {
            fecha
        }
    }
}
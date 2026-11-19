package com.taskflow.android.incidencias.ui

import android.graphics.BitmapFactory
import android.net.Uri
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel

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
    val fotografia by viewModel.fotografia.collectAsState()
    val guardandoFotografia by viewModel.guardandoFotografia.collectAsState()
    val mensaje by viewModel.mensaje.collectAsState()

    val context = LocalContext.current

    var fotografiaSeleccionada by remember(idIncidencia) {
        mutableStateOf<Uri?>(null)
    }

    var subidaIniciada by remember(idIncidencia) {
        mutableStateOf(false)
    }

    // Selector de fotografías
    val selectorFotografia = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.GetContent()
    ) { uri ->
        if (uri != null) {
            fotografiaSeleccionada = uri
            subidaIniciada = false
        }
    }

    // Cargar la incidencia
    LaunchedEffect(idIncidencia, token) {
        viewModel.cargarIncidencia(idIncidencia, token)
    }

    // Cuando termina correctamente la subida, mantenemos
    // la vista previa para evitar mostrar la fotografía antigua.
    // Si se produce un error, permitimos reintentar.
    LaunchedEffect(guardandoFotografia, error, subidaIniciada) {
        if (subidaIniciada && !guardandoFotografia && error != null) {
            subidaIniciada = false
        }
    }

    // La fotografía seleccionada tiene prioridad sobre
    // la que está almacenada en el servidor.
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
        } catch (e: Exception) {
            null
        }
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text("Detalle de incidencia") },
                navigationIcon = {
                    TextButton(
                        onClick = onVolver,
                        enabled = !guardandoFotografia
                    ) {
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
                cargando && incidencia == null -> {
                    CircularProgressIndicator(
                        modifier = Modifier.align(Alignment.Center)
                    )
                }

                incidencia == null -> {
                    Column(
                        modifier = Modifier
                            .align(Alignment.Center)
                            .padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally
                    ) {
                        Text(
                            text = error
                                ?: "No se ha podido cargar la incidencia."
                        )

                        Spacer(modifier = Modifier.height(16.dp))

                        Button(
                            onClick = {
                                viewModel.cargarIncidencia(
                                    idIncidencia,
                                    token
                                )
                            }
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
                            .padding(20.dp),
                        verticalArrangement = Arrangement.spacedBy(16.dp)
                    ) {

                        // DATOS PRINCIPALES

                        Text(
                            text = incidenciaActual.titulo,
                            style = MaterialTheme.typography.headlineMedium
                        )

                        HorizontalDivider()

                        DatoIncidencia(
                            "Estado",
                            incidenciaActual.estado
                        )

                        DatoIncidencia(
                            "Prioridad",
                            incidenciaActual.prioridad
                        )

                        DatoIncidencia(
                            "Descripción",
                            incidenciaActual.descripcion
                        )

                        HorizontalDivider()

                        // INFORMACIÓN GENERAL

                        Text(
                            text = "Información general",
                            style = MaterialTheme.typography.titleLarge
                        )

                        DatoIncidencia(
                            "Fecha de creación",
                            incidenciaActual.fechaCreacion
                        )

                        DatoIncidencia(
                            "ID de incidencia",
                            incidenciaActual.idIncidencia.toString()
                        )

                        DatoIncidencia(
                            "ID del creador",
                            incidenciaActual.idCreador.toString()
                        )

                        DatoIncidencia(
                            "ID del responsable",
                            incidenciaActual.idResponsable?.toString()
                                ?: "Sin asignar"
                        )

                        DatoIncidencia(
                            "Tarea relacionada",
                            incidenciaActual.idTarea?.toString()
                                ?: "Sin tarea relacionada"
                        )

                        HorizontalDivider()

                        // RESOLUCIÓN

                        Text(
                            text = "Resolución",
                            style = MaterialTheme.typography.titleLarge
                        )

                        DatoIncidencia(
                            "Descripción de resolución",
                            incidenciaActual.descripcionResolucion
                                ?: "Pendiente de resolución"
                        )

                        DatoIncidencia(
                            "Fecha de resolución",
                            incidenciaActual.fechaResolucion
                                ?: "No resuelta"
                        )

                        HorizontalDivider()

                        // FOTOGRAFÍA

                        Text(
                            text = "Fotografía",
                            style = MaterialTheme.typography.titleLarge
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
                                style = MaterialTheme.typography.bodyMedium
                            )
                        }

                        // Estado de la fotografía seleccionada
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
                                color = MaterialTheme.colorScheme.primary,
                                style = MaterialTheme.typography.labelLarge
                            )
                        }

                        // Elegir fotografía
                        OutlinedButton(
                            onClick = {
                                selectorFotografia.launch("image/*")
                            },
                            modifier = Modifier.fillMaxWidth(),
                            enabled = !guardandoFotografia && !cargando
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

                        // Guardar o cancelar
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
                                enabled = !guardandoFotografia && !cargando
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

                        // Indicador de subida
                        if (guardandoFotografia) {
                            Row(
                                verticalAlignment = Alignment.CenterVertically,
                                horizontalArrangement =
                                    Arrangement.spacedBy(12.dp)
                            ) {
                                CircularProgressIndicator(
                                    modifier = Modifier.size(24.dp),
                                    strokeWidth = 2.dp
                                )

                                Text("Guardando fotografía...")
                            }
                        }

                        // Confirmación
                        if (mensaje != null) {
                            Text(
                                text = mensaje ?: "",
                                color = MaterialTheme.colorScheme.primary,
                                style = MaterialTheme.typography.bodyMedium
                            )
                        }

                        // Errores
                        if (error != null) {
                            Text(
                                text = error ?: "",
                                color = MaterialTheme.colorScheme.error,
                                style = MaterialTheme.typography.bodyMedium
                            )
                        }
                    }
                }
            }
        }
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
            style = MaterialTheme.typography.labelLarge,
            color = MaterialTheme.colorScheme.primary
        )

        Text(
            text = valor,
            style = MaterialTheme.typography.bodyLarge
        )
    }
}

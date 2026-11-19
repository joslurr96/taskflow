package com.taskflow.android.incidencias.ui

import android.net.Uri
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.input.KeyboardCapitalization
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import android.graphics.BitmapFactory

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun CrearIncidenciaScreen(
    token: String,
    onVolver: () -> Unit,
    onIncidenciaCreada: () -> Unit,
    viewModel: CrearIncidenciaViewModel = hiltViewModel()
) {

    var titulo by rememberSaveable { mutableStateOf("") }
    var descripcion by rememberSaveable { mutableStateOf("") }
    var prioridad by rememberSaveable { mutableStateOf("MEDIA") }

    var fotografiaUri by rememberSaveable {
        mutableStateOf<Uri?>(null)
    }

    val context = LocalContext.current

    val selectorFotografia = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.GetContent()
    ) { uri ->
        fotografiaUri = uri
    }

    val guardando by viewModel.guardando.collectAsState()
    val creadaCorrectamente by viewModel.creadaCorrectamente.collectAsState()
    val error by viewModel.error.collectAsState()

    LaunchedEffect(creadaCorrectamente) {
        if (creadaCorrectamente) {
            onIncidenciaCreada()
        }
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text("Nueva incidencia") },
                navigationIcon = {
                    TextButton(
                        onClick = onVolver,
                        enabled = !guardando
                    ) {
                        Text("Volver")
                    }
                }
            )
        }
    ) { paddingValues ->

        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
                .padding(20.dp),
            verticalArrangement = Arrangement.spacedBy(16.dp)
        ) {

            Text(
                text = "Comunicar una incidencia",
                style = MaterialTheme.typography.headlineSmall
            )

            Text(
                text = "Describe el problema para que pueda ser gestionado.",
                style = MaterialTheme.typography.bodyMedium
            )

            OutlinedTextField(
                value = titulo,
                onValueChange = {
                    if (it.length <= 200) {
                        titulo = it
                    }
                },
                label = { Text("Título *") },
                modifier = Modifier.fillMaxWidth(),
                singleLine = true,
                enabled = !guardando,
                keyboardOptions = KeyboardOptions(
                    capitalization = KeyboardCapitalization.Sentences
                ),
                supportingText = {
                    Text("${titulo.length}/200 caracteres")
                }
            )

            OutlinedTextField(
                value = descripcion,
                onValueChange = {
                    descripcion = it
                },
                label = { Text("Descripción *") },
                modifier = Modifier
                    .fillMaxWidth()
                    .heightIn(min = 150.dp),
                minLines = 4,
                enabled = !guardando,
                keyboardOptions = KeyboardOptions(
                    capitalization = KeyboardCapitalization.Sentences
                )
            )

            Text(
                text = "Prioridad",
                style = MaterialTheme.typography.titleMedium
            )

            Column {
                listOf("BAJA", "MEDIA", "ALTA").forEach { opcion ->
                    Row(
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        RadioButton(
                            selected = prioridad == opcion,
                            onClick = {
                                prioridad = opcion
                            },
                            enabled = !guardando
                        )

                        Text(opcion)
                    }
                }
            }

            HorizontalDivider()

            Text(
                text = "Fotografía (opcional)",
                style = MaterialTheme.typography.titleMedium
            )

            Text(
                text = "Puedes adjuntar una imagen del problema.",
                style = MaterialTheme.typography.bodyMedium
            )

            OutlinedButton(
                onClick = {
                    selectorFotografia.launch("image/*")
                },
                modifier = Modifier.fillMaxWidth(),
                enabled = !guardando
            ) {
                Text(
                    if (fotografiaUri == null)
                        "Seleccionar fotografía"
                    else
                        "Cambiar fotografía"
                )
            }

            fotografiaUri?.let { uri ->

                val bitmap = remember(uri) {
                    try {
                        context.contentResolver
                            .openInputStream(uri)?.use { stream ->
                                BitmapFactory.decodeStream(stream)
                            }
                    } catch (e: Exception) {
                        null
                    }
                }

                if (bitmap != null) {
                    Image(
                        bitmap = bitmap.asImageBitmap(),
                        contentDescription = "Fotografía seleccionada",
                        modifier = Modifier
                            .fillMaxWidth()
                            .height(200.dp),
                        contentScale = ContentScale.Fit
                    )
                }

                TextButton(
                    onClick = {
                        fotografiaUri = null
                    },
                    enabled = !guardando
                ) {
                    Text("Quitar fotografía")
                }
            }

            HorizontalDivider()

            if (error != null) {
                Text(
                    text = error ?: "",
                    color = MaterialTheme.colorScheme.error,
                    style = MaterialTheme.typography.bodyMedium
                )
            }

            Button(
                onClick = {

                    viewModel.crearIncidencia(
                        token = token,
                        titulo = titulo,
                        descripcion = descripcion,
                        prioridad = prioridad,
                        fotografiaUri = fotografiaUri,
                        context = context
                    )

                },
                modifier = Modifier.fillMaxWidth(),
                enabled = !guardando && !creadaCorrectamente
            ) {
                if (guardando) {
                    CircularProgressIndicator(
                        modifier = Modifier.size(20.dp),
                        strokeWidth = 2.dp
                    )
                } else {
                    Text("Crear incidencia")
                }
            }
        }
    }
}

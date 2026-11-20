package com.taskflow.android.incidencias.ui

import android.graphics.BitmapFactory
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

    var idTareaSeleccionada by rememberSaveable {
        mutableStateOf<Int?>(null)
    }

    var desplegableTareasAbierto by remember {
        mutableStateOf(false)
    }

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

    val tareas by viewModel.tareas.collectAsState()
    val cargandoTareas by viewModel.cargandoTareas.collectAsState()
    val errorTareas by viewModel.errorTareas.collectAsState()

    // Cargar las tareas del empleado al abrir la pantalla.
    LaunchedEffect(token) {
        viewModel.cargarTareas(token)
    }

    LaunchedEffect(creadaCorrectamente) {
        if (creadaCorrectamente) {
            onIncidenciaCreada()
        }
    }

    val tareaSeleccionada = tareas.firstOrNull {
        it.idTarea == idTareaSeleccionada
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

            // --------------------------------------------------
            // TÍTULO
            // --------------------------------------------------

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

            // --------------------------------------------------
            // DESCRIPCIÓN
            // --------------------------------------------------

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

            // --------------------------------------------------
            // PRIORIDAD
            // --------------------------------------------------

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

            // --------------------------------------------------
            // TAREA RELACIONADA
            // --------------------------------------------------

            Text(
                text = "Tarea relacionada (opcional)",
                style = MaterialTheme.typography.titleMedium
            )

            Text(
                text = "Puedes asociar la incidencia a una de las tareas que tienes asignadas.",
                style = MaterialTheme.typography.bodyMedium
            )

            if (cargandoTareas) {
                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    CircularProgressIndicator(
                        modifier = Modifier.size(20.dp),
                        strokeWidth = 2.dp
                    )

                    Text("Cargando tareas...")
                }
            } else {

                ExposedDropdownMenuBox(
                    expanded = desplegableTareasAbierto,
                    onExpandedChange = {
                        if (!guardando && errorTareas == null) {
                            desplegableTareasAbierto = it
                        }
                    }
                ) {

                    OutlinedTextField(
                        value = tareaSeleccionada?.let {
                            "#${it.idTarea} - ${it.titulo}"
                        } ?: "Ninguna tarea",
                        onValueChange = {},
                        readOnly = true,
                        label = { Text("Seleccionar tarea") },
                        trailingIcon = {
                            ExposedDropdownMenuDefaults.TrailingIcon(
                                expanded = desplegableTareasAbierto
                            )
                        },
                        modifier = Modifier
                            .fillMaxWidth()
                            .menuAnchor(
                                ExposedDropdownMenuAnchorType.PrimaryNotEditable
                            ),
                        enabled = !guardando && errorTareas == null,
                        singleLine = true
                    )

                    ExposedDropdownMenu(
                        expanded = desplegableTareasAbierto,
                        onDismissRequest = {
                            desplegableTareasAbierto = false
                        }
                    ) {

                        DropdownMenuItem(
                            text = {
                                Text("Ninguna tarea")
                            },
                            onClick = {
                                idTareaSeleccionada = null
                                desplegableTareasAbierto = false
                            }
                        )

                        tareas.forEach { tarea ->
                            DropdownMenuItem(
                                text = {
                                    Column {
                                        Text(
                                            text = "#${tarea.idTarea} - ${tarea.titulo}"
                                        )

                                        Text(
                                            text = tarea.estado,
                                            style = MaterialTheme.typography.bodySmall
                                        )
                                    }
                                },
                                onClick = {
                                    idTareaSeleccionada = tarea.idTarea
                                    desplegableTareasAbierto = false
                                }
                            )
                        }
                    }
                }

                if (tareas.isEmpty() && errorTareas == null) {
                    Text(
                        text = "No tienes tareas asignadas. Puedes crear la incidencia sin asociarla a ninguna.",
                        style = MaterialTheme.typography.bodySmall
                    )
                }
            }

            if (errorTareas != null) {
                Text(
                    text = errorTareas ?: "",
                    color = MaterialTheme.colorScheme.error,
                    style = MaterialTheme.typography.bodyMedium
                )

                TextButton(
                    onClick = {
                        viewModel.cargarTareas(token)
                    },
                    enabled = !guardando && !cargandoTareas
                ) {
                    Text("Reintentar cargar tareas")
                }
            }

            HorizontalDivider()

            // --------------------------------------------------
            // FOTOGRAFÍA
            // --------------------------------------------------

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

            // --------------------------------------------------
            // ERRORES
            // --------------------------------------------------

            if (error != null) {
                Text(
                    text = error ?: "",
                    color = MaterialTheme.colorScheme.error,
                    style = MaterialTheme.typography.bodyMedium
                )
            }

            // --------------------------------------------------
            // GUARDAR INCIDENCIA
            // --------------------------------------------------

            Button(
                onClick = {
                    viewModel.crearIncidencia(
                        token = token,
                        titulo = titulo,
                        descripcion = descripcion,
                        prioridad = prioridad,
                        idTarea = idTareaSeleccionada,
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

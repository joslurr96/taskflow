package com.taskflow.android.main.ui

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import com.taskflow.android.login.data.LoginResponseDto

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun MainScreen(
    usuario: LoginResponseDto,
    onNavigateToTareas: () -> Unit,
    onNavigateToIncidencias: () -> Unit,
    onNavigateToPerfil: () -> Unit
) {
    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text("TaskFlow") }
            )
        }
    ) { paddingValues ->

        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .padding(24.dp),
            verticalArrangement = Arrangement.spacedBy(16.dp)
        ) {

            Text(
                text = "¡Hola, ${usuario.nombre}!",
                style = MaterialTheme.typography.headlineMedium
            )

            Text(
                text = "Bienvenido a TaskFlow",
                style = MaterialTheme.typography.bodyLarge
            )

            HorizontalDivider()

            Card(
                modifier = Modifier
                    .fillMaxWidth()
                    .clickable { onNavigateToTareas() }
            ) {
                Column(
                    modifier = Modifier.padding(20.dp)
                ) {
                    Text(
                        text = "Mis tareas",
                        style = MaterialTheme.typography.titleLarge
                    )

                    Spacer(modifier = Modifier.height(8.dp))

                    Text("Consulta y actualiza tus tareas.")
                }
            }

            Card(
                modifier = Modifier
                    .fillMaxWidth()
                    .clickable { onNavigateToIncidencias() }
            ) {
                Column(
                    modifier = Modifier.padding(20.dp)
                ) {
                    Text(
                        text = "Incidencias",
                        style = MaterialTheme.typography.titleLarge
                    )

                    Spacer(modifier = Modifier.height(8.dp))

                    Text("Consulta y comunica incidencias.")
                }
            }

            Card(
                modifier = Modifier
                    .fillMaxWidth()
                    .clickable { onNavigateToPerfil() }
            ) {
                Column(
                    modifier = Modifier.padding(20.dp)
                ) {
                    Text(
                        text = "Mi perfil",
                        style = MaterialTheme.typography.titleLarge
                    )

                    Spacer(modifier = Modifier.height(8.dp))

                    Text("Consulta tus datos personales.")
                }
            }
        }
    }
}

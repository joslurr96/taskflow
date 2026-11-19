package com.taskflow.android.perfil.ui

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import com.taskflow.android.login.data.LoginResponseDto

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun MiPerfilScreen(
    usuario: LoginResponseDto,
    onVolver: () -> Unit
) {
    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text("Mi perfil") },
                navigationIcon = {
                    TextButton(onClick = onVolver) {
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
                text = "${usuario.nombre} ${usuario.apellidos}",
                style = MaterialTheme.typography.headlineSmall
            )

            Text(
                text = "Información de tu cuenta",
                style = MaterialTheme.typography.bodyMedium,
                color = MaterialTheme.colorScheme.onSurfaceVariant
            )

            HorizontalDivider()

            DatoPerfil(
                etiqueta = "Nombre",
                valor = usuario.nombre
            )

            DatoPerfil(
                etiqueta = "Apellidos",
                valor = usuario.apellidos
            )

            DatoPerfil(
                etiqueta = "Correo electrónico",
                valor = usuario.correo
            )

            DatoPerfil(
                etiqueta = "Rol",
                valor = usuario.rol
            )

            DatoPerfil(
                etiqueta = "Identificador de usuario",
                valor = usuario.idUsuario.toString()
            )

            HorizontalDivider()

            Text(
                text = "Estos datos son gestionados por el administrador.",
                style = MaterialTheme.typography.bodySmall,
                color = MaterialTheme.colorScheme.onSurfaceVariant
            )
        }
    }
}

@Composable
private fun DatoPerfil(
    etiqueta: String,
    valor: String
) {
    OutlinedCard(
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(
            modifier = Modifier.padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(6.dp)
        ) {
            Text(
                text = etiqueta,
                style = MaterialTheme.typography.labelMedium,
                color = MaterialTheme.colorScheme.onSurfaceVariant
            )

            Text(
                text = valor,
                style = MaterialTheme.typography.bodyLarge
            )
        }
    }
}

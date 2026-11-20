package com.taskflow.android.perfil.ui

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import com.taskflow.android.login.data.LoginResponseDto

private val AzulMarinoPerfil = Color(0xFF071B3D)
private val AzulCorporativoPerfil = Color(0xFF244A8F)
private val FondoPerfil = Color(0xFFF3F6FB)
private val GrisPerfil = Color(0xFF64748B)

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun MiPerfilScreen(
    usuario: LoginResponseDto,
    onVolver: () -> Unit
) {
    Scaffold(
        containerColor = FondoPerfil,
        topBar = {
            TopAppBar(
                title = {
                    Text(
                        text = "Mi perfil",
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
                    containerColor = AzulMarinoPerfil,
                    titleContentColor = Color.White
                )
            )
        }
    ) { paddingValues ->

        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(16.dp)
        ) {

            // PRESENTACIÓN DEL USUARIO

            Card(
                modifier = Modifier.fillMaxWidth(),
                shape = RoundedCornerShape(18.dp),
                colors = CardDefaults.cardColors(
                    containerColor = Color.White
                )
            ) {
                Column(
                    modifier = Modifier.padding(20.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {

                    Text(
                        text = "${usuario.nombre} ${usuario.apellidos}",
                        style = MaterialTheme.typography.headlineSmall,
                        fontWeight = FontWeight.Bold,
                        color = AzulMarinoPerfil
                    )

                    Text(
                        text = "Información de tu cuenta",
                        style = MaterialTheme.typography.bodyMedium,
                        color = GrisPerfil
                    )

                    Surface(
                        color = Color(0xFFE0EDFF),
                        shape = RoundedCornerShape(8.dp)
                    ) {
                        Text(
                            text = usuario.rol,
                            style = MaterialTheme.typography.labelMedium,
                            fontWeight = FontWeight.SemiBold,
                            color = AzulCorporativoPerfil,
                            modifier = Modifier.padding(
                                horizontal = 12.dp,
                                vertical = 8.dp
                            )
                        )
                    }
                }
            }

            // DATOS PERSONALES

            Text(
                text = "Datos personales",
                style = MaterialTheme.typography.titleMedium,
                fontWeight = FontWeight.SemiBold,
                color = AzulMarinoPerfil,
                modifier = Modifier.padding(start = 4.dp)
            )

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

            // INFORMACIÓN ADICIONAL

            Card(
                modifier = Modifier.fillMaxWidth(),
                shape = RoundedCornerShape(18.dp),
                colors = CardDefaults.cardColors(
                    containerColor = Color(0xFFE8EFFA)
                )
            ) {
                Row(
                    modifier = Modifier.padding(16.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text(
                        text = "Estos datos son gestionados por el administrador.",
                        style = MaterialTheme.typography.bodySmall,
                        color = AzulCorporativoPerfil
                    )
                }
            }

            Spacer(modifier = Modifier.height(8.dp))
        }
    }
}

@Composable
private fun DatoPerfil(
    etiqueta: String,
    valor: String
) {
    Card(
        modifier = Modifier.fillMaxWidth(),
        shape = RoundedCornerShape(14.dp),
        colors = CardDefaults.cardColors(
            containerColor = Color.White
        ),
        elevation = CardDefaults.cardElevation(
            defaultElevation = 1.dp
        )
    ) {
        Column(
            modifier = Modifier.padding(18.dp),
            verticalArrangement = Arrangement.spacedBy(6.dp)
        ) {
            Text(
                text = etiqueta,
                style = MaterialTheme.typography.labelMedium,
                color = AzulCorporativoPerfil
            )

            Text(
                text = valor,
                style = MaterialTheme.typography.bodyLarge,
                fontWeight = FontWeight.Medium,
                color = AzulMarinoPerfil
            )
        }
    }
}

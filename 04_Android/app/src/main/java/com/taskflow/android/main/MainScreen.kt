package com.taskflow.android.main.ui

import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowForwardIos
import androidx.compose.material.icons.filled.Assignment
import androidx.compose.material.icons.filled.Person
import androidx.compose.material.icons.filled.ReportProblem
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import com.taskflow.android.R
import com.taskflow.android.login.data.LoginResponseDto

private val AzulMarinoMain = Color(0xFF071B3D)
private val AzulCorporativoMain = Color(0xFF244A8F)
private val FondoMain = Color(0xFFF3F6FB)
private val GrisMain = Color(0xFF64748B)

@Composable
fun MainScreen(
    usuario: LoginResponseDto,
    onNavigateToTareas: () -> Unit,
    onNavigateToIncidencias: () -> Unit,
    onNavigateToPerfil: () -> Unit
) {
    Scaffold(
        containerColor = FondoMain
    ) { paddingValues ->

        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
        ) {

            // CABECERA CORPORATIVA
            Column(
                modifier = Modifier
                    .fillMaxWidth()
                    .background(AzulMarinoMain)
                    .padding(
                        start = 22.dp,
                        end = 22.dp,
                        top = 28.dp,
                        bottom = 28.dp
                    ),
                verticalArrangement = Arrangement.spacedBy(20.dp)
            ) {

                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(12.dp)
                ) {

                    // LOGOTIPO ORIGINAL DE TASKFLOW
                    LogoCapasTaskFlow()

                    Column(
                        verticalArrangement = Arrangement.spacedBy(3.dp)
                    ) {
                        Text(
                            text = "TaskFlow",
                            style = MaterialTheme.typography.headlineSmall,
                            fontWeight = FontWeight.Bold,
                            color = Color.White
                        )

                        Text(
                            text = "Gestión de tareas e incidencias",
                            style = MaterialTheme.typography.bodySmall,
                            color = Color(0xFFBFD0E8)
                        )
                    }
                }

                HorizontalDivider(
                    color = Color(0xFF365071)
                )

                Column(
                    verticalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    Text(
                        text = "¡Hola, ${usuario.nombre}!",
                        style = MaterialTheme.typography.headlineMedium,
                        fontWeight = FontWeight.SemiBold,
                        color = Color.White
                    )

                    Text(
                        text = "Bienvenido a tu espacio de trabajo.",
                        style = MaterialTheme.typography.bodyMedium,
                        color = Color(0xFFD5E2F4)
                    )
                }
            }

            // ACCESOS PRINCIPALES
            Column(
                modifier = Modifier
                    .fillMaxWidth()
                    .padding(18.dp),
                verticalArrangement = Arrangement.spacedBy(14.dp)
            ) {

                Text(
                    text = "Tu espacio de trabajo",
                    style = MaterialTheme.typography.titleMedium,
                    fontWeight = FontWeight.SemiBold,
                    color = AzulMarinoMain,
                    modifier = Modifier.padding(
                        start = 4.dp,
                        top = 4.dp,
                        bottom = 4.dp
                    )
                )

                AccesoPrincipalCard(
                    titulo = "Mis tareas",
                    descripcion = "Consulta y actualiza tus tareas.",
                    icono = {
                        Icon(
                            imageVector = Icons.Default.Assignment,
                            contentDescription = null,
                            tint = AzulCorporativoMain
                        )
                    },
                    fondoIcono = Color(0xFFE0EDFF),
                    onClick = onNavigateToTareas
                )

                AccesoPrincipalCard(
                    titulo = "Incidencias",
                    descripcion = "Consulta y comunica incidencias.",
                    icono = {
                        Icon(
                            imageVector = Icons.Default.ReportProblem,
                            contentDescription = null,
                            tint = Color(0xFF92400E)
                        )
                    },
                    fondoIcono = Color(0xFFFFF3CD),
                    onClick = onNavigateToIncidencias
                )

                AccesoPrincipalCard(
                    titulo = "Mi perfil",
                    descripcion = "Consulta tus datos personales.",
                    icono = {
                        Icon(
                            imageVector = Icons.Default.Person,
                            contentDescription = null,
                            tint = Color(0xFF166534)
                        )
                    },
                    fondoIcono = Color(0xFFDCFCE7),
                    onClick = onNavigateToPerfil
                )

                Spacer(
                    modifier = Modifier.height(16.dp)
                )

                Text(
                    text = "TASKFLOW  •  GESTIÓN EMPRESARIAL",
                    style = MaterialTheme.typography.labelSmall,
                    color = GrisMain,
                    modifier = Modifier.align(
                        Alignment.CenterHorizontally
                    )
                )
            }
        }
    }
}

// LOGOTIPO PNG PARA LA CABECERA
@Composable
private fun LogoCapasTaskFlow() {

    Box(
        modifier = Modifier
            .size(58.dp)
            .clip(RoundedCornerShape(14.dp))
            .background(AzulCorporativoMain),
        contentAlignment = Alignment.Center
    ) {

        Image(
            painter = painterResource(
                id = R.drawable.taskflow_logo2
            ),
            contentDescription = "Logotipo de TaskFlow",
            modifier = Modifier
                .fillMaxSize()
                .padding(4.dp),
            contentScale = ContentScale.Fit
        )
    }
}

// TARJETAS DE ACCESO PRINCIPAL
@Composable
private fun AccesoPrincipalCard(
    titulo: String,
    descripcion: String,
    icono: @Composable () -> Unit,
    fondoIcono: Color,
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

        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(18.dp),
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.spacedBy(14.dp)
        ) {

            Box(
                modifier = Modifier
                    .size(52.dp)
                    .clip(RoundedCornerShape(14.dp))
                    .background(fondoIcono),
                contentAlignment = Alignment.Center
            ) {
                icono()
            }

            Column(
                modifier = Modifier.weight(1f),
                verticalArrangement = Arrangement.spacedBy(5.dp)
            ) {
                Text(
                    text = titulo,
                    style = MaterialTheme.typography.titleMedium,
                    fontWeight = FontWeight.SemiBold,
                    color = AzulMarinoMain
                )

                Text(
                    text = descripcion,
                    style = MaterialTheme.typography.bodySmall,
                    color = GrisMain
                )
            }

            Icon(
                imageVector = Icons.AutoMirrored.Filled.ArrowForwardIos,
                contentDescription = null,
                tint = Color(0xFF94A3B8),
                modifier = Modifier.size(17.dp)
            )
        }
    }
}

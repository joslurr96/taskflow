
package com.taskflow.android.login.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Email
import androidx.compose.material.icons.filled.Lock
import androidx.compose.material.icons.filled.Visibility
import androidx.compose.material.icons.filled.VisibilityOff
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.text.input.VisualTransformation
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.hilt.navigation.compose.hiltViewModel
import androidx.compose.foundation.Image
import com.taskflow.android.R

private val AzulMarino = Color(0xFF071B3D)
private val AzulCorporativo = Color(0xFF244A8F)
private val AzulElectrico = Color(0xFF1686E8)
private val FondoPantalla = Color(0xFFF3F6FB)
private val GrisTexto = Color(0xFF64748B)

@Composable
fun LoginScreen(
    viewModel: LoginViewModel = hiltViewModel()
) {
    var correo by rememberSaveable { mutableStateOf("") }
    var password by rememberSaveable { mutableStateOf("") }
    var mostrarPassword by rememberSaveable { mutableStateOf(false) }

    val cargando by viewModel.cargando.collectAsState()
    val error by viewModel.error.collectAsState()
    val usuario by viewModel.usuario.collectAsState()

    val formaCampos = RoundedCornerShape(14.dp)

    Column(
        modifier = Modifier
            .fillMaxSize()
            .background(FondoPantalla)
            .imePadding()
            .verticalScroll(rememberScrollState())
            .padding(horizontal = 28.dp, vertical = 32.dp),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Center
    ) {

        Spacer(modifier = Modifier.height(30.dp))

        // LOGOTIPO
        Box(
            modifier = Modifier
                .size(140.dp)
                .clip(RoundedCornerShape(30.dp))
                .background(AzulMarino),
            contentAlignment = Alignment.Center
        ) {
            Image(
                painter = painterResource(id = R.drawable.taskflow_app),
                contentDescription = "Mascota de TaskFlow",
                modifier = Modifier
                    .size(125.dp)
                    .padding(6.dp)
            )
        }

        Spacer(modifier = Modifier.height(24.dp))

        // NOMBRE DE LA APLICACIÓN
        Text(
            text = "TaskFlow",
            fontSize = 34.sp,
            fontWeight = FontWeight.Bold,
            color = AzulMarino
        )

        Spacer(modifier = Modifier.height(6.dp))

        Text(
            text = "Gestión de tareas e incidencias",
            fontSize = 14.sp,
            color = GrisTexto,
            textAlign = TextAlign.Center
        )

        Spacer(modifier = Modifier.height(42.dp))

        // TÍTULO DEL FORMULARIO
        Text(
            text = "Bienvenido",
            fontSize = 23.sp,
            fontWeight = FontWeight.SemiBold,
            color = AzulMarino,
            modifier = Modifier.fillMaxWidth()
        )

        Spacer(modifier = Modifier.height(6.dp))

        Text(
            text = "Inicia sesión para acceder a tus tareas",
            fontSize = 13.sp,
            color = GrisTexto,
            modifier = Modifier.fillMaxWidth()
        )

        Spacer(modifier = Modifier.height(24.dp))

        // CORREO ELECTRÓNICO
        OutlinedTextField(
            value = correo,
            onValueChange = { correo = it },
            label = { Text("Correo electrónico") },
            leadingIcon = {
                Icon(
                    imageVector = Icons.Default.Email,
                    contentDescription = null,
                    tint = AzulCorporativo
                )
            },
            keyboardOptions = KeyboardOptions(
                keyboardType = KeyboardType.Email
            ),
            singleLine = true,
            enabled = !cargando,
            shape = formaCampos,
            colors = OutlinedTextFieldDefaults.colors(
                focusedTextColor = AzulMarino,
                unfocusedTextColor = AzulMarino,
                disabledTextColor = GrisTexto,
                cursorColor = AzulCorporativo,
                focusedBorderColor = AzulCorporativo,
                focusedLabelColor = AzulCorporativo,
                unfocusedBorderColor = Color(0xFFCBD5E1),
                focusedContainerColor = Color.White,
                unfocusedContainerColor = Color.White
            ),
            modifier = Modifier.fillMaxWidth()
        )

        Spacer(modifier = Modifier.height(16.dp))

        // CONTRASEÑA
        OutlinedTextField(
            value = password,
            onValueChange = { password = it },
            label = { Text("Contraseña") },
            leadingIcon = {
                Icon(
                    imageVector = Icons.Default.Lock,
                    contentDescription = null,
                    tint = AzulCorporativo
                )
            },
            trailingIcon = {
                IconButton(
                    onClick = { mostrarPassword = !mostrarPassword }
                ) {
                    Icon(
                        imageVector = if (mostrarPassword)
                            Icons.Default.VisibilityOff
                        else
                            Icons.Default.Visibility,
                        contentDescription = if (mostrarPassword)
                            "Ocultar contraseña"
                        else
                            "Mostrar contraseña",
                        tint = GrisTexto
                    )
                }
            },
            visualTransformation = if (mostrarPassword)
                VisualTransformation.None
            else
                PasswordVisualTransformation(),
            keyboardOptions = KeyboardOptions(
                keyboardType = KeyboardType.Password
            ),
            singleLine = true,
            enabled = !cargando,
            shape = formaCampos,
            colors = OutlinedTextFieldDefaults.colors(
                focusedTextColor = AzulMarino,
                unfocusedTextColor = AzulMarino,
                disabledTextColor = GrisTexto,
                cursorColor = AzulCorporativo,
                focusedBorderColor = AzulCorporativo,
                focusedLabelColor = AzulCorporativo,
                unfocusedBorderColor = Color(0xFFCBD5E1),
                focusedContainerColor = Color.White,
                unfocusedContainerColor = Color.White
            ),
            modifier = Modifier.fillMaxWidth()
        )

        Spacer(modifier = Modifier.height(28.dp))

        // BOTÓN DE INICIO DE SESIÓN
        Button(
            onClick = {
                viewModel.login(correo, password)
            },
            enabled = !cargando,
            modifier = Modifier
                .fillMaxWidth()
                .height(54.dp),
            shape = RoundedCornerShape(14.dp),
            colors = ButtonDefaults.buttonColors(
                containerColor = AzulCorporativo,
                contentColor = Color.White,
                disabledContainerColor = AzulCorporativo.copy(alpha = 0.5f)
            )
        ) {
            if (cargando) {
                CircularProgressIndicator(
                    modifier = Modifier.size(24.dp),
                    strokeWidth = 2.dp,
                    color = Color.White
                )
            } else {
                Text(
                    text = "Iniciar sesión",
                    fontSize = 16.sp,
                    fontWeight = FontWeight.SemiBold
                )
            }
        }

        // MENSAJES DE ERROR
        if (error != null) {
            Spacer(modifier = Modifier.height(16.dp))

            Text(
                text = error!!,
                color = MaterialTheme.colorScheme.error,
                textAlign = TextAlign.Center
            )
        }

        // MENSAJE DE BIENVENIDA
        if (usuario != null) {
            Spacer(modifier = Modifier.height(20.dp))

            Text(
                text = "¡Bienvenido, ${usuario!!.nombre}!",
                color = AzulCorporativo,
                fontWeight = FontWeight.Medium,
                textAlign = TextAlign.Center
            )
        }

        Spacer(modifier = Modifier.height(42.dp))

        HorizontalDivider(
            color = Color(0xFFDCE3ED)
        )

        Spacer(modifier = Modifier.height(18.dp))

        Text(
            text = "TASKFLOW  •  ACCESO EMPLEADOS",
            fontSize = 10.sp,
            fontWeight = FontWeight.Medium,
            letterSpacing = 1.3.sp,
            color = GrisTexto,
            textAlign = TextAlign.Center
        )

        Spacer(modifier = Modifier.height(12.dp))
    }
}

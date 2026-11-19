package com.taskflow.android

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController

import com.taskflow.android.login.ui.LoginScreen
import com.taskflow.android.login.ui.LoginViewModel
import com.taskflow.android.main.ui.MainScreen
import com.taskflow.android.ui.theme.TaskFlowTheme

import com.taskflow.android.tareas.ui.TareasScreen
import com.taskflow.android.tareas.ui.DetalleTareaScreen

import com.taskflow.android.incidencias.ui.IncidenciasScreen
import com.taskflow.android.incidencias.ui.DetalleIncidenciaScreen
import com.taskflow.android.incidencias.ui.CrearIncidenciaScreen

import dagger.hilt.android.AndroidEntryPoint
import com.taskflow.android.perfil.ui.MiPerfilScreen

@AndroidEntryPoint
class MainActivity : ComponentActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        setContent {
            TaskFlowTheme {
                TaskFlowAppContent()
            }
        }
    }
}

@Composable
fun TaskFlowAppContent() {

    val navController = rememberNavController()

    val loginViewModel: LoginViewModel = hiltViewModel()
    val usuario by loginViewModel.usuario.collectAsState()

    // Navegar automáticamente después del login
    LaunchedEffect(usuario) {

        if (usuario != null) {

            navController.navigate("main") {
                popUpTo("login") {
                    inclusive = true
                }
                launchSingleTop = true
            }
        }
    }

    NavHost(
        navController = navController,
        startDestination = "login"
    ) {

        // LOGIN
        composable("login") {
            LoginScreen(viewModel = loginViewModel)
        }

        // PANTALLA PRINCIPAL
        composable("main") {

            usuario?.let { usuarioActual ->

                MainScreen(
                    usuario = usuarioActual,

                    onNavigateToTareas = {
                        navController.navigate("tareas")
                    },

                    onNavigateToIncidencias = {
                        navController.navigate("incidencias")
                    },

                    onNavigateToPerfil = {
                        navController.navigate("perfil")
                    }
                )
            }
        }

        // LISTADO DE TAREAS
        composable("tareas") {

            usuario?.let { usuarioActual ->

                TareasScreen(
                    token = usuarioActual.token,

                    onVolver = {
                        navController.popBackStack()
                    },

                    onTareaClick = { idTarea ->
                        navController.navigate(
                            "detalle_tarea/$idTarea"
                        )
                    }
                )
            }
        }

        // DETALLE DE TAREA
        composable("detalle_tarea/{idTarea}") { backStackEntry ->

            val idTarea = backStackEntry.arguments
                ?.getString("idTarea")
                ?.toIntOrNull()

            if (idTarea != null) {

                usuario?.let { usuarioActual ->

                    DetalleTareaScreen(
                        idTarea = idTarea,
                        token = usuarioActual.token,

                        onVolver = {
                            navController.popBackStack()
                        }
                    )
                }
            }
        }

        // LISTADO DE INCIDENCIAS
        composable("incidencias") {

            usuario?.let { usuarioActual ->

                IncidenciasScreen(
                    token = usuarioActual.token,

                    onVolver = {
                        navController.popBackStack()
                    },

                    onIncidenciaClick = { idIncidencia ->
                        navController.navigate(
                            "detalle_incidencia/$idIncidencia"
                        )
                    },

                    onNuevaIncidencia = {
                        navController.navigate("crear_incidencia")
                    }
                )
            }
        }

        // DETALLE DE INCIDENCIA
        composable("detalle_incidencia/{idIncidencia}") { backStackEntry ->

            val idIncidencia = backStackEntry.arguments
                ?.getString("idIncidencia")
                ?.toIntOrNull()

            if (idIncidencia != null) {

                usuario?.let { usuarioActual ->

                    DetalleIncidenciaScreen(
                        idIncidencia = idIncidencia,
                        token = usuarioActual.token,

                        onVolver = {
                            navController.popBackStack()
                        }
                    )
                }
            }
        }

        // CREAR NUEVA INCIDENCIA
        composable("crear_incidencia") {

            usuario?.let { usuarioActual ->

                CrearIncidenciaScreen(
                    token = usuarioActual.token,

                    onVolver = {
                        navController.popBackStack()
                    },

                    onIncidenciaCreada = {
                        navController.popBackStack()
                    }
                )
            }
        }

        // PERFIL DEL USUARIO
        composable("perfil") {
            usuario?.let { usuarioActual ->
                MiPerfilScreen(
                    usuario = usuarioActual,
                    onVolver = {
                        navController.popBackStack()
                    }
                )
            }
        }
    }
}

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun PantallaProvisional(
    titulo: String,
    onVolver: () -> Unit
) {

    Scaffold(
        topBar = {
            TopAppBar(
                title = {
                    Text(titulo)
                },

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
                .padding(24.dp)
        ) {

            Text(
                text = "Pantalla de $titulo",
                style = MaterialTheme.typography.headlineMedium
            )

            Spacer(
                modifier = Modifier.height(16.dp)
            )

            Text(
                text = "Próximamente implementaremos este apartado."
            )
        }
    }
}

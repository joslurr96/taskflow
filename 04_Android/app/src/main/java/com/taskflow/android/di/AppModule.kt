package com.taskflow.android.di

import com.taskflow.android.login.data.AuthApiService
import com.taskflow.android.tareas.data.TareasApiService
import com.taskflow.android.incidencias.data.IncidenciasApiService
import dagger.Module
import dagger.Provides
import dagger.hilt.InstallIn
import dagger.hilt.components.SingletonComponent
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory
import javax.inject.Singleton

@Module
@InstallIn(SingletonComponent::class)
object AppModule {

    // Emulador Android
    // private const val BASE_URL = "http://10.0.2.2:5126/"

    // Antigua dirección IP local
    // private const val BASE_URL = "http://192.168.1.27:5126/"

    // Dirección privada estable mediante Tailscale
    private const val BASE_URL = "http://100.112.17.123:5126/"

    @Provides
    @Singleton
    fun provideRetrofit(): Retrofit {
        return Retrofit.Builder()
            .baseUrl(BASE_URL)
            .addConverterFactory(GsonConverterFactory.create())
            .build()
    }

    @Provides
    @Singleton
    fun provideAuthApiService(
        retrofit: Retrofit
    ): AuthApiService {
        return retrofit.create(AuthApiService::class.java)
    }

    @Provides
    @Singleton
    fun provideTareasApiService(
        retrofit: Retrofit
    ): TareasApiService {
        return retrofit.create(TareasApiService::class.java)
    }

    @Provides
    @Singleton
    fun provideIncidenciasApiService(
        retrofit: Retrofit
    ): IncidenciasApiService {
        return retrofit.create(IncidenciasApiService::class.java)
    }
}

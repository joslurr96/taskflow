package com.taskflow.android.di

import com.taskflow.android.login.data.AuthApiService
import dagger.Module
import dagger.Provides
import dagger.hilt.InstallIn
import dagger.hilt.components.SingletonComponent
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory
import javax.inject.Singleton
import com.taskflow.android.tareas.data.TareasApiService
import com.taskflow.android.incidencias.data.IncidenciasApiService

@Module
@InstallIn(SingletonComponent::class)
object AppModule {

    //private const val BASE_URL = "http://10.0.2.2:5126/"
    private const val BASE_URL = "http://192.168.1.27:5126/"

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
    fun provideTareasApiService(retrofit: Retrofit): TareasApiService {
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

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using PersonajesAvalonia.Models;

namespace PersonajesAvalonia.Services;

// Repositorio
public class PersonajeRepository{
    
    // Conexión
    private readonly string _connectionString;

    // Repositorio
    public PersonajeRepository(){
        // Obtiene los datos de Assets/personaje.db
        var dbPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "personaje.db");

        // Conexión
        _connectionString = $"Data Source={dbPath}";
    }
    
    // Obtiene todos los personajes de la bbdd en una lista
    public List<Personaje> ObtenerTodos(){
        
        // Lista de personajes
        var lista = new List<Personaje>();

        // Conexión
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        // Comando para recuperar todos los personajes
        var cmd = connection.CreateCommand();
        cmd.CommandText =
            "SELECT " +
            "nombre, armas, estado, alineacion, aliados, enemigos, foto " +
            "FROM personaje";

        // Lector de imagen
        using var reader = cmd.ExecuteReader();
        while (reader.Read()){
            byte[]? foto = null;

            if (!reader.IsDBNull(6)){
                foto = (byte[])reader[6];
            }

            // Añade la foto al personaje
            lista.Add(new Personaje{
                Nombre = reader.GetString(0),
                Armas = reader.GetString(1),
                Estado = reader.GetString(2),
                Alineacion = reader.GetString(3),
                Aliados = reader.GetString(4),
                Enemigos = reader.GetString(5),
                Foto = foto
            });
        }

        return lista;
    }

    // Método para actualizar el personaje
    public void ActualizarPersonaje(Personaje personaje){
        // Comprueba si el personaje es nulo
        if (personaje == null) return;

        // Abre conexión
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        // Comando para actualizar el personaje
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
        UPDATE personaje SET 
            nombre = @nombre,
            armas = @armas,
            estado = @estado,
            alineacion = @alineacion,
            aliados = @aliados,
            enemigos = @enemigos,
            foto = @foto
        WHERE id = @id";

        // Añade los valores del comando
        cmd.Parameters.AddWithValue("@id", personaje.Id);
        cmd.Parameters.AddWithValue("@nombre", personaje.Nombre);
        cmd.Parameters.AddWithValue("@armas", personaje.Armas);
        cmd.Parameters.AddWithValue("@estado", personaje.Estado);
        cmd.Parameters.AddWithValue("@alineacion", personaje.Alineacion);
        cmd.Parameters.AddWithValue("@aliados", personaje.Aliados);
        cmd.Parameters.AddWithValue("@enemigos", personaje.Enemigos);

        // Añade la foto si no está nulo y sino lo pone nulo  
        if (personaje.Foto != null)
            cmd.Parameters.AddWithValue("@foto", personaje.Foto);
        else
            cmd.Parameters.AddWithValue("@foto", DBNull.Value);

        // Ejecuta el comando
        cmd.ExecuteNonQuery();
    }
}

' Se importa la libreria (driver) Npgsql para poder conectarnos a PostgreSQL desde .NET
Imports Npgsql

Public Class Conexion

    ' Cadena de conexion: servidor, puerto, base de datos, usuario y contrasena
    Private Shared ReadOnly CadenaConexion As String = "Host=localhost;Port=5432;Database=crudescuela;Username=postgres;Password=sRD24090951."

    ' Devolvemos una conexion nueva (sin abrir). Quien la use debe abrirla y cerrarla
    Public Shared Function Crear() As NpgsqlConnection
        Return New NpgsqlConnection(CadenaConexion)
    End Function

End Class

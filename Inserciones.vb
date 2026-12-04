Imports Npgsql
Imports NpgsqlTypes

' Clase encargada de las INSERCIONES (INSERT)
Public Class Inserciones

    Public Shared Sub InsertarAlumno(nombre As String, correo As String)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Dim sql As String = "INSERT INTO alumno (nombre, correo) VALUES (@nombre, @correo)"
            Using cmd As New NpgsqlCommand(sql, con)
                ' Los valores van como parametros (@nombre, @correo), nunca pegados al texto del SQL
                cmd.Parameters.AddWithValue("@nombre", nombre)

                ' Si el correo viene vacio se guarda NULL en la base
                If String.IsNullOrWhiteSpace(correo) Then
                    cmd.Parameters.AddWithValue("@correo", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@correo", correo)
                End If

                cmd.ExecuteNonQuery() ' ejecuta el INSERT
            End Using
        End Using
    End Sub

    Public Shared Sub InsertarMateria(nombre As String, creditos As Integer)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Dim sql As String = "INSERT INTO materia (nombre, creditos) VALUES (@nombre, @creditos)"
            Using cmd As New NpgsqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@nombre", nombre)
                cmd.Parameters.AddWithValue("@creditos", creditos)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Inscribe a un alumno en una materia llamando al PROCEDIMIENTO ALMACENADO sp_inscribir_alumno
    Public Shared Sub InscribirAlumno(idAlumno As Integer, idMateria As Integer, calificacion As Decimal?)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()

            ' CALL es la instruccion de PostgreSQL para ejecutar un procedimiento almacenado
            Using cmd As New NpgsqlCommand("CALL sp_inscribir_alumno(@alumno, @materia, @calif)", con)
                cmd.Parameters.AddWithValue("@alumno", idAlumno)
                cmd.Parameters.AddWithValue("@materia", idMateria)

                ' La calificacion es opcional: si no hay valor se envia NULL
                ' (se indica el tipo Numeric para que PostgreSQL reconozca el parametro)
                Dim pCalif As NpgsqlParameter = cmd.Parameters.Add("@calif", NpgsqlDbType.Numeric)
                If calificacion.HasValue Then
                    pCalif.Value = calificacion.Value
                Else
                    pCalif.Value = DBNull.Value
                End If

                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class
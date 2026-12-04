Imports Npgsql
Imports NpgsqlTypes

' Clase encargada de las MODIFICACIONES (UPDATE)
Public Class Modificaciones

    Public Shared Sub ModificarAlumno(idAlumno As Integer, nombre As String, correo As String)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            ' El WHERE es obligatorio: sin el, se modificarian TODOS los alumnos
            Dim sql As String = "UPDATE alumno SET nombre = @nombre, correo = @correo WHERE id_alumno = @id"
            Using cmd As New NpgsqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@nombre", nombre)

                If String.IsNullOrWhiteSpace(correo) Then
                    cmd.Parameters.AddWithValue("@correo", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@correo", correo)
                End If

                cmd.Parameters.AddWithValue("@id", idAlumno)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Sub ModificarMateria(idMateria As Integer, nombre As String, creditos As Integer)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            ' Si cambian los creditos, el TRIGGER 3 recalcula a los alumnos inscritos en esta materia
            Dim sql As String = "UPDATE materia SET nombre = @nombre, creditos = @creditos WHERE id_materia = @id"
            Using cmd As New NpgsqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@nombre", nombre)
                cmd.Parameters.AddWithValue("@creditos", creditos)
                cmd.Parameters.AddWithValue("@id", idMateria)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Cambia la calificacion de una inscripcion llamando al PROCEDIMIENTO sp_actualizar_calificacion
    Public Shared Sub ActualizarCalificacion(idAlumno As Integer, idMateria As Integer, calificacion As Decimal?)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Using cmd As New NpgsqlCommand("CALL sp_actualizar_calificacion(@alumno, @materia, @calif)", con)
                cmd.Parameters.AddWithValue("@alumno", idAlumno)
                cmd.Parameters.AddWithValue("@materia", idMateria)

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

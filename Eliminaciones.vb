Imports Npgsql

' Clase encargada de las ELIMINACIONES (DELETE)
Public Class Eliminaciones

    ' Elimina un alumno. Primero borra sus inscripciones (tabla hija) y despues al alumno (tabla padre).
    ' Todo va dentro de una TRANSACCION: o se borran las dos cosas, o no se borra nada.
    Public Shared Sub EliminarAlumno(idAlumno As Integer)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()

            ' Aqui empieza la transaccion
            Using tran As NpgsqlTransaction = con.BeginTransaction()
                Try
                    ' 1. Primero la tabla hija: las inscripciones del alumno
                    Using cmdHijas As New NpgsqlCommand("DELETE FROM inscripcion WHERE id_alumno = @id", con, tran)
                        cmdHijas.Parameters.AddWithValue("@id", idAlumno)
                        cmdHijas.ExecuteNonQuery()
                    End Using

                    ' 2. Despues la tabla padre: el alumno
                    Using cmdPadre As New NpgsqlCommand("DELETE FROM alumno WHERE id_alumno = @id", con, tran)
                        cmdPadre.Parameters.AddWithValue("@id", idAlumno)
                        cmdPadre.ExecuteNonQuery()
                    End Using

                    ' Si llegamos aqui todo salio bien: se confirman los cambios
                    tran.Commit()
                Catch
                    ' Si algo fallo, se deshace todo lo que se alcanzo a borrar
                    tran.Rollback()
                    Throw ' vuelve a lanzar el error para que la pantalla lo muestre
                End Try
            End Using
        End Using
    End Sub

    ' Elimina una materia. Primero borra sus inscripciones (tabla hija) y despues la materia (tabla padre),
    ' todo dentro de una TRANSACCION: o se borra todo, o no se borra nada.
    Public Shared Sub EliminarMateria(idMateria As Integer)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()

            Using tran As NpgsqlTransaction = con.BeginTransaction()
                Try
                    ' 1. Primero la tabla hija: las inscripciones de la materia
                    Using cmdHijas As New NpgsqlCommand("DELETE FROM inscripcion WHERE id_materia = @id", con, tran)
                        cmdHijas.Parameters.AddWithValue("@id", idMateria)
                        cmdHijas.ExecuteNonQuery()
                    End Using

                    ' 2. Despues la tabla padre: la materia
                    Using cmdPadre As New NpgsqlCommand("DELETE FROM materia WHERE id_materia = @id", con, tran)
                        cmdPadre.Parameters.AddWithValue("@id", idMateria)
                        cmdPadre.ExecuteNonQuery()
                    End Using

                    tran.Commit()
                Catch
                    tran.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    ' Elimina una inscripcion. No tiene tablas hijas, asi que basta un solo DELETE
    Public Shared Sub EliminarInscripcion(idAlumno As Integer, idMateria As Integer)
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Dim sql As String = "DELETE FROM inscripcion WHERE id_alumno = @alumno AND id_materia = @materia"
            Using cmd As New NpgsqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@alumno", idAlumno)
                cmd.Parameters.AddWithValue("@materia", idMateria)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class
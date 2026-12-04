Imports Npgsql

' Traduce los errores de PostgreSQL a mensajes entendibles para el usuario
Public Class Errores

    Public Shared Sub Mostrar(ex As Exception)
        If TypeOf ex Is PostgresException Then
            Dim pg As PostgresException = DirectCast(ex, PostgresException)

            ' SqlState es el codigo estandar del tipo de error
            Select Case pg.SqlState
                Case "23514" ' Se violo una regla CHECK
                    MessageBox.Show("El dato no cumple una regla de validación (" & pg.ConstraintName & ").",
                                    "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case "23503" ' Se violo una llave foranea
                    MessageBox.Show("El registro está relacionado con otros datos y no se puede completar la operación.",
                                    "Registro relacionado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case "23505" ' Dato duplicado
                    MessageBox.Show("Ya existe un registro con ese valor.",
                                    "Dato duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case "P0001" ' Mensaje lanzado con RAISE EXCEPTION en un trigger o procedimiento
                    MessageBox.Show(pg.MessageText, "Regla del sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case Else
                    MessageBox.Show("Error de base de datos: " & pg.MessageText)
            End Select
        Else
            MessageBox.Show("Error: " & ex.Message)
        End If
    End Sub

End Class

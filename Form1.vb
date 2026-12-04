Public Class Form1

    ' Abre la pantalla de Alumnos
    Private Sub btnAlumnos_Click(sender As Object, e As EventArgs) Handles btnAlumnos.Click
        Using f As New FormAlumnos()
            f.ShowDialog()
        End Using
    End Sub

    ' Abre la pantalla de Materias
    Private Sub btnMaterias_Click(sender As Object, e As EventArgs) Handles btnMaterias.Click
        Using f As New FormMaterias()
            f.ShowDialog()
        End Using
    End Sub

    ' Abre la pantalla de Inscripciones
    Private Sub btnInscripciones_Click(sender As Object, e As EventArgs) Handles btnInscripciones.Click
        Using f As New FormInscripciones()
            f.ShowDialog()
        End Using
    End Sub

    ' Abre la pantalla de Reportes
    Private Sub btnReportes_Click(sender As Object, e As EventArgs) Handles btnReportes.Click
        Using f As New FormReportes()
            f.ShowDialog()
        End Using
    End Sub

    ' Aplica estilo desde Estilo.Aplicar
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Sistema Escolar"
        Estilo.Aplicar(Me)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class

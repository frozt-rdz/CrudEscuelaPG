Public Class FormInscripciones

    ' La llave primaria de inscripcion tiene DOS columnas, por eso guardamos dos ids
    Private idAlumnoSel As Integer = 0
    Private idMateriaSel As Integer = 0

    Private Sub FormInscripciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Estilo.Aplicar(Me)
        dgvInscripciones.ReadOnly = True
        dgvInscripciones.AllowUserToAddRows = False
        dgvInscripciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvInscripciones.MultiSelect = False

        CargarListas()
        CargarInscripciones()
    End Sub

    ' Llena las listas desplegables con los alumnos y las materias que existen en la base
    Private Sub CargarListas()
        Try
            cmbAlumno.DropDownStyle = ComboBoxStyle.DropDownList
            cmbAlumno.DisplayMember = "nombre"      ' lo que ve el usuario
            cmbAlumno.ValueMember = "id_alumno"     ' lo que se guarda
            cmbAlumno.DataSource = Consultas.ObtenerAlumnos()

            cmbMateria.DropDownStyle = ComboBoxStyle.DropDownList
            cmbMateria.DisplayMember = "nombre"
            cmbMateria.ValueMember = "id_materia"
            cmbMateria.DataSource = Consultas.ObtenerMaterias()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' CONSULTAR
    Private Sub CargarInscripciones()
        Try
            dgvInscripciones.DataSource = Consultas.ObtenerInscripciones()

            ' Los ids se necesitan en el codigo pero no hace falta mostrarlos
            dgvInscripciones.Columns("id_alumno").Visible = False
            dgvInscripciones.Columns("id_materia").Visible = False

            dgvInscripciones.Columns("alumno").HeaderText = "Alumno"
            dgvInscripciones.Columns("materia").HeaderText = "Materia"
            dgvInscripciones.Columns("calificacion").HeaderText = "Calificación"
            dgvInscripciones.Columns("estado").HeaderText = "Estado"

            LimpiarCampos()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        idAlumnoSel = 0
        idMateriaSel = 0
        cmbAlumno.Enabled = True
        cmbMateria.Enabled = True
        cmbAlumno.SelectedIndex = -1
        cmbMateria.SelectedIndex = -1
        txtCalificacion.Clear()
        dgvInscripciones.ClearSelection()
    End Sub

    ' Convierte el texto de la calificacion a numero. Si esta vacio devuelve Nothing
    ' Devuelve False si el texto no es un numero valido
    Private Function LeerCalificacion(ByRef calificacion As Decimal?) As Boolean
        Dim texto As String = txtCalificacion.Text.Trim()

        If texto = "" Then
            calificacion = Nothing
            Return True
        End If

        Dim valor As Decimal
        If Decimal.TryParse(texto, valor) Then
            calificacion = valor
            Return True
        End If

        MessageBox.Show("La calificación debe ser un número.")
        txtCalificacion.Focus()
        Return False
    End Function

    ' Al hacer clic en una fila, sus datos pasan a los controles
    Private Sub dgvInscripciones_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvInscripciones.CellClick
        If e.RowIndex < 0 Then Return

        Dim fila As DataGridViewRow = dgvInscripciones.Rows(e.RowIndex)
        idAlumnoSel = CInt(fila.Cells("id_alumno").Value)
        idMateriaSel = CInt(fila.Cells("id_materia").Value)

        cmbAlumno.SelectedValue = idAlumnoSel
        cmbMateria.SelectedValue = idMateriaSel

        If IsDBNull(fila.Cells("calificacion").Value) Then
            txtCalificacion.Text = ""
        Else
            txtCalificacion.Text = fila.Cells("calificacion").Value.ToString()
        End If

        ' La llave primaria (alumno y materia) no se puede modificar: se deshabilitan las listas
        cmbAlumno.Enabled = False
        cmbMateria.Enabled = False
    End Sub

    ' INSERTAR: usa el procedimiento almacenado sp_inscribir_alumno
    Private Sub btnInsertar_Click(sender As Object, e As EventArgs) Handles btnInsertar.Click
        If idAlumnoSel <> 0 Then
            MessageBox.Show("Hay una inscripción seleccionada. Pulsa Limpiar para registrar una nueva.")
            Return
        End If

        If cmbAlumno.SelectedValue Is Nothing OrElse cmbMateria.SelectedValue Is Nothing Then
            MessageBox.Show("Elige un alumno y una materia.")
            Return
        End If

        Dim calif As Decimal? = Nothing
        If Not LeerCalificacion(calif) Then Return

        Try
            Inserciones.InscribirAlumno(CInt(cmbAlumno.SelectedValue), CInt(cmbMateria.SelectedValue), calif)
            MessageBox.Show("Inscripción guardada.")
            CargarInscripciones()
        Catch ex As Exception
            ' Aqui llegan tambien los mensajes del procedimiento y del trigger del limite de 5 materias
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' MODIFICAR: solo se puede cambiar la calificacion (usa el procedimiento sp_actualizar_calificacion)
    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If idAlumnoSel = 0 Then
            MessageBox.Show("Selecciona primero una inscripción de la tabla.")
            Return
        End If

        Dim calif As Decimal? = Nothing
        If Not LeerCalificacion(calif) Then Return

        Try
            Modificaciones.ActualizarCalificacion(idAlumnoSel, idMateriaSel, calif)
            MessageBox.Show("Calificación actualizada.")
            CargarInscripciones()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' ELIMINAR: una inscripcion no tiene tablas hijas, asi que solo se pide confirmacion
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If idAlumnoSel = 0 Then
            MessageBox.Show("Selecciona primero una inscripción de la tabla.")
            Return
        End If

        Dim mensaje As String = "¿Deseas eliminar la inscripción de " & cmbAlumno.Text & " en " & cmbMateria.Text & "?"
        Dim respuesta As DialogResult = MessageBox.Show(mensaje, "Confirmar eliminación",
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                                                        MessageBoxDefaultButton.Button2)
        If respuesta <> DialogResult.Yes Then Return

        Try
            Eliminaciones.EliminarInscripcion(idAlumnoSel, idMateriaSel)
            MessageBox.Show("Inscripción eliminada.")
            CargarInscripciones()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
    End Sub

End Class
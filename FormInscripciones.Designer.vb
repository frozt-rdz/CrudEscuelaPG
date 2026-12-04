<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormInscripciones
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        dgvInscripciones = New DataGridView()
        Label1 = New Label()
        cmbAlumno = New ComboBox()
        Label2 = New Label()
        cmbMateria = New ComboBox()
        Label3 = New Label()
        txtCalificacion = New TextBox()
        btnInsertar = New Button()
        btnModificar = New Button()
        btnEliminar = New Button()
        btnLimpiar = New Button()
        CType(dgvInscripciones, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvInscripciones
        ' 
        dgvInscripciones.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvInscripciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvInscripciones.Location = New Point(12, 12)
        dgvInscripciones.Name = "dgvInscripciones"
        dgvInscripciones.RowHeadersWidth = 51
        dgvInscripciones.Size = New Size(758, 331)
        dgvInscripciones.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 363)
        Label1.Name = "Label1"
        Label1.Size = New Size(64, 20)
        Label1.TabIndex = 1
        Label1.Text = "Alumno:"
        ' 
        ' cmbAlumno
        ' 
        cmbAlumno.FormattingEnabled = True
        cmbAlumno.Location = New Point(82, 363)
        cmbAlumno.Name = "cmbAlumno"
        cmbAlumno.Size = New Size(151, 28)
        cmbAlumno.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 406)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 20)
        Label2.TabIndex = 3
        Label2.Text = "Materia:"
        ' 
        ' cmbMateria
        ' 
        cmbMateria.FormattingEnabled = True
        cmbMateria.Location = New Point(82, 406)
        cmbMateria.Name = "cmbMateria"
        cmbMateria.Size = New Size(151, 28)
        cmbMateria.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(287, 363)
        Label3.Name = "Label3"
        Label3.Size = New Size(89, 20)
        Label3.TabIndex = 5
        Label3.Text = "Calificación:"
        ' 
        ' txtCalificacion
        ' 
        txtCalificacion.Location = New Point(382, 360)
        txtCalificacion.Name = "txtCalificacion"
        txtCalificacion.Size = New Size(125, 27)
        txtCalificacion.TabIndex = 6
        ' 
        ' btnInsertar
        ' 
        btnInsertar.Location = New Point(12, 455)
        btnInsertar.Name = "btnInsertar"
        btnInsertar.Size = New Size(94, 29)
        btnInsertar.TabIndex = 7
        btnInsertar.Text = "Insertar"
        btnInsertar.UseVisualStyleBackColor = True
        ' 
        ' btnModificar
        ' 
        btnModificar.Location = New Point(129, 455)
        btnModificar.Name = "btnModificar"
        btnModificar.Size = New Size(94, 29)
        btnModificar.TabIndex = 8
        btnModificar.Text = "Modificar"
        btnModificar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(240, 455)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(94, 29)
        btnEliminar.TabIndex = 9
        btnEliminar.Text = "Eliminar"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' btnLimpiar
        ' 
        btnLimpiar.Location = New Point(354, 455)
        btnLimpiar.Name = "btnLimpiar"
        btnLimpiar.Size = New Size(94, 29)
        btnLimpiar.TabIndex = 10
        btnLimpiar.Text = "Limpiar"
        btnLimpiar.UseVisualStyleBackColor = True
        ' 
        ' FormInscripciones
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(782, 513)
        Controls.Add(btnLimpiar)
        Controls.Add(btnEliminar)
        Controls.Add(btnModificar)
        Controls.Add(btnInsertar)
        Controls.Add(txtCalificacion)
        Controls.Add(Label3)
        Controls.Add(cmbMateria)
        Controls.Add(Label2)
        Controls.Add(cmbAlumno)
        Controls.Add(Label1)
        Controls.Add(dgvInscripciones)
        Name = "FormInscripciones"
        StartPosition = FormStartPosition.CenterParent
        Text = "Inscripciones"
        CType(dgvInscripciones, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvInscripciones As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbAlumno As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbMateria As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCalificacion As TextBox
    Friend WithEvents btnInsertar As Button
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnLimpiar As Button
End Class

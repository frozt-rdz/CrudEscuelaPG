<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        btnAlumnos = New Button()
        btnMaterias = New Button()
        btnInscripciones = New Button()
        btnReportes = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnAlumnos
        ' 
        btnAlumnos.Location = New Point(32, 174)
        btnAlumnos.Name = "btnAlumnos"
        btnAlumnos.Size = New Size(94, 29)
        btnAlumnos.TabIndex = 0
        btnAlumnos.Text = "Alumnos"
        btnAlumnos.UseVisualStyleBackColor = True
        ' 
        ' btnMaterias
        ' 
        btnMaterias.Location = New Point(32, 302)
        btnMaterias.Name = "btnMaterias"
        btnMaterias.Size = New Size(94, 29)
        btnMaterias.TabIndex = 1
        btnMaterias.Text = "Materias"
        btnMaterias.UseVisualStyleBackColor = True
        ' 
        ' btnInscripciones
        ' 
        btnInscripciones.Location = New Point(32, 110)
        btnInscripciones.Name = "btnInscripciones"
        btnInscripciones.Size = New Size(106, 29)
        btnInscripciones.TabIndex = 2
        btnInscripciones.Text = "Inscripciones"
        btnInscripciones.UseVisualStyleBackColor = True
        ' 
        ' btnReportes
        ' 
        btnReportes.Location = New Point(32, 239)
        btnReportes.Name = "btnReportes"
        btnReportes.Size = New Size(94, 29)
        btnReportes.TabIndex = 3
        btnReportes.Text = "Reportes"
        btnReportes.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(32, 40)
        Label1.Name = "Label1"
        Label1.Size = New Size(736, 38)
        Label1.TabIndex = 4
        Label1.Text = "Tema 6: CRUD con conexión a BD en ambiente .NET"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(256, 206)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(190, 183)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(426, 228)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(217, 135)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 6
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(359, 122)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(156, 125)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 7
        PictureBox3.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(btnReportes)
        Controls.Add(btnInscripciones)
        Controls.Add(btnMaterias)
        Controls.Add(btnAlumnos)
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAlumnos As Button
    Friend WithEvents btnMaterias As Button
    Friend WithEvents btnInscripciones As Button
    Friend WithEvents btnReportes As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox

End Class

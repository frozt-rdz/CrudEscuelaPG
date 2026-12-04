<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormReportes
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
        cmbReporte = New ComboBox()
        dgvReporte = New DataGridView()
        CType(dgvReporte, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' cmbReporte
        ' 
        cmbReporte.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        cmbReporte.FormattingEnabled = True
        cmbReporte.Location = New Point(12, 12)
        cmbReporte.Name = "cmbReporte"
        cmbReporte.Size = New Size(258, 28)
        cmbReporte.TabIndex = 0
        ' 
        ' dgvReporte
        ' 
        dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReporte.Location = New Point(12, 88)
        dgvReporte.Name = "dgvReporte"
        dgvReporte.RowHeadersWidth = 51
        dgvReporte.Size = New Size(858, 373)
        dgvReporte.TabIndex = 1
        ' 
        ' FormReportes
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(882, 473)
        Controls.Add(dgvReporte)
        Controls.Add(cmbReporte)
        Name = "FormReportes"
        StartPosition = FormStartPosition.CenterParent
        Text = "Reportes"
        CType(dgvReporte, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents cmbReporte As ComboBox
    Friend WithEvents dgvReporte As DataGridView
End Class

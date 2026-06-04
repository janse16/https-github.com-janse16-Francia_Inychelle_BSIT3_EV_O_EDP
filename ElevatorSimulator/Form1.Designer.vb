<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.tmrMove = New System.Windows.Forms.Timer(Me.components)
        Me.tmrDoor = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'tmrMove
        '
        Me.tmrMove.Interval = 30
        '
        'tmrDoor
        '
        Me.tmrDoor.Interval = 25
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 720)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Elevator Simulation System"
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents tmrMove As System.Windows.Forms.Timer
    Friend WithEvents tmrDoor As System.Windows.Forms.Timer

End Class

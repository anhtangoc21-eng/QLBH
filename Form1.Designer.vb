<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnqlkh = New System.Windows.Forms.Button()
        Me.btnqlsp = New System.Windows.Forms.Button()
        Me.btnqlhd = New System.Windows.Forms.Button()
        Me.btncthd = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(84, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(429, 45)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "QUẢN LÝ BÁN HÀNG"
        '
        'btnqlkh
        '
        Me.btnqlkh.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnqlkh.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnqlkh.Location = New System.Drawing.Point(148, 101)
        Me.btnqlkh.Name = "btnqlkh"
        Me.btnqlkh.Size = New System.Drawing.Size(297, 51)
        Me.btnqlkh.TabIndex = 1
        Me.btnqlkh.Text = "Quản lý khách hàng"
        Me.btnqlkh.UseVisualStyleBackColor = False
        '
        'btnqlsp
        '
        Me.btnqlsp.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnqlsp.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnqlsp.Location = New System.Drawing.Point(148, 200)
        Me.btnqlsp.Name = "btnqlsp"
        Me.btnqlsp.Size = New System.Drawing.Size(297, 51)
        Me.btnqlsp.TabIndex = 1
        Me.btnqlsp.Text = "Quản lý sản phẩm"
        Me.btnqlsp.UseVisualStyleBackColor = False
        '
        'btnqlhd
        '
        Me.btnqlhd.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnqlhd.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnqlhd.Location = New System.Drawing.Point(148, 297)
        Me.btnqlhd.Name = "btnqlhd"
        Me.btnqlhd.Size = New System.Drawing.Size(297, 51)
        Me.btnqlhd.TabIndex = 1
        Me.btnqlhd.Text = "Quản lý hóa đơn"
        Me.btnqlhd.UseVisualStyleBackColor = False
        '
        'btncthd
        '
        Me.btncthd.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btncthd.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncthd.Location = New System.Drawing.Point(148, 395)
        Me.btncthd.Name = "btncthd"
        Me.btncthd.Size = New System.Drawing.Size(297, 51)
        Me.btncthd.TabIndex = 1
        Me.btncthd.Text = "Chi tiết hóa đơn"
        Me.btncthd.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(623, 494)
        Me.Controls.Add(Me.btncthd)
        Me.Controls.Add(Me.btnqlhd)
        Me.Controls.Add(Me.btnqlsp)
        Me.Controls.Add(Me.btnqlkh)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "frmtrangchu"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnqlkh As Button
    Friend WithEvents btnqlsp As Button
    Friend WithEvents btnqlhd As Button
    Friend WithEvents btncthd As Button
End Class

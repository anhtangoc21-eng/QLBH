<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmsanpham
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
        Me.dgvsanpham = New System.Windows.Forms.DataGridView()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.txtsoluong = New System.Windows.Forms.TextBox()
        Me.txtdongia = New System.Windows.Forms.TextBox()
        Me.txttensp = New System.Windows.Forms.TextBox()
        Me.txtmasp = New System.Windows.Forms.TextBox()
        Me.lblsoluong = New System.Windows.Forms.Label()
        Me.lbldongia = New System.Windows.Forms.Label()
        Me.lbltensp = New System.Windows.Forms.Label()
        Me.lblmasp = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        CType(Me.dgvsanpham, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvsanpham
        '
        Me.dgvsanpham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvsanpham.Location = New System.Drawing.Point(0, 340)
        Me.dgvsanpham.Name = "dgvsanpham"
        Me.dgvsanpham.RowHeadersWidth = 62
        Me.dgvsanpham.RowTemplate.Height = 28
        Me.dgvsanpham.Size = New System.Drawing.Size(777, 184)
        Me.dgvsanpham.TabIndex = 19
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(525, 287)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(89, 35)
        Me.btnthoat.TabIndex = 14
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(381, 287)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(89, 35)
        Me.btnxoa.TabIndex = 16
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(239, 287)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(89, 35)
        Me.btnsua.TabIndex = 17
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(100, 287)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(89, 35)
        Me.btnthem.TabIndex = 18
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'txtsoluong
        '
        Me.txtsoluong.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsoluong.Location = New System.Drawing.Point(597, 208)
        Me.txtsoluong.Name = "txtsoluong"
        Me.txtsoluong.Size = New System.Drawing.Size(114, 44)
        Me.txtsoluong.TabIndex = 10
        '
        'txtdongia
        '
        Me.txtdongia.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdongia.Location = New System.Drawing.Point(597, 95)
        Me.txtdongia.Name = "txtdongia"
        Me.txtdongia.Size = New System.Drawing.Size(114, 44)
        Me.txtdongia.TabIndex = 11
        '
        'txttensp
        '
        Me.txttensp.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttensp.Location = New System.Drawing.Point(239, 208)
        Me.txttensp.Name = "txttensp"
        Me.txttensp.Size = New System.Drawing.Size(191, 44)
        Me.txttensp.TabIndex = 12
        '
        'txtmasp
        '
        Me.txtmasp.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmasp.Location = New System.Drawing.Point(239, 100)
        Me.txtmasp.Name = "txtmasp"
        Me.txtmasp.Size = New System.Drawing.Size(191, 44)
        Me.txtmasp.TabIndex = 13
        '
        'lblsoluong
        '
        Me.lblsoluong.AutoSize = True
        Me.lblsoluong.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsoluong.Location = New System.Drawing.Point(463, 208)
        Me.lblsoluong.Name = "lblsoluong"
        Me.lblsoluong.Size = New System.Drawing.Size(117, 33)
        Me.lblsoluong.TabIndex = 6
        Me.lblsoluong.Text = "Số lượng"
        '
        'lbldongia
        '
        Me.lbldongia.AutoSize = True
        Me.lbldongia.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldongia.Location = New System.Drawing.Point(463, 100)
        Me.lbldongia.Name = "lbldongia"
        Me.lbldongia.Size = New System.Drawing.Size(104, 33)
        Me.lbldongia.TabIndex = 7
        Me.lbldongia.Text = "Đơn giá"
        '
        'lbltensp
        '
        Me.lbltensp.AutoSize = True
        Me.lbltensp.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltensp.Location = New System.Drawing.Point(45, 208)
        Me.lbltensp.Name = "lbltensp"
        Me.lbltensp.Size = New System.Drawing.Size(175, 33)
        Me.lbltensp.TabIndex = 8
        Me.lbltensp.Text = "Tên sản phẩm "
        '
        'lblmasp
        '
        Me.lblmasp.AutoSize = True
        Me.lblmasp.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmasp.Location = New System.Drawing.Point(45, 100)
        Me.lblmasp.Name = "lblmasp"
        Me.lblmasp.Size = New System.Drawing.Size(163, 33)
        Me.lblmasp.TabIndex = 9
        Me.lblmasp.Text = "Mã sản phẩm"
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.ForeColor = System.Drawing.Color.Blue
        Me.label1.Location = New System.Drawing.Point(174, 21)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(427, 45)
        Me.label1.TabIndex = 5
        Me.label1.Text = "QUẢN LÝ SẢN PHẨM"
        '
        'frmsanpham
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(777, 525)
        Me.Controls.Add(Me.dgvsanpham)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txtsoluong)
        Me.Controls.Add(Me.txtdongia)
        Me.Controls.Add(Me.txttensp)
        Me.Controls.Add(Me.txtmasp)
        Me.Controls.Add(Me.lblsoluong)
        Me.Controls.Add(Me.lbldongia)
        Me.Controls.Add(Me.lbltensp)
        Me.Controls.Add(Me.lblmasp)
        Me.Controls.Add(Me.label1)
        Me.Name = "frmsanpham"
        Me.Text = "frmsanpham"
        CType(Me.dgvsanpham, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents dgvsanpham As DataGridView
    Private WithEvents btnthoat As Button
    Private WithEvents btnxoa As Button
    Private WithEvents btnsua As Button
    Private WithEvents btnthem As Button
    Private WithEvents txtsoluong As TextBox
    Private WithEvents txtdongia As TextBox
    Private WithEvents txttensp As TextBox
    Private WithEvents txtmasp As TextBox
    Private WithEvents lblsoluong As Label
    Private WithEvents lbldongia As Label
    Private WithEvents lbltensp As Label
    Private WithEvents lblmasp As Label
    Private WithEvents label1 As Label
End Class

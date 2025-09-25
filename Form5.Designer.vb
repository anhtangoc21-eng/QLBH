<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmchitiethoadon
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
        Me.dgvchitiethoadon = New System.Windows.Forms.DataGridView()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.txtdongia = New System.Windows.Forms.TextBox()
        Me.txtsoluong = New System.Windows.Forms.TextBox()
        Me.cbomasp = New System.Windows.Forms.ComboBox()
        Me.cbomahd = New System.Windows.Forms.ComboBox()
        Me.lbldongia = New System.Windows.Forms.Label()
        Me.lblsoluong = New System.Windows.Forms.Label()
        Me.masp = New System.Windows.Forms.Label()
        Me.lblmahd = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        Me.lblthanhtien = New System.Windows.Forms.Label()
        Me.txtthanhtien = New System.Windows.Forms.TextBox()
        CType(Me.dgvchitiethoadon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvchitiethoadon
        '
        Me.dgvchitiethoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvchitiethoadon.Location = New System.Drawing.Point(0, 398)
        Me.dgvchitiethoadon.Name = "dgvchitiethoadon"
        Me.dgvchitiethoadon.RowHeadersWidth = 62
        Me.dgvchitiethoadon.RowTemplate.Height = 28
        Me.dgvchitiethoadon.Size = New System.Drawing.Size(960, 195)
        Me.dgvchitiethoadon.TabIndex = 22
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(797, 334)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(130, 44)
        Me.btnthoat.TabIndex = 21
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(550, 334)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(130, 44)
        Me.btnxoa.TabIndex = 19
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(282, 334)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(130, 44)
        Me.btnsua.TabIndex = 18
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(45, 334)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(130, 44)
        Me.btnthem.TabIndex = 17
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'txtdongia
        '
        Me.txtdongia.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdongia.Location = New System.Drawing.Point(737, 224)
        Me.txtdongia.Name = "txtdongia"
        Me.txtdongia.Size = New System.Drawing.Size(190, 40)
        Me.txtdongia.TabIndex = 15
        '
        'txtsoluong
        '
        Me.txtsoluong.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsoluong.Location = New System.Drawing.Point(232, 175)
        Me.txtsoluong.Name = "txtsoluong"
        Me.txtsoluong.Size = New System.Drawing.Size(142, 40)
        Me.txtsoluong.TabIndex = 14
        '
        'cbomasp
        '
        Me.cbomasp.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbomasp.FormattingEnabled = True
        Me.cbomasp.Location = New System.Drawing.Point(742, 95)
        Me.cbomasp.Name = "cbomasp"
        Me.cbomasp.Size = New System.Drawing.Size(185, 41)
        Me.cbomasp.TabIndex = 13
        '
        'cbomahd
        '
        Me.cbomahd.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbomahd.FormattingEnabled = True
        Me.cbomahd.Location = New System.Drawing.Point(232, 98)
        Me.cbomahd.Name = "cbomahd"
        Me.cbomahd.Size = New System.Drawing.Size(260, 41)
        Me.cbomahd.TabIndex = 12
        '
        'lbldongia
        '
        Me.lbldongia.AutoSize = True
        Me.lbldongia.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldongia.Location = New System.Drawing.Point(544, 227)
        Me.lbldongia.Name = "lbldongia"
        Me.lbldongia.Size = New System.Drawing.Size(104, 33)
        Me.lbldongia.TabIndex = 9
        Me.lbldongia.Text = "Đơn giá"
        '
        'lblsoluong
        '
        Me.lblsoluong.AutoSize = True
        Me.lblsoluong.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsoluong.Location = New System.Drawing.Point(39, 175)
        Me.lblsoluong.Name = "lblsoluong"
        Me.lblsoluong.Size = New System.Drawing.Size(117, 33)
        Me.lblsoluong.TabIndex = 8
        Me.lblsoluong.Text = "Số lượng"
        '
        'masp
        '
        Me.masp.AutoSize = True
        Me.masp.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.masp.Location = New System.Drawing.Point(540, 101)
        Me.masp.Name = "masp"
        Me.masp.Size = New System.Drawing.Size(163, 33)
        Me.masp.TabIndex = 7
        Me.masp.Text = "Mã sản phẩm"
        '
        'lblmahd
        '
        Me.lblmahd.AutoSize = True
        Me.lblmahd.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmahd.Location = New System.Drawing.Point(39, 98)
        Me.lblmahd.Name = "lblmahd"
        Me.lblmahd.Size = New System.Drawing.Size(149, 33)
        Me.lblmahd.TabIndex = 11
        Me.lblmahd.Text = "Mã hóa đơn"
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.ForeColor = System.Drawing.Color.Blue
        Me.label1.Location = New System.Drawing.Point(249, 9)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(399, 45)
        Me.label1.TabIndex = 6
        Me.label1.Text = "CHI TIẾT HÓA ĐƠN"
        '
        'lblthanhtien
        '
        Me.lblthanhtien.AutoSize = True
        Me.lblthanhtien.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblthanhtien.Location = New System.Drawing.Point(39, 261)
        Me.lblthanhtien.Name = "lblthanhtien"
        Me.lblthanhtien.Size = New System.Drawing.Size(134, 33)
        Me.lblthanhtien.TabIndex = 10
        Me.lblthanhtien.Text = "Thành tiền"
        '
        'txtthanhtien
        '
        Me.txtthanhtien.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtthanhtien.Location = New System.Drawing.Point(232, 261)
        Me.txtthanhtien.Name = "txtthanhtien"
        Me.txtthanhtien.ReadOnly = True
        Me.txtthanhtien.Size = New System.Drawing.Size(260, 40)
        Me.txtthanhtien.TabIndex = 16
        '
        'frmchitiethoadon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(960, 564)
        Me.Controls.Add(Me.dgvchitiethoadon)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txtdongia)
        Me.Controls.Add(Me.txtthanhtien)
        Me.Controls.Add(Me.txtsoluong)
        Me.Controls.Add(Me.cbomasp)
        Me.Controls.Add(Me.cbomahd)
        Me.Controls.Add(Me.lblthanhtien)
        Me.Controls.Add(Me.lbldongia)
        Me.Controls.Add(Me.lblsoluong)
        Me.Controls.Add(Me.masp)
        Me.Controls.Add(Me.lblmahd)
        Me.Controls.Add(Me.label1)
        Me.Name = "frmchitiethoadon"
        Me.Text = "frmchitiethoadon"
        CType(Me.dgvchitiethoadon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents dgvchitiethoadon As DataGridView
    Private WithEvents btnthoat As Button
    Private WithEvents btnxoa As Button
    Private WithEvents btnsua As Button
    Private WithEvents btnthem As Button
    Private WithEvents txtdongia As TextBox
    Private WithEvents txtsoluong As TextBox
    Private WithEvents cbomasp As ComboBox
    Private WithEvents cbomahd As ComboBox
    Private WithEvents lbldongia As Label
    Private WithEvents lblsoluong As Label
    Private WithEvents masp As Label
    Private WithEvents lblmahd As Label
    Private WithEvents label1 As Label
    Private WithEvents lblthanhtien As Label
    Private WithEvents txtthanhtien As TextBox
End Class

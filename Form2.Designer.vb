<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmkhachhang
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
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.dgvkhachhang = New System.Windows.Forms.DataGridView()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.txtsdt = New System.Windows.Forms.TextBox()
        Me.txtdiachi = New System.Windows.Forms.TextBox()
        Me.txttenkh = New System.Windows.Forms.TextBox()
        Me.txtmakh = New System.Windows.Forms.TextBox()
        Me.lblsdt = New System.Windows.Forms.Label()
        Me.lbltenkh = New System.Windows.Forms.Label()
        Me.lbldiachi = New System.Windows.Forms.Label()
        Me.lblmakh = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        CType(Me.dgvkhachhang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(561, 410)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(94, 38)
        Me.btnthoat.TabIndex = 20
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'dgvkhachhang
        '
        Me.dgvkhachhang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvkhachhang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvkhachhang.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgvkhachhang.Location = New System.Drawing.Point(0, 479)
        Me.dgvkhachhang.Name = "dgvkhachhang"
        Me.dgvkhachhang.RowHeadersWidth = 62
        Me.dgvkhachhang.RowTemplate.Height = 28
        Me.dgvkhachhang.Size = New System.Drawing.Size(729, 140)
        Me.dgvkhachhang.TabIndex = 19
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(386, 410)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(96, 38)
        Me.btnxoa.TabIndex = 16
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(206, 410)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(99, 38)
        Me.btnsua.TabIndex = 17
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(38, 410)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(95, 38)
        Me.btnthem.TabIndex = 18
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'txtsdt
        '
        Me.txtsdt.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsdt.Location = New System.Drawing.Point(282, 338)
        Me.txtsdt.Name = "txtsdt"
        Me.txtsdt.Size = New System.Drawing.Size(373, 44)
        Me.txtsdt.TabIndex = 11
        '
        'txtdiachi
        '
        Me.txtdiachi.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdiachi.Location = New System.Drawing.Point(282, 248)
        Me.txtdiachi.Name = "txtdiachi"
        Me.txtdiachi.Size = New System.Drawing.Size(373, 44)
        Me.txtdiachi.TabIndex = 12
        '
        'txttenkh
        '
        Me.txttenkh.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttenkh.Location = New System.Drawing.Point(282, 163)
        Me.txttenkh.Name = "txttenkh"
        Me.txttenkh.Size = New System.Drawing.Size(373, 44)
        Me.txttenkh.TabIndex = 13
        '
        'txtmakh
        '
        Me.txtmakh.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmakh.Location = New System.Drawing.Point(282, 75)
        Me.txtmakh.Name = "txtmakh"
        Me.txtmakh.Size = New System.Drawing.Size(373, 44)
        Me.txtmakh.TabIndex = 14
        '
        'lblsdt
        '
        Me.lblsdt.AutoSize = True
        Me.lblsdt.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsdt.Location = New System.Drawing.Point(32, 338)
        Me.lblsdt.Name = "lblsdt"
        Me.lblsdt.Size = New System.Drawing.Size(163, 33)
        Me.lblsdt.TabIndex = 7
        Me.lblsdt.Text = "Số điện thoại"
        '
        'lbltenkh
        '
        Me.lbltenkh.AutoSize = True
        Me.lbltenkh.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltenkh.Location = New System.Drawing.Point(32, 163)
        Me.lbltenkh.Name = "lbltenkh"
        Me.lbltenkh.Size = New System.Drawing.Size(190, 33)
        Me.lbltenkh.TabIndex = 8
        Me.lbltenkh.Text = "Tên khách hàng"
        '
        'lbldiachi
        '
        Me.lbldiachi.AutoSize = True
        Me.lbldiachi.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldiachi.Location = New System.Drawing.Point(32, 248)
        Me.lbldiachi.Name = "lbldiachi"
        Me.lbldiachi.Size = New System.Drawing.Size(96, 33)
        Me.lbldiachi.TabIndex = 9
        Me.lbldiachi.Text = "Địa chỉ"
        '
        'lblmakh
        '
        Me.lblmakh.AutoSize = True
        Me.lblmakh.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmakh.Location = New System.Drawing.Point(32, 75)
        Me.lblmakh.Name = "lblmakh"
        Me.lblmakh.Size = New System.Drawing.Size(185, 33)
        Me.lblmakh.TabIndex = 10
        Me.lblmakh.Text = "Mã khách hàng"
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.ForeColor = System.Drawing.Color.Blue
        Me.label1.Location = New System.Drawing.Point(90, 9)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(495, 45)
        Me.label1.TabIndex = 6
        Me.label1.Text = "QUẢN LÝ KHÁCH HÀNG"
        '
        'frmkhachhang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(729, 619)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.dgvkhachhang)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txtsdt)
        Me.Controls.Add(Me.txtdiachi)
        Me.Controls.Add(Me.txttenkh)
        Me.Controls.Add(Me.txtmakh)
        Me.Controls.Add(Me.lblsdt)
        Me.Controls.Add(Me.lbltenkh)
        Me.Controls.Add(Me.lbldiachi)
        Me.Controls.Add(Me.lblmakh)
        Me.Controls.Add(Me.label1)
        Me.Name = "frmkhachhang"
        Me.Text = "frmkhachhang"
        CType(Me.dgvkhachhang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents btnthoat As Button
    Private WithEvents dgvkhachhang As DataGridView
    Private WithEvents btnxoa As Button
    Private WithEvents btnsua As Button
    Private WithEvents btnthem As Button
    Private WithEvents txtsdt As TextBox
    Private WithEvents txtdiachi As TextBox
    Private WithEvents txttenkh As TextBox
    Private WithEvents txtmakh As TextBox
    Private WithEvents lblsdt As Label
    Private WithEvents lbltenkh As Label
    Private WithEvents lbldiachi As Label
    Private WithEvents lblmakh As Label
    Private WithEvents label1 As Label
End Class

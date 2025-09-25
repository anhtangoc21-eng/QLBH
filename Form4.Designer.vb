<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmhoadon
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
        Me.dgvhoadon = New System.Windows.Forms.DataGridView()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.dtpngaylap = New System.Windows.Forms.DateTimePicker()
        Me.txtmahd = New System.Windows.Forms.TextBox()
        Me.lblngaylap = New System.Windows.Forms.Label()
        Me.lblmakh = New System.Windows.Forms.Label()
        Me.lblmahd = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        Me.cbomakh = New System.Windows.Forms.ComboBox()
        CType(Me.dgvhoadon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvhoadon
        '
        Me.dgvhoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvhoadon.Location = New System.Drawing.Point(1, 316)
        Me.dgvhoadon.Name = "dgvhoadon"
        Me.dgvhoadon.RowHeadersWidth = 62
        Me.dgvhoadon.RowTemplate.Height = 28
        Me.dgvhoadon.Size = New System.Drawing.Size(849, 165)
        Me.dgvhoadon.TabIndex = 19
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(667, 256)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(97, 39)
        Me.btnthoat.TabIndex = 14
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(471, 256)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(97, 39)
        Me.btnxoa.TabIndex = 16
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(258, 256)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(100, 39)
        Me.btnsua.TabIndex = 17
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(67, 256)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(100, 39)
        Me.btnthem.TabIndex = 18
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'dtpngaylap
        '
        Me.dtpngaylap.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpngaylap.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpngaylap.Location = New System.Drawing.Point(641, 142)
        Me.dtpngaylap.Name = "dtpngaylap"
        Me.dtpngaylap.Size = New System.Drawing.Size(161, 40)
        Me.dtpngaylap.TabIndex = 12
        '
        'txtmahd
        '
        Me.txtmahd.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmahd.Location = New System.Drawing.Point(224, 104)
        Me.txtmahd.Name = "txtmahd"
        Me.txtmahd.Size = New System.Drawing.Size(263, 40)
        Me.txtmahd.TabIndex = 11
        '
        'lblngaylap
        '
        Me.lblngaylap.AutoSize = True
        Me.lblngaylap.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblngaylap.Location = New System.Drawing.Point(508, 149)
        Me.lblngaylap.Name = "lblngaylap"
        Me.lblngaylap.Size = New System.Drawing.Size(114, 33)
        Me.lblngaylap.TabIndex = 8
        Me.lblngaylap.Text = "Ngày lập"
        '
        'lblmakh
        '
        Me.lblmakh.AutoSize = True
        Me.lblmakh.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmakh.Location = New System.Drawing.Point(35, 191)
        Me.lblmakh.Name = "lblmakh"
        Me.lblmakh.Size = New System.Drawing.Size(185, 33)
        Me.lblmakh.TabIndex = 9
        Me.lblmakh.Text = "Mã khách hàng"
        '
        'lblmahd
        '
        Me.lblmahd.AutoSize = True
        Me.lblmahd.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmahd.Location = New System.Drawing.Point(35, 104)
        Me.lblmahd.Name = "lblmahd"
        Me.lblmahd.Size = New System.Drawing.Size(149, 33)
        Me.lblmahd.TabIndex = 10
        Me.lblmahd.Text = "Mã hóa đơn"
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.ForeColor = System.Drawing.Color.Blue
        Me.label1.Location = New System.Drawing.Point(220, 21)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(402, 45)
        Me.label1.TabIndex = 7
        Me.label1.Text = "QUẢN LÝ HÓA ĐƠN"
        '
        'cbomakh
        '
        Me.cbomakh.Font = New System.Drawing.Font("Times New Roman", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbomakh.FormattingEnabled = True
        Me.cbomakh.Location = New System.Drawing.Point(225, 191)
        Me.cbomakh.Name = "cbomakh"
        Me.cbomakh.Size = New System.Drawing.Size(262, 41)
        Me.cbomakh.TabIndex = 13
        '
        'frmhoadon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(852, 481)
        Me.Controls.Add(Me.dgvhoadon)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.cbomakh)
        Me.Controls.Add(Me.dtpngaylap)
        Me.Controls.Add(Me.txtmahd)
        Me.Controls.Add(Me.lblngaylap)
        Me.Controls.Add(Me.lblmakh)
        Me.Controls.Add(Me.lblmahd)
        Me.Controls.Add(Me.label1)
        Me.Name = "frmhoadon"
        Me.Text = "frmhoadon"
        CType(Me.dgvhoadon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents dgvhoadon As DataGridView
    Private WithEvents btnthoat As Button
    Private WithEvents btnxoa As Button
    Private WithEvents btnsua As Button
    Private WithEvents btnthem As Button
    Private WithEvents dtpngaylap As DateTimePicker
    Private WithEvents txtmahd As TextBox
    Private WithEvents lblngaylap As Label
    Private WithEvents lblmakh As Label
    Private WithEvents lblmahd As Label
    Private WithEvents label1 As Label
    Private WithEvents cbomakh As ComboBox
End Class

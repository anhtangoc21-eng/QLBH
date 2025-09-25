Imports System.Configuration
Imports System.Data.SqlClient

Public Class frmchitiethoadon
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MyDB").ConnectionString
    Dim conn As SqlConnection
    Private Sub LoadData()
        conn = New SqlConnection(connectionString)
        Dim query As String = "SELECT MAHD, MASP, SOLUONG, DONGIA, (SOLUONG * DONGIA) AS THANHTIEN FROM chitiethoadon"
        Dim da As New SqlDataAdapter(query, conn)
        Dim dt As New DataTable()
        da.Fill(dt)
        dgvchitiethoadon.DataSource = dt
        dgvchitiethoadon.Columns("MAHD").HeaderText = "Mã hóa đơn"
        dgvchitiethoadon.Columns("MASP").HeaderText = "Mã sản phẩm"
        dgvchitiethoadon.Columns("SOLUONG").HeaderText = "Số lượng"
        dgvchitiethoadon.Columns("DONGIA").HeaderText = "Đơn giá"
        dgvchitiethoadon.Columns("THANHTIEN").HeaderText = "Thành tiền"
        cbomahd.DataSource = dt
        cbomahd.ValueMember = "MAHD"
        cbomasp.ValueMember = "MASP"
        cbomasp.SelectedIndex = -1
    End Sub
    Private Sub frmchitiethoadon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
    Private Sub TinhThanhTien()
        Dim soLuong As Integer
        Dim donGia As Decimal

        If Integer.TryParse(txtsoluong.Text, soLuong) AndAlso Decimal.TryParse(txtdongia.Text, donGia) Then
            txtthanhtien.Text = (soLuong * donGia).ToString("0")
        Else
            txtthanhtien.Text = "0"
        End If
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "INSERT INTO chitiethoadon (MAHD,MASP,SOLUONG,DONGIA,THANHTIEN) VALUES (@MAHD, @MASP, @SOLUONG, @DONGIA, @THANHTIEN)"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAHD", cbomahd.Text)
        cmd.Parameters.AddWithValue("@MASP", cbomasp.Text)
        cmd.Parameters.AddWithValue("@SOLUONG", txtsoluong.Text)
        cmd.Parameters.AddWithValue("@DONGIA", txtdongia.Text)
        cmd.Parameters.AddWithValue("@THANHTIEN", txtthanhtien.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        conn = New SqlConnection(connectionString)
        conn.Open()
        Dim query As String = "UPDATE chitiethoadon SET MAHD=@MAHD, MASP=@MASP, SOLUONG=@SOLUONG, DONGIA=@DONGIA, THANHTIEN=@THANHTIEN"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAHD", cbomahd.Text)
        cmd.Parameters.AddWithValue("@MASP", cbomasp.Text)
        cmd.Parameters.AddWithValue("@SOLUONG", txtsoluong.Text)
        cmd.Parameters.AddWithValue("@DONGIA", txtdongia.Text)
        cmd.Parameters.AddWithValue("@THANHTIEN", txtthanhtien.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "DELETE FROM chitiethoadon WHERE MAHD=@MAHD"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAHD", cbomahd.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub

    Private Sub dgvchitiethoadon_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvchitiethoadon.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvchitiethoadon.Rows(e.RowIndex)
            cbomahd.Text = row.Cells("MAHD").Value.ToString()
            cbomasp.Text = row.Cells("MASP").Value.ToString()
            txtsoluong.Text = row.Cells("SOLUONG").Value.ToString()
            txtdongia.Text = row.Cells("DONGIA").Value.ToString()
            txtthanhtien.Text = row.Cells("THANHTIEN").Value.ToString()
        End If
    End Sub
End Class
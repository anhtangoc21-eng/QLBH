Imports System.Data.SqlClient
Imports System.Configuration

Public Class frmkhachhang
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MyDB").ConnectionString
    Dim conn As SqlConnection
    Private Sub LoadData()
        conn = New SqlConnection(connectionString)
        Dim query As String = "SELECT * FROM khachhang"
        Dim da As New SqlDataAdapter(query, conn)
        Dim dt As New DataTable()
        da.Fill(dt)
        dgvkhachhang.DataSource = dt
        dgvkhachhang.Columns("MAKH").HeaderText = "Mã khách hàng"
        dgvkhachhang.Columns("TENKH").HeaderText = "Tên khách hàng"
        dgvkhachhang.Columns("DIACHI").HeaderText = "Địa chỉ"
        dgvkhachhang.Columns("SĐT").HeaderText = "Số điện thoại"
    End Sub
    Private Sub frmkhachhang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "INSERT INTO khachhang (MAKH,TENKH,DIACHI,SDT) VALUES (@MAKH, @TENKH, @DIACHI, @SĐT)"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAKH", txtmakh.Text)
        cmd.Parameters.AddWithValue("@TENKH", txttenkh.Text)
        cmd.Parameters.AddWithValue("@DIACHI", txtdiachi.Text)
        cmd.Parameters.AddWithValue("@SĐT", txtsdt.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        conn = New SqlConnection(connectionString)
        conn.Open()
        Dim query As String = "UPDATE khachhang SET TENKH=@TENKH, DIACHI=@DIACHI, SĐT=@SĐT WHERE MAKH=@MAKH"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAKH", txtmakh.Text)
        cmd.Parameters.AddWithValue("@TENKH", txttenkh.Text)
        cmd.Parameters.AddWithValue("@DIACHI", txtdiachi.Text)
        cmd.Parameters.AddWithValue("@SĐT", txtsdt.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "DELETE FROM khachhang WHERE MAKH=@MAKH"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAKH", txtmakh.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub

    Private Sub dgvkhachhang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvkhachhang.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvkhachhang.Rows(e.RowIndex)
            txtmakh.Text = row.Cells("MAKH").Value.ToString()
            txttenkh.Text = row.Cells("TENKH").Value.ToString()
            txtdiachi.Text = row.Cells("DIACHI").Value.ToString()
            txtsdt.Text = row.Cells("SĐT").Value.ToString()
        End If
    End Sub
End Class
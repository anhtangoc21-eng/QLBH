Imports System.Configuration
Imports System.Data.SqlClient

Public Class frmsanpham
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MyDB").ConnectionString
    Dim conn As SqlConnection
    Private Sub LoadData()
        conn = New SqlConnection(connectionString)
        Dim query As String = "SELECT * FROM sanpham"
        Dim da As New SqlDataAdapter(query, conn)
        Dim dt As New DataTable()
        da.Fill(dt)
        dgvsanpham.DataSource = dt
        dgvsanpham.Columns("MASP").HeaderText = "Mã sản phẩm"
        dgvsanpham.Columns("TENSP").HeaderText = "Tên sản phẩm"
        dgvsanpham.Columns("SOLUONG").HeaderText = "Số lượng"
        dgvsanpham.Columns("DONGIA").HeaderText = "Đơn giá"
    End Sub
    Private Sub frmsanpham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "INSERT INTO sanpham (MASP,TENSP,SOLUONG,DONGIA) VALUES (@MASP, @TENSP, @SOLUONG, @DONGIA)"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MASP", txtmasp.Text)
        cmd.Parameters.AddWithValue("@TENSP", txttensp.Text)
        cmd.Parameters.AddWithValue("@SOLUONG", txtsoluong.Text)
        cmd.Parameters.AddWithValue("@DONGIA", txtdongia.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        conn = New SqlConnection(connectionString)
        conn.Open()
        Dim query As String = "UPDATE sanpham SET MASP=@MASP, TENSP=@TENSP, SOLUONG=@SOLUONG, DONGIA=@DONGIA WHERE MASP=@MASP"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MASP", txtmasp.Text)
        cmd.Parameters.AddWithValue("@TENSP", txttensp.Text)
        cmd.Parameters.AddWithValue("@SOLUONG", txtsoluong.Text)
        cmd.Parameters.AddWithValue("@DONGIA", txtdongia.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "DELETE FROM sanpham WHERE MASP=@MASP"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MASP", txtmasp.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub

    Private Sub dgvsanpham_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvsanpham.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvsanpham.Rows(e.RowIndex)
            txtmasp.Text = row.Cells("MASP").Value.ToString()
            txttensp.Text = row.Cells("TENSP").Value.ToString()
            txtsoluong.Text = row.Cells("SOLUONG").Value.ToString()
            txtdongia.Text = row.Cells("DONGIA").Value.ToString()
        End If
    End Sub
End Class
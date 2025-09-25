Imports System.Configuration
Imports System.Data.SqlClient

Public Class frmhoadon
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MyDB").ConnectionString
    Dim conn As SqlConnection
    Private Sub LoadData()
        conn = New SqlConnection(connectionString)
        Dim query As String = "SELECT * FROM hoadon"
        Dim da As New SqlDataAdapter(query, conn)
        Dim dt As New DataTable()
        da.Fill(dt)
        dgvhoadon.DataSource = dt
        dgvhoadon.Columns("MAHD").HeaderText = "Mã hóa đơn"
        dgvhoadon.Columns("NGAYLAP").HeaderText = "Ngày lập"
        dgvhoadon.Columns("MAKH").HeaderText = "Mã khách hàng"
        cbomakh.DataSource = dt
        cbomakh.ValueMember = "MaKH"
        cbomakh.SelectedIndex = -1
    End Sub
    Private Sub frmhoadon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "INSERT INTO hoadon (MAHD,NGAYLAP,MAKH) VALUES (@MAHD, @NGAYLAP, @MAKH)"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAHD", txtmahd.Text)
        cmd.Parameters.AddWithValue("@NGAYLAP", dtpngaylap.Text)
        cmd.Parameters.AddWithValue("@MAKH", cbomakh.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        conn = New SqlConnection(connectionString)
        conn.Open()
        Dim query As String = "UPDATE hoadon SET MAHD=@MAHD, NGAYLAP=@NGAYLAP, MAKH=@MAKH WHERE MAHD=@MAHD"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAHD", txtmahd.Text)
        cmd.Parameters.AddWithValue("@NGAYLAP", dtpngaylap.Text)
        cmd.Parameters.AddWithValue("@MAKH", cbomakh.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        conn = New SqlConnection(connectionString)
        conn.Open()

        Dim query As String = "DELETE FROM hoadon WHERE MAHD=@MAHD"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@MAHD", txtmahd.Text)

        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub

    Private Sub dgvhoadon_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvhoadon.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvhoadon.Rows(e.RowIndex)
            txtmahd.Text = row.Cells("MAHD").Value.ToString()
            dtpngaylap.Text = row.Cells("NGAYLAP").Value.ToString()
            cbomakh.Text = row.Cells("MAKH").Value.ToString()
        End If
    End Sub
End Class
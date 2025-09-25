Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub btnqlkh_Click(sender As Object, e As EventArgs) Handles btnqlkh.Click
        Dim f As New frmkhachhang()
        f.ShowDialog()
    End Sub

    Private Sub btnqlsp_Click(sender As Object, e As EventArgs) Handles btnqlsp.Click
        Dim f As New frmsanpham()
        f.ShowDialog()
    End Sub

    Private Sub btnqlhd_Click(sender As Object, e As EventArgs) Handles btnqlhd.Click
        Dim f As New frmhoadon()
        f.ShowDialog()
    End Sub

    Private Sub btncthd_Click(sender As Object, e As EventArgs) Handles btncthd.Click
        Dim f As New frmchitiethoadon()
        f.ShowDialog()
    End Sub
End Class
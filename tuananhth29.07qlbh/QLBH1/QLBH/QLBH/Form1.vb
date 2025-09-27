Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class Form1

    Private ReadOnly connectionString As String =
    "Server=DESKTOP-8J5FMA1\MSSQLSERVER01;Database=QLBH;User Id=sa;Password=123456;TrustServerCertificate=True"


    Private dt As New DataTable()
    Private dv As DataView

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.DesignMode Then Return

        txtMaSP.ReadOnly = True
        CauHinhLuoi()
        TaiLaiDuLieu()
        GanSuKienChonDong()
    End Sub

    Private Sub CauHinhLuoi()
        With dgvSanPham
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AllowUserToAddRows = False
        End With
    End Sub

    Private Sub TaiLaiDuLieu()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim sql As String = "
                    SELECT MaSP, TenSP, DonVi, DonGia, SoLuong
                    FROM dbo.SanPham
                    ORDER BY MaSP DESC;"
                Using da As New SqlDataAdapter(sql, conn)
                    dt.Clear()
                    da.Fill(dt)
                End Using
            End Using

            dv = New DataView(dt)
            dgvSanPham.DataSource = dv

        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GanSuKienChonDong()
        AddHandler dgvSanPham.SelectionChanged,
            Sub()
                If dgvSanPham.CurrentRow Is Nothing Then Return
                Dim r = dgvSanPham.CurrentRow
                If r Is Nothing OrElse r.Index < 0 Then Return

                txtMaSP.Text = SafeCell(r, "MaSP")
                txtTenSP.Text = SafeCell(r, "TenSP")
                txtDonVi.Text = SafeCell(r, "DonVi")
                txtDonGia.Text = SafeCell(r, "DonGia")
                txtSoLuong.Text = SafeCell(r, "SoLuong")
            End Sub
    End Sub

    Private Function SafeCell(row As DataGridViewRow, colName As String) As String
        Try
            Dim v = row.Cells(colName).Value
            Return If(v Is Nothing OrElse v Is DBNull.Value, "", v.ToString())
        Catch
            Return ""
        End Try
    End Function

    Private Function KiemTraNhap(requireId As Boolean) As Boolean
        If requireId AndAlso String.IsNullOrWhiteSpace(txtMaSP.Text) Then
            MessageBox.Show("Chưa chọn bản ghi để sửa/xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtTenSP.Text) Then
            MessageBox.Show("Tên sản phẩm không được để trống.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTenSP.Focus() : Return False
        End If

        If String.IsNullOrWhiteSpace(txtDonVi.Text) Then
            MessageBox.Show("Đơn vị không được để trống.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDonVi.Focus() : Return False
        End If

        Dim gia As Decimal
        If Not Decimal.TryParse(txtDonGia.Text, gia) OrElse gia < 0D Then
            MessageBox.Show("Đơn giá không hợp lệ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDonGia.Focus() : Return False
        End If

        Dim sl As Integer
        If Not Integer.TryParse(txtSoLuong.Text, sl) OrElse sl < 0 Then
            MessageBox.Show("Số lượng phải là số nguyên không âm.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSoLuong.Focus() : Return False
        End If

        Return True
    End Function

    ' ===== THÊM =====
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If Not KiemTraNhap(requireId:=False) Then Return

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand("
                    INSERT INTO dbo.SanPham (TenSP, DonVi, DonGia, SoLuong)
                    VALUES (@TenSP, @DonVi, @DonGia, @SoLuong);", conn)

                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim())
                    cmd.Parameters.AddWithValue("@DonVi", txtDonVi.Text.Trim())
                    cmd.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = Decimal.Parse(txtDonGia.Text)
                    cmd.Parameters("@DonGia").Precision = 18
                    cmd.Parameters("@DonGia").Scale = 2
                    cmd.Parameters.AddWithValue("@SoLuong", CInt(txtSoLuong.Text))

                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Đã thêm sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        TaiLaiDuLieu()
                        XoaTrang()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===== SỬA =====
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If Not KiemTraNhap(requireId:=True) Then Return

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand("
                    UPDATE dbo.SanPham
                    SET TenSP=@TenSP, DonVi=@DonVi, DonGia=@DonGia, SoLuong=@SoLuong
                    WHERE MaSP=@MaSP;", conn)

                    cmd.Parameters.AddWithValue("@MaSP", CInt(txtMaSP.Text))
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim())
                    cmd.Parameters.AddWithValue("@DonVi", txtDonVi.Text.Trim())
                    cmd.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = Decimal.Parse(txtDonGia.Text)
                    cmd.Parameters("@DonGia").Precision = 18
                    cmd.Parameters("@DonGia").Scale = 2
                    cmd.Parameters.AddWithValue("@SoLuong", CInt(txtSoLuong.Text))

                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        TaiLaiDuLieu()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===== XÓA =====
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If String.IsNullOrWhiteSpace(txtMaSP.Text) Then
            MessageBox.Show("Chưa chọn sản phẩm để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa bản ghi này?", "Xác nhận",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Return

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand("DELETE FROM dbo.SanPham WHERE MaSP=@MaSP;", conn)
                    cmd.Parameters.AddWithValue("@MaSP", CInt(txtMaSP.Text))
                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Đã xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        TaiLaiDuLieu()
                        XoaTrang()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===== RELOAD (TẢI LẠI) =====
    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        txtTimKiem.Clear()
        If dv IsNot Nothing Then dv.RowFilter = ""
        TaiLaiDuLieu()
        XoaTrang()
        MessageBox.Show("Dữ liệu đã được tải lại.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ===== THOÁT =====
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub XoaTrang()
        txtMaSP.Clear()
        txtTenSP.Clear()
        txtDonVi.Clear()
        txtDonGia.Clear()
        txtSoLuong.Clear()
        txtTenSP.Focus()
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        If dv Is Nothing Then Return

        Dim kw As String = txtTimKiem.Text.Replace("'", "''").Trim()
        If String.IsNullOrWhiteSpace(kw) Then
            dv.RowFilter = "" : Return
        End If

        dv.RowFilter =
            $"CONVERT(MaSP,'System.String') LIKE '%{kw}%' OR " &
            $"CONVERT(TenSP,'System.String') LIKE '%{kw}%'"

        If dv.Count = 0 Then
            MessageBox.Show("Không tìm thấy sản phẩm phù hợp!", "Kết quả tìm kiếm",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            dv.RowFilter = ""
        End If
    End Sub

    Private Sub dgvSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSanPham.CellClick
        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvSanPham.Rows.Count Then
            Dim r = dgvSanPham.Rows(e.RowIndex)
            txtMaSP.Text = SafeCell(r, "MaSP")
            txtTenSP.Text = SafeCell(r, "TenSP")
            txtDonVi.Text = SafeCell(r, "DonVi")
            txtDonGia.Text = SafeCell(r, "DonGia")
            txtSoLuong.Text = SafeCell(r, "SoLuong")
        End If
    End Sub

    Private Sub txtSoLuong_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSoLuong.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

    Private Sub txtDonGia_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDonGia.KeyPress
        If Char.IsControl(e.KeyChar) Then Return
        If Char.IsDigit(e.KeyChar) Then Return
        If e.KeyChar = "."c AndAlso Not txtDonGia.Text.Contains("."c) Then Return
        e.Handled = True
    End Sub

    Private Sub dgvSanPham_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSanPham.CellContentClick

    End Sub
End Class

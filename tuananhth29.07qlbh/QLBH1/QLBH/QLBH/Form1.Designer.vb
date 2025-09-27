<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Label1 = New Label()
        txtMaSP = New TextBox()
        btnThem = New Button()
        dgvSanPham = New DataGridView()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        btnSua = New Button()
        txtTimKiem = New TextBox()
        txtDonGia = New TextBox()
        txtDonVi = New TextBox()
        txtTenSP = New TextBox()
        txtSoLuong = New TextBox()
        btnXoa = New Button()
        btnReload = New Button()
        btnThoat = New Button()
        btnTimKiem = New Button()
        CType(dgvSanPham, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.Highlight
        Label1.Location = New Point(399, 53)
        Label1.Name = "Label1"
        Label1.Size = New Size(298, 38)
        Label1.TabIndex = 0
        Label1.Text = "QUẢN LÝ BÁN HÀNG"
        ' 
        ' txtMaSP
        ' 
        txtMaSP.Location = New Point(187, 215)
        txtMaSP.Name = "txtMaSP"
        txtMaSP.Size = New Size(160, 27)
        txtMaSP.TabIndex = 1
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(281, 683)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(94, 29)
        btnThem.TabIndex = 2
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' dgvSanPham
        ' 
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvSanPham.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvSanPham.DefaultCellStyle = DataGridViewCellStyle2
        dgvSanPham.Location = New Point(131, 340)
        dgvSanPham.Name = "dgvSanPham"
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Control
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvSanPham.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvSanPham.RowHeadersWidth = 51
        dgvSanPham.Size = New Size(873, 292)
        dgvSanPham.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(131, 222)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 20)
        Label2.TabIndex = 4
        Label2.Text = "Mã SP"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(746, 222)
        Label3.Name = "Label3"
        Label3.Size = New Size(72, 20)
        Label3.TabIndex = 5
        Label3.Text = "Số Lượng"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(449, 281)
        Label4.Name = "Label4"
        Label4.Size = New Size(63, 20)
        Label4.TabIndex = 6
        Label4.Text = "Đơn Gía"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(449, 218)
        Label5.Name = "Label5"
        Label5.Size = New Size(54, 20)
        Label5.TabIndex = 7
        Label5.Text = "Đơn Vị"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(131, 281)
        Label6.Name = "Label6"
        Label6.Size = New Size(52, 20)
        Label6.TabIndex = 8
        Label6.Text = "Tên SP"
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(399, 683)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(94, 29)
        btnSua.TabIndex = 9
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' txtTimKiem
        ' 
        txtTimKiem.Location = New Point(722, 138)
        txtTimKiem.Name = "txtTimKiem"
        txtTimKiem.Size = New Size(182, 27)
        txtTimKiem.TabIndex = 10
        ' 
        ' txtDonGia
        ' 
        txtDonGia.Location = New Point(520, 274)
        txtDonGia.Name = "txtDonGia"
        txtDonGia.Size = New Size(160, 27)
        txtDonGia.TabIndex = 11
        ' 
        ' txtDonVi
        ' 
        txtDonVi.Location = New Point(520, 215)
        txtDonVi.Name = "txtDonVi"
        txtDonVi.Size = New Size(160, 27)
        txtDonVi.TabIndex = 12
        ' 
        ' txtTenSP
        ' 
        txtTenSP.Location = New Point(187, 278)
        txtTenSP.Name = "txtTenSP"
        txtTenSP.Size = New Size(160, 27)
        txtTenSP.TabIndex = 13
        ' 
        ' txtSoLuong
        ' 
        txtSoLuong.Location = New Point(846, 215)
        txtSoLuong.Name = "txtSoLuong"
        txtSoLuong.Size = New Size(160, 27)
        txtSoLuong.TabIndex = 14
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(529, 683)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(94, 29)
        btnXoa.TabIndex = 15
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnReload
        ' 
        btnReload.Location = New Point(661, 683)
        btnReload.Name = "btnReload"
        btnReload.Size = New Size(94, 29)
        btnReload.TabIndex = 16
        btnReload.Text = "Tải lại"
        btnReload.UseVisualStyleBackColor = True
        ' 
        ' btnThoat
        ' 
        btnThoat.Location = New Point(796, 683)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(94, 29)
        btnThoat.TabIndex = 17
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Location = New Point(910, 136)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(94, 29)
        btnTimKiem.TabIndex = 18
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        ClientSize = New Size(1115, 755)
        Controls.Add(dgvSanPham)
        Controls.Add(btnTimKiem)
        Controls.Add(btnThoat)
        Controls.Add(btnReload)
        Controls.Add(btnXoa)
        Controls.Add(txtSoLuong)
        Controls.Add(txtTenSP)
        Controls.Add(txtDonVi)
        Controls.Add(txtDonGia)
        Controls.Add(txtTimKiem)
        Controls.Add(btnSua)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnThem)
        Controls.Add(txtMaSP)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvSanPham, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents dgvSanPham As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents btnSua As Button
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents txtDonGia As TextBox
    Friend WithEvents txtDonVi As TextBox
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnReload As Button
    Friend WithEvents btnThoat As Button
    Friend WithEvents btnTimKiem As Button

End Class

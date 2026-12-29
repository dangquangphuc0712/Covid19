using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Covid19.BLL;
using Covid19.DAL.Models;

namespace Covid19
{
    public partial class Form1 : Form
    {
        private readonly TinhTrangBLL _ttBLL = new TinhTrangBLL();
        private readonly BenhNhanBLL _bnBLL = new BenhNhanBLL();

        // Khai báo các Control giao diện
        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem mnuChucNang = null!, mnuThongKe = null!, mnuBieuDo = null!, mnuThoat = null!;
        private GroupBox grpThongTin = null!;
        private TextBox txtMaBN = null!, txtTenBN = null!, txtGhiChu = null!;
        private ComboBox cboTinhTrang = null!, cboLayNhiemTu = null!;
        private Button btnCapNhat = null!, btnThoat = null!;
        private DataGridView dgvBenhNhan = null!;

        public Form1()
        {
            InitializeComponent();
            VeGiaoDien();
        }

        private void VeGiaoDien()
        {
            this.Controls.Clear();
            this.Text = "Quản lý thông tin bệnh nhân";
            this.ClientSize = new Size(960, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. MenuStrip
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem("Chức năng");

            mnuThongKe = new ToolStripMenuItem("Thống Kê")
            {
                ShortcutKeys = Keys.Control | Keys.R
            };
            mnuThongKe.Click += mnuThongKe_Click;

            mnuBieuDo = new ToolStripMenuItem("Biểu đồ thống kê")
            {
                ShortcutKeys = Keys.Control | Keys.T
            };
            mnuBieuDo.Click += mnuBieuDo_Click;

            mnuThoat = new ToolStripMenuItem("Thoát");
            mnuThoat.Click += mnuThoat_Click;

            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuBieuDo, mnuThoat });
            menuStrip1.Items.Add(mnuChucNang);
            this.MainMenuStrip = menuStrip1;

            // 2. GroupBox "Thông tin bệnh nhân" (bên trái)
            grpThongTin = new GroupBox
            {
                Text = "Thông tin bệnh nhân",
                Location = new Point(15, 35),
                Size = new Size(370, 465)
            };

            Label lblMaBN = new Label { Text = "Mã bệnh nhân", Location = new Point(15, 35), AutoSize = true };
            txtMaBN = new TextBox { Location = new Point(130, 32), Size = new Size(220, 23) };

            Label lblTenBN = new Label { Text = "Tên bệnh nhân", Location = new Point(15, 75), AutoSize = true };
            txtTenBN = new TextBox { Location = new Point(130, 72), Size = new Size(220, 23) };

            Label lblTinhTrang = new Label { Text = "Tình trạng", Location = new Point(15, 115), AutoSize = true };
            cboTinhTrang = new ComboBox
            {
                Location = new Point(130, 112),
                Size = new Size(220, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblGhiChu = new Label { Text = "Ghi chú", Location = new Point(15, 155), AutoSize = true };
            txtGhiChu = new TextBox
            {
                Location = new Point(130, 152),
                Size = new Size(220, 180),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            Label lblLayNhiem = new Label { Text = "Lây nhiễm từ", Location = new Point(15, 350), AutoSize = true };
            cboLayNhiemTu = new ComboBox
            {
                Location = new Point(130, 347),
                Size = new Size(220, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnCapNhat = new Button { Text = "Cập Nhật", Location = new Point(130, 400), Size = new Size(100, 35) };
            btnCapNhat.Click += btnCapNhat_Click;

            btnThoat = new Button { Text = "Thoát", Location = new Point(250, 400), Size = new Size(100, 35) };
            btnThoat.Click += btnThoat_Click;

            grpThongTin.Controls.AddRange(new Control[]
            {
                lblMaBN, txtMaBN,
                lblTenBN, txtTenBN,
                lblTinhTrang, cboTinhTrang,
                lblGhiChu, txtGhiChu,
                lblLayNhiem, cboLayNhiemTu,
                btnCapNhat, btnThoat
            });

            // 3. DataGridView (bên phải)
            dgvBenhNhan = new DataGridView
            {
                Location = new Point(400, 42),
                Size = new Size(545, 458),
                ReadOnly = true,
                AllowUserToAddRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;

            this.Controls.Add(grpThongTin);
            this.Controls.Add(dgvBenhNhan);
            this.Controls.Add(menuStrip1);

            this.Load += Form1_Load;
        }

        // ===== CÂU 3: KHI LOAD FORM =====
        private async void Form1_Load(object? sender, EventArgs e)
        {
            await TaiComboBoxTinhTrangAsync();
            await TaiDuLieuAsync();
            DatMacDinh();
        }

        private async Task TaiComboBoxTinhTrangAsync()
        {
            cboTinhTrang.DataSource = await _ttBLL.LayTatCaAsync();
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";
        }

        private async Task TaiDuLieuAsync()
        {
            cboLayNhiemTu.DataSource = await _bnBLL.LayDanhSachMaBenhNhanChoComboBoxAsync();

            dgvBenhNhan.DataSource = null;
            dgvBenhNhan.DataSource = await _bnBLL.LayDanhSachHienThiAsync();
        }

        private void DatMacDinh()
        {
            txtMaBN.Clear();
            txtTenBN.Clear();
            txtGhiChu.Clear();
            if (cboTinhTrang.Items.Count > 0) cboTinhTrang.SelectedIndex = 0;
            if (cboLayNhiemTu.Items.Count > 0) cboLayNhiemTu.SelectedIndex = 0;
            txtMaBN.Focus();
        }

        // ===== CÂU 4: CHỌN 1 DÒNG TRÊN DATAGRIDVIEW =====
        private void dgvBenhNhan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is BenhNhanHienThi item)
            {
                txtMaBN.Text = item.MaBN;
                txtTenBN.Text = item.TenBN;
                cboTinhTrang.SelectedValue = item.MaTT;
                txtGhiChu.Text = item.GhiChu ?? "";

                if (string.IsNullOrWhiteSpace(item.BNTXG))
                    cboLayNhiemTu.SelectedIndex = 0;
                else
                    cboLayNhiemTu.SelectedItem = item.BNTXG;
            }
        }

        // ===== CÂU 5: NÚT CẬP NHẬT =====
        private async void btnCapNhat_Click(object? sender, EventArgs e)
        {
            try
            {
                BenhNhan bn = new BenhNhan
                {
                    MaBN = txtMaBN.Text.Trim(),
                    TenBN = txtTenBN.Text.Trim(),
                    MaTT = Convert.ToInt32(cboTinhTrang.SelectedValue),
                    GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                    BNTXG = string.IsNullOrWhiteSpace(cboLayNhiemTu.Text) ? null : cboLayNhiemTu.Text
                };

                await _bnBLL.LuuAsync(bn);

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await TaiDuLieuAsync();
                DatMacDinh();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== MENU CÂU 6 & CÂU 8 (Sẽ nối Form ở Chặng 3) =====
        private void mnuThongKe_Click(object? sender, EventArgs e)
        {
            // Sẽ mở frmThongKe ở Chặng 3
        }

        private void mnuBieuDo_Click(object? sender, EventArgs e)
        {
            // Sẽ mở frmBieuDo ở Chặng 3
        }

        private void btnThoat_Click(object? sender, EventArgs e) => this.Close();
        private void mnuThoat_Click(object? sender, EventArgs e) => this.Close();
    }
}
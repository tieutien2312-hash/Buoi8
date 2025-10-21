using BUS;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmQLTinhHinh : Form
    {
        public frmQLTinhHinh()
        {
            InitializeComponent();
        }
        readonly DiaPhuongService diaPhuongService=new DiaPhuongService();
        readonly TrangThaiService trangThaiService=new TrangThaiService();
        private void frmQLTinhHinh_Load(object sender, EventArgs e)
        {
            var listDP = diaPhuongService.GetAll();
            loadData(listDP);
            var listTT= trangThaiService.GetAll();
            loadTrangThai(listTT);

        }
        private void loadTrangThai(List<TrangThai> listTT)
        {
            cmbTT.SelectedIndex = -1;
            cmbTT.DataSource = listTT;
            cmbTT.DisplayMember = "TenTT";
            cmbTT.ValueMember = "MaTT";
        }
        private void loadData(List<DiaPhuong> listDP)
        {
            dgvDP.Rows.Clear();
            foreach (var i in listDP) 
            {
                int index = dgvDP.Rows.Add();
                dgvDP.Rows[index].Cells[0].Value = i.MaDP;
                dgvDP.Rows[index].Cells[1].Value = i.TenDP;
                dgvDP.Rows[index].Cells[2].Value = i.SoCaNhiemMoi;
                dgvDP.Rows[index].Cells[3].Value = trangThaiService.FindById(i.MaTT).TenTT;
            }

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maDP = txtMaDP.Text.Trim();
            string tenDP = txtTenDP.Text.Trim();
            int SCNM = int.Parse(txtSCN.Text.Trim());
            var trangThai = ((TrangThai)cmbTT.SelectedItem).MaTT;

            // 1. Kiểm tra nhập đủ thông tin
            if (string.IsNullOrEmpty(maDP) || string.IsNullOrEmpty(tenDP) || string.IsNullOrEmpty(txtSCN.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra Mã ĐP phải là 3 ký tự và số ca ≥ 0
            if (maDP.Length != 3)
            {
                MessageBox.Show("Mã địa phương phải gồm 3 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (SCNM < 0)
            {
                MessageBox.Show("Số ca nhiễm mới phải ≥ 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (diaPhuongService.FindById(maDP) != null)
            {
                MessageBox.Show("Mã Địa phương đã tồn tại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return ;
            }
            // 3. Thêm dữ liệu vào CSDL (ví dụ với Entity Framework)
            DiaPhuong dp = new DiaPhuong
            {
                MaDP = maDP,
                TenDP = tenDP,
                SoCaNhiemMoi = SCNM,
                MaTT=trangThai
            };
            diaPhuongService.Them(dp);         

            MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 4. Cập nhật lại DataGridView
            loadData(diaPhuongService.GetAll());

            // 5. Xóa giá trị nhập liệu (về mặc định)
            ResetForm();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string maDP = txtMaDP.Text.Trim();
            string tenDP = txtTenDP.Text.Trim();
            int SCNM = int.Parse(txtSCN.Text.Trim());
            var trangThai = ((TrangThai)cmbTT.SelectedItem).MaTT;
            if (string.IsNullOrEmpty(maDP))
            {
                MessageBox.Show("Vui lòng nhập Mã địa phương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            
            DiaPhuong dp = diaPhuongService.FindById(maDP);
            if (dp == null)
            {
                 MessageBox.Show("Không tìm thấy thông tin địa phương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return;
            }
            // Lưu lại trạng thái cũ
            int trangThaiCu = dp.MaTT;

            // Kiểm tra có thay đổi trạng thái hay không
            if (trangThai!=trangThaiCu)
            {
                 DialogResult result = MessageBox.Show(
                     $"Địa phương có sự thay đổi trạng thái từ {trangThaiCu} -> {trangThai}?\nBạn có chắc muốn cập nhật?",
                    "Xác nhận thay đổi",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                 );

                 if (result == DialogResult.No)
                 {
                     return;
                 }
            }
            DiaPhuong dpm = new DiaPhuong
            {
                 MaDP = maDP,
                 TenDP = tenDP,
                 SoCaNhiemMoi = SCNM,
                 MaTT = trangThai
            };
            if(diaPhuongService.CapNhat(dpm))
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else {MessageBox.Show("Cập nhật không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            // 4. Cập nhật lại DataGridView
            loadData(diaPhuongService.GetAll());
            // 5. Xóa giá trị nhập liệu (về mặc định)
            ResetForm();            
        }
        private void ResetForm()
        {
            // Xóa trắng các ô nhập liệu
            txtMaDP.Clear();
            txtTenDP.Clear();
            txtSCN.Clear();
            // Đặt lại ComboBox trạng thái về mặc định
            cmbTT.SelectedIndex = -1;
            // Đặt con trỏ vào ô Mã Địa Phương
            txtMaDP.Focus();
            // (Tuỳ chọn) bỏ chọn hàng trong DataGridView
            dgvDP.ClearSelection();
        }

        private void dgvDP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDP.Rows.Count)
            {
                DataGridViewRow row = dgvDP.Rows[e.RowIndex];
                txtMaDP.Text = row.Cells[0].Value.ToString();
                var dp = diaPhuongService.FindById(txtMaDP.Text);
                txtTenDP.Text = dp.TenDP.ToString();
                txtSCN.Text = dp.SoCaNhiemMoi.ToString();
                cmbTT.SelectedValue = dp.MaTT;

            }            
        }

        private void menuSX_Click(object sender, EventArgs e)
        {
            loadData(diaPhuongService.SapXep());
            diaPhuongService.SXGiam = !diaPhuongService.SXGiam;
        }

        private void menuNhomNguyCo_Click(object sender, EventArgs e)
        {
            loadData(diaPhuongService.NhomNguyCo());
        }

        private void menuXuatBC_Click(object sender, EventArgs e)
        {
            frmXuatBaoCao frmBC= new frmXuatBaoCao();
            frmBC.Show();
        }
    }
}

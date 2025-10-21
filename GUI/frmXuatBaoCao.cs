using BUS;
using DAL.Model;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace GUI
{
    public partial class frmXuatBaoCao : Form
    {
        public frmXuatBaoCao()
        {
            InitializeComponent();
        }
        readonly DiaPhuongService diaPhuongService = new DiaPhuongService();
        readonly TrangThaiService trangThaiService = new TrangThaiService();
        private void frmXuatBaoCao_Load(object sender, EventArgs e)
        {
            var listTT = trangThaiService.GetAll();
            loadTrangThai(listTT);
        }
        private void loadTrangThai(List<TrangThai> listTT)
        {
            cmbTT.SelectedIndex = -1;
            cmbTT.DataSource = listTT;
            cmbTT.DisplayMember = "TenTT";
            cmbTT.ValueMember = "MaTT";
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            int maTT = ((TrangThai)cmbTT.SelectedItem).MaTT;

            //Lấy dữ liệu cần hiển thị
            var dsLoc = diaPhuongService.NhomTT(maTT);
            string tenTT = trangThaiService.FindById(maTT).TenTT;
            reportViewerTrangThai.LocalReport.ReportPath = "ReportTrangThai.rdlc";
            reportViewerTrangThai.LocalReport.DataSources.Clear();
            reportViewerTrangThai.LocalReport.DataSources.Add(new ReportDataSource("DataSetQLTH", dsLoc));
            reportViewerTrangThai.LocalReport.SetParameters(new ReportParameter("pTrangThai", tenTT));
            reportViewerTrangThai.RefreshReport();

        }

    }
}

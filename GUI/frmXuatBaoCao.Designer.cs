using System.Windows.Forms;

namespace GUI
{
    partial class frmXuatBaoCao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbTT = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnXem = new System.Windows.Forms.Button();
            this.reportViewerTrangThai = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // cmbTT
            // 
            this.cmbTT.FormattingEnabled = true;
            this.cmbTT.Location = new System.Drawing.Point(287, 26);
            this.cmbTT.Name = "cmbTT";
            this.cmbTT.Size = new System.Drawing.Size(295, 24);
            this.cmbTT.TabIndex = 4;
            this.cmbTT.UseWaitCursor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(177, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Trạng thái";
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(636, 24);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(85, 28);
            this.btnXem.TabIndex = 5;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // reportViewerTrangThai
            // 
            this.reportViewerTrangThai.AutoScroll = true;
            this.reportViewerTrangThai.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.reportViewerTrangThai.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.reportViewerTrangThai.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.reportViewerTrangThai.LocalReport.ReportPath = "";
            this.reportViewerTrangThai.Location = new System.Drawing.Point(0, 76);
            this.reportViewerTrangThai.Name = "ReportViewer";
            this.reportViewerTrangThai.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.reportViewerTrangThai.ServerReport.BearerToken = null;
            this.reportViewerTrangThai.Size = new System.Drawing.Size(925, 476);
            this.reportViewerTrangThai.TabIndex = 0;
            // 
            // frmXuatBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(925, 552);
            this.Controls.Add(this.reportViewerTrangThai);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.cmbTT);
            this.Controls.Add(this.label4);
            this.Name = "frmXuatBaoCao";
            this.Text = "Trạng thái";
            this.Load += new System.EventHandler(this.frmXuatBaoCao_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbTT;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnXem;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerTrangThai;
    }
}
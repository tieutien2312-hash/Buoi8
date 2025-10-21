namespace GUI
{
    partial class frmQLTinhHinh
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.cmbTT = new System.Windows.Forms.ComboBox();
            this.txtSCN = new System.Windows.Forms.TextBox();
            this.txtTenDP = new System.Windows.Forms.TextBox();
            this.txtMaDP = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvDP = new System.Windows.Forms.DataGridView();
            this.MaDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoCaNhiemMoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSX = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNhomNguyCo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuXuatBC = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDP)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnCapNhat);
            this.groupBox1.Controls.Add(this.btnThem);
            this.groupBox1.Controls.Add(this.cmbTT);
            this.groupBox1.Controls.Add(this.txtSCN);
            this.groupBox1.Controls.Add(this.txtTenDP);
            this.groupBox1.Controls.Add(this.txtMaDP);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(47, 112);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(374, 318);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin";
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Location = new System.Drawing.Point(251, 239);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(102, 37);
            this.btnCapNhat.TabIndex = 3;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(136, 239);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(102, 37);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // cmbTT
            // 
            this.cmbTT.FormattingEnabled = true;
            this.cmbTT.Location = new System.Drawing.Point(158, 185);
            this.cmbTT.Name = "cmbTT";
            this.cmbTT.Size = new System.Drawing.Size(195, 24);
            this.cmbTT.TabIndex = 2;
            // 
            // txtSCN
            // 
            this.txtSCN.Location = new System.Drawing.Point(158, 140);
            this.txtSCN.Name = "txtSCN";
            this.txtSCN.Size = new System.Drawing.Size(195, 22);
            this.txtSCN.TabIndex = 1;
            // 
            // txtTenDP
            // 
            this.txtTenDP.Location = new System.Drawing.Point(158, 95);
            this.txtTenDP.Name = "txtTenDP";
            this.txtTenDP.Size = new System.Drawing.Size(195, 22);
            this.txtTenDP.TabIndex = 1;
            // 
            // txtMaDP
            // 
            this.txtMaDP.Location = new System.Drawing.Point(158, 50);
            this.txtMaDP.Name = "txtMaDP";
            this.txtMaDP.Size = new System.Drawing.Size(195, 22);
            this.txtMaDP.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 186);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Trạng thái";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Số ca nhiễm mới";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tên Địa phương";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã địa phương";
            // 
            // dgvDP
            // 
            this.dgvDP.AllowUserToAddRows = false;
            this.dgvDP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDP.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaDP,
            this.TenDP,
            this.SoCaNhiemMoi,
            this.TenTT});
            this.dgvDP.Location = new System.Drawing.Point(457, 119);
            this.dgvDP.Name = "dgvDP";
            this.dgvDP.RowHeadersWidth = 51;
            this.dgvDP.RowTemplate.Height = 24;
            this.dgvDP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDP.Size = new System.Drawing.Size(639, 310);
            this.dgvDP.TabIndex = 1;
            this.dgvDP.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDP_CellClick);
            // 
            // MaDP
            // 
            this.MaDP.HeaderText = "Mã ĐP";
            this.MaDP.MinimumWidth = 6;
            this.MaDP.Name = "MaDP";
            // 
            // TenDP
            // 
            this.TenDP.HeaderText = "Tên ĐP";
            this.TenDP.MinimumWidth = 6;
            this.TenDP.Name = "TenDP";
            // 
            // SoCaNhiemMoi
            // 
            this.SoCaNhiemMoi.HeaderText = "Số ca nhiễm";
            this.SoCaNhiemMoi.MinimumWidth = 6;
            this.SoCaNhiemMoi.Name = "SoCaNhiemMoi";
            // 
            // TenTT
            // 
            this.TenTT.HeaderText = "Trạng thái";
            this.TenTT.MinimumWidth = 6;
            this.TenTT.Name = "TenTT";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label5.Location = new System.Drawing.Point(429, 58);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(348, 29);
            this.label5.TabIndex = 2;
            this.label5.Text = "TÌNH HÌNH DỊCH COVID-19";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chứcNăngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1143, 28);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            this.chứcNăngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSX,
            this.menuNhomNguyCo,
            this.toolStripSeparator1,
            this.menuXuatBC});
            this.chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            this.chứcNăngToolStripMenuItem.Size = new System.Drawing.Size(93, 24);
            this.chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // menuSX
            // 
            this.menuSX.Name = "menuSX";
            this.menuSX.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.menuSX.Size = new System.Drawing.Size(319, 26);
            this.menuSX.Text = "Sắp xếp theo số ca nhiễm";
            this.menuSX.Click += new System.EventHandler(this.menuSX_Click);
            // 
            // menuNhomNguyCo
            // 
            this.menuNhomNguyCo.Name = "menuNhomNguyCo";
            this.menuNhomNguyCo.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.menuNhomNguyCo.Size = new System.Drawing.Size(319, 26);
            this.menuNhomNguyCo.Text = "Các địa phương nhóm nguy cơ";
            this.menuNhomNguyCo.Click += new System.EventHandler(this.menuNhomNguyCo_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(316, 6);
            // 
            // menuXuatBC
            // 
            this.menuXuatBC.Name = "menuXuatBC";
            this.menuXuatBC.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.menuXuatBC.Size = new System.Drawing.Size(319, 26);
            this.menuXuatBC.Text = "Xuất báo cáo";
            this.menuXuatBC.Click += new System.EventHandler(this.menuXuatBC_Click);
            // 
            // frmQLTinhHinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1143, 499);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvDP);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmQLTinhHinh";
            this.Text = "Quản lý địa phương";
            this.Load += new System.EventHandler(this.frmQLTinhHinh_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDP)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cmbTT;
        private System.Windows.Forms.TextBox txtSCN;
        private System.Windows.Forms.TextBox txtTenDP;
        private System.Windows.Forms.TextBox txtMaDP;
        private System.Windows.Forms.DataGridView dgvDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoCaNhiemMoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenTT;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem chứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuSX;
        private System.Windows.Forms.ToolStripMenuItem menuNhomNguyCo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuXuatBC;
    }
}


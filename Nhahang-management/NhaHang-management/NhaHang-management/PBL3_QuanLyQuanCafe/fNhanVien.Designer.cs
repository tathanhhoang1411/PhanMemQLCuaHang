namespace PBL3_QuanLyQuanCafe
{
    partial class fNhanVien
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvEmployer = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.iconButtonXoaSP = new FontAwesome.Sharp.IconButton();
            this.iconButtonIn = new FontAwesome.Sharp.IconButton();
            this.comboBoxDanhMuc = new System.Windows.Forms.ComboBox();
            this.iconButtonTimkiem = new FontAwesome.Sharp.IconButton();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.iconButtonThemSP = new FontAwesome.Sharp.IconButton();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployer)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvEmployer
            // 
            this.dgvEmployer.AllowUserToAddRows = false;
            this.dgvEmployer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployer.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmployer.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEmployer.ColumnHeadersHeight = 32;
            this.dgvEmployer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmployer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column2,
            this.Column10,
            this.Column9,
            this.Column7});
            this.dgvEmployer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmployer.GridColor = System.Drawing.Color.White;
            this.dgvEmployer.Location = new System.Drawing.Point(0, 58);
            this.dgvEmployer.Margin = new System.Windows.Forms.Padding(2);
            this.dgvEmployer.Name = "dgvEmployer";
            this.dgvEmployer.RowHeadersVisible = false;
            this.dgvEmployer.RowHeadersWidth = 51;
            this.dgvEmployer.RowTemplate.Height = 24;
            this.dgvEmployer.Size = new System.Drawing.Size(1184, 543);
            this.dgvEmployer.TabIndex = 8;
            this.dgvEmployer.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployer_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.iconButtonXoaSP);
            this.panel1.Controls.Add(this.iconButtonIn);
            this.panel1.Controls.Add(this.comboBoxDanhMuc);
            this.panel1.Controls.Add(this.iconButtonTimkiem);
            this.panel1.Controls.Add(this.textBoxName);
            this.panel1.Controls.Add(this.iconButtonThemSP);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1184, 58);
            this.panel1.TabIndex = 2;
            // 
            // iconButtonXoaSP
            // 
            this.iconButtonXoaSP.BackColor = System.Drawing.Color.White;
            this.iconButtonXoaSP.FlatAppearance.BorderSize = 0;
            this.iconButtonXoaSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonXoaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonXoaSP.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.iconButtonXoaSP.IconColor = System.Drawing.Color.Red;
            this.iconButtonXoaSP.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonXoaSP.IconSize = 32;
            this.iconButtonXoaSP.Location = new System.Drawing.Point(850, 5);
            this.iconButtonXoaSP.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonXoaSP.Name = "iconButtonXoaSP";
            this.iconButtonXoaSP.Size = new System.Drawing.Size(110, 50);
            this.iconButtonXoaSP.TabIndex = 18;
            this.iconButtonXoaSP.Text = "Xoá ";
            this.iconButtonXoaSP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonXoaSP.UseVisualStyleBackColor = false;
            this.iconButtonXoaSP.Click += new System.EventHandler(this.iconButtonXoaSP_Click);
            // 
            // iconButtonIn
            // 
            this.iconButtonIn.BackColor = System.Drawing.Color.White;
            this.iconButtonIn.FlatAppearance.BorderSize = 0;
            this.iconButtonIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonIn.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.iconButtonIn.IconColor = System.Drawing.Color.Red;
            this.iconButtonIn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonIn.IconSize = 32;
            this.iconButtonIn.Location = new System.Drawing.Point(960, 5);
            this.iconButtonIn.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonIn.Name = "iconButtonIn";
            this.iconButtonIn.Size = new System.Drawing.Size(104, 48);
            this.iconButtonIn.TabIndex = 16;
            this.iconButtonIn.Text = "In";
            this.iconButtonIn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonIn.UseVisualStyleBackColor = false;
            // 
            // comboBoxDanhMuc
            // 
            this.comboBoxDanhMuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxDanhMuc.FormattingEnabled = true;
            this.comboBoxDanhMuc.Items.AddRange(new object[] {
            "Tất cả ",
            "Quản Lý",
            "Pha Chế",
            "Phục Vụ",
            "Thu Ngân"});
            this.comboBoxDanhMuc.Location = new System.Drawing.Point(360, 15);
            this.comboBoxDanhMuc.Margin = new System.Windows.Forms.Padding(2);
            this.comboBoxDanhMuc.Name = "comboBoxDanhMuc";
            this.comboBoxDanhMuc.Size = new System.Drawing.Size(150, 28);
            this.comboBoxDanhMuc.TabIndex = 15;
            // 
            // iconButtonTimkiem
            // 
            this.iconButtonTimkiem.BackColor = System.Drawing.Color.White;
            this.iconButtonTimkiem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.iconButtonTimkiem.FlatAppearance.BorderSize = 0;
            this.iconButtonTimkiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonTimkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonTimkiem.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonTimkiem.IconChar = FontAwesome.Sharp.IconChar.Search;
            this.iconButtonTimkiem.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonTimkiem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonTimkiem.IconSize = 32;
            this.iconButtonTimkiem.Location = new System.Drawing.Point(540, 5);
            this.iconButtonTimkiem.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonTimkiem.Name = "iconButtonTimkiem";
            this.iconButtonTimkiem.Size = new System.Drawing.Size(104, 48);
            this.iconButtonTimkiem.TabIndex = 1;
            this.iconButtonTimkiem.Text = "Tìm";
            this.iconButtonTimkiem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonTimkiem.UseVisualStyleBackColor = true;
            this.iconButtonTimkiem.Click += new System.EventHandler(this.iconButtonTimkiem_Click);
            // 
            // textBoxName
            // 
            this.textBoxName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxName.ForeColor = System.Drawing.Color.Gray;
            this.textBoxName.Location = new System.Drawing.Point(25, 15);
            this.textBoxName.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(300, 28);
            this.textBoxName.TabIndex = 5;
            this.textBoxName.Text = "Nhập tên nhân viên";
            this.textBoxName.Click += new System.EventHandler(this.textBoxName_Click_1);
            this.textBoxName.TextChanged += new System.EventHandler(this.textBoxName_TextChanged_1);
            // 
            // iconButtonThemSP
            // 
            this.iconButtonThemSP.BackColor = System.Drawing.Color.White;
            this.iconButtonThemSP.FlatAppearance.BorderSize = 0;
            this.iconButtonThemSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonThemSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonThemSP.IconChar = FontAwesome.Sharp.IconChar.PlusCircle;
            this.iconButtonThemSP.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonThemSP.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonThemSP.IconSize = 32;
            this.iconButtonThemSP.Location = new System.Drawing.Point(740, 5);
            this.iconButtonThemSP.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonThemSP.Name = "iconButtonThemSP";
            this.iconButtonThemSP.Size = new System.Drawing.Size(104, 48);
            this.iconButtonThemSP.TabIndex = 3;
            this.iconButtonThemSP.Text = "Thêm ";
            this.iconButtonThemSP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonThemSP.UseVisualStyleBackColor = false;
            this.iconButtonThemSP.Click += new System.EventHandler(this.iconButtonThemSP_Click);
            // 
            // Column1
            // 
            this.Column1.FillWeight = 70F;
            this.Column1.HeaderText = "STT";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Tên";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "SĐT";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Địa Chỉ";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Giới tính";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Ngày tháng năm sinh";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column10
            // 
            this.Column10.HeaderText = "Vai trò";
            this.Column10.MinimumWidth = 6;
            this.Column10.Name = "Column10";
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Tài khoản";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Mật khẩu";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            // 
            // fNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 601);
            this.Controls.Add(this.dgvEmployer);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "fNhanVien";
            this.Text = "fNhanVien";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployer)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private FontAwesome.Sharp.IconButton iconButtonThemSP;
        private System.Windows.Forms.TextBox textBoxName;
        private FontAwesome.Sharp.IconButton iconButtonTimkiem;
        private System.Windows.Forms.ComboBox comboBoxDanhMuc;
        private FontAwesome.Sharp.IconButton iconButtonIn;
        private FontAwesome.Sharp.IconButton iconButtonXoaSP;
        public System.Windows.Forms.DataGridView dgvEmployer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
    }
}
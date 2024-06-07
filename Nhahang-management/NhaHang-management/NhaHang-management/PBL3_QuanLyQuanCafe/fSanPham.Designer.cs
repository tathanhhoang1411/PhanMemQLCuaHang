namespace PBL3_QuanLyQuanCafe
{
    partial class fSanPham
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fSanPham));
            this.dataGridViewSanPham = new System.Windows.Forms.DataGridView();
            this.Colunm5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewImageColumn();
            this.textBoxFoodName = new System.Windows.Forms.TextBox();
            this.comboBoxDanhMuc = new System.Windows.Forms.ComboBox();
            this.iconButtonTimkiem = new FontAwesome.Sharp.IconButton();
            this.iconButtonXoaSP = new FontAwesome.Sharp.IconButton();
            this.iconButtonCapnhatSP = new FontAwesome.Sharp.IconButton();
            this.iconButtonThemSP = new FontAwesome.Sharp.IconButton();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.iconButtonIn = new FontAwesome.Sharp.IconButton();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSanPham)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewSanPham
            // 
            this.dataGridViewSanPham.AllowUserToAddRows = false;
            this.dataGridViewSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSanPham.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridViewSanPham.ColumnHeadersHeight = 32;
            this.dataGridViewSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Colunm5,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column8});
            this.dataGridViewSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewSanPham.GridColor = System.Drawing.Color.White;
            this.dataGridViewSanPham.Location = new System.Drawing.Point(0, 58);
            this.dataGridViewSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridViewSanPham.Name = "dataGridViewSanPham";
            this.dataGridViewSanPham.RowHeadersWidth = 51;
            this.dataGridViewSanPham.RowTemplate.Height = 120;
            this.dataGridViewSanPham.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewSanPham.Size = new System.Drawing.Size(1184, 543);
            this.dataGridViewSanPham.TabIndex = 0;
            // 
            // Colunm5
            // 
            this.Colunm5.FillWeight = 70F;
            this.Colunm5.HeaderText = "ID";
            this.Colunm5.MinimumWidth = 6;
            this.Colunm5.Name = "Colunm5";
            // 
            // Column1
            // 
            this.Column1.FillWeight = 120F;
            this.Column1.HeaderText = "Tên";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.FillWeight = 70F;
            this.Column2.HeaderText = "Danh mục";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Đơn vị";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Giá";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            // 
            // Column8
            // 
            this.Column8.FillWeight = 50F;
            this.Column8.HeaderText = "Hình ảnh";
            this.Column8.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            // 
            // textBoxFoodName
            // 
            this.textBoxFoodName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFoodName.ForeColor = System.Drawing.Color.Gray;
            this.textBoxFoodName.Location = new System.Drawing.Point(25, 15);
            this.textBoxFoodName.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxFoodName.Name = "textBoxFoodName";
            this.textBoxFoodName.Size = new System.Drawing.Size(300, 28);
            this.textBoxFoodName.TabIndex = 5;
            this.textBoxFoodName.Text = "Nhập ID hoặc tên sản phẩm";
            this.textBoxFoodName.Click += new System.EventHandler(this.textBoxFoodName_Click);
            this.textBoxFoodName.TextChanged += new System.EventHandler(this.textBoxFoodName_TextChanged);
            // 
            // comboBoxDanhMuc
            // 
            this.comboBoxDanhMuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxDanhMuc.FormattingEnabled = true;
            this.comboBoxDanhMuc.Location = new System.Drawing.Point(360, 15);
            this.comboBoxDanhMuc.Margin = new System.Windows.Forms.Padding(2);
            this.comboBoxDanhMuc.Name = "comboBoxDanhMuc";
            this.comboBoxDanhMuc.Size = new System.Drawing.Size(150, 28);
            this.comboBoxDanhMuc.TabIndex = 6;
            this.comboBoxDanhMuc.SelectedIndexChanged += new System.EventHandler(this.comboBoxDanhMuc_SelectedIndexChanged);
            // 
            // iconButtonTimkiem
            // 
            this.iconButtonTimkiem.BackColor = System.Drawing.Color.White;
            this.iconButtonTimkiem.FlatAppearance.BorderSize = 0;
            this.iconButtonTimkiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonTimkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonTimkiem.IconChar = FontAwesome.Sharp.IconChar.Search;
            this.iconButtonTimkiem.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonTimkiem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonTimkiem.IconSize = 32;
            this.iconButtonTimkiem.Location = new System.Drawing.Point(540, 5);
            this.iconButtonTimkiem.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonTimkiem.Name = "iconButtonTimkiem";
            this.iconButtonTimkiem.Size = new System.Drawing.Size(110, 50);
            this.iconButtonTimkiem.TabIndex = 7;
            this.iconButtonTimkiem.Text = "Tìm";
            this.iconButtonTimkiem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonTimkiem.UseVisualStyleBackColor = false;
            this.iconButtonTimkiem.Click += new System.EventHandler(this.iconButtonTimkiem_Click);
            // 
            // iconButtonXoaSP
            // 
            this.iconButtonXoaSP.BackColor = System.Drawing.Color.White;
            this.iconButtonXoaSP.FlatAppearance.BorderSize = 0;
            this.iconButtonXoaSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonXoaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonXoaSP.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.iconButtonXoaSP.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonXoaSP.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonXoaSP.IconSize = 32;
            this.iconButtonXoaSP.Location = new System.Drawing.Point(960, 5);
            this.iconButtonXoaSP.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonXoaSP.Name = "iconButtonXoaSP";
            this.iconButtonXoaSP.Size = new System.Drawing.Size(110, 50);
            this.iconButtonXoaSP.TabIndex = 4;
            this.iconButtonXoaSP.Text = "Xoá ";
            this.iconButtonXoaSP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonXoaSP.UseVisualStyleBackColor = false;
            this.iconButtonXoaSP.Click += new System.EventHandler(this.iconButtonXoaSP_Click);
            // 
            // iconButtonCapnhatSP
            // 
            this.iconButtonCapnhatSP.BackColor = System.Drawing.Color.White;
            this.iconButtonCapnhatSP.FlatAppearance.BorderSize = 0;
            this.iconButtonCapnhatSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonCapnhatSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonCapnhatSP.IconChar = FontAwesome.Sharp.IconChar.PencilAlt;
            this.iconButtonCapnhatSP.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonCapnhatSP.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonCapnhatSP.IconSize = 32;
            this.iconButtonCapnhatSP.Location = new System.Drawing.Point(850, 5);
            this.iconButtonCapnhatSP.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonCapnhatSP.Name = "iconButtonCapnhatSP";
            this.iconButtonCapnhatSP.Size = new System.Drawing.Size(110, 50);
            this.iconButtonCapnhatSP.TabIndex = 3;
            this.iconButtonCapnhatSP.Text = "Sửa";
            this.iconButtonCapnhatSP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonCapnhatSP.UseVisualStyleBackColor = false;
            this.iconButtonCapnhatSP.Click += new System.EventHandler(this.iconButtonCapnhatSP_Click);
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
            this.iconButtonThemSP.Size = new System.Drawing.Size(110, 50);
            this.iconButtonThemSP.TabIndex = 2;
            this.iconButtonThemSP.Text = "Thêm ";
            this.iconButtonThemSP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonThemSP.UseVisualStyleBackColor = false;
            this.iconButtonThemSP.Click += new System.EventHandler(this.iconButtonThemSP_Click);
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewImageColumn1.HeaderText = "";
            this.dataGridViewImageColumn1.Image = ((System.Drawing.Image)(resources.GetObject("dataGridViewImageColumn1.Image")));
            this.dataGridViewImageColumn1.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.dataGridViewImageColumn1.MinimumWidth = 6;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.iconButtonIn);
            this.panel1.Controls.Add(this.comboBoxDanhMuc);
            this.panel1.Controls.Add(this.textBoxFoodName);
            this.panel1.Controls.Add(this.iconButtonTimkiem);
            this.panel1.Controls.Add(this.iconButtonXoaSP);
            this.panel1.Controls.Add(this.iconButtonThemSP);
            this.panel1.Controls.Add(this.iconButtonCapnhatSP);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1184, 58);
            this.panel1.TabIndex = 8;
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
            this.iconButtonIn.Location = new System.Drawing.Point(1070, 5);
            this.iconButtonIn.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonIn.Name = "iconButtonIn";
            this.iconButtonIn.Size = new System.Drawing.Size(104, 48);
            this.iconButtonIn.TabIndex = 17;
            this.iconButtonIn.Text = "In";
            this.iconButtonIn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonIn.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1184, 601);
            this.panel2.TabIndex = 9;
            // 
            // fSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 601);
            this.Controls.Add(this.dataGridViewSanPham);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "fSanPham";
            this.Text = "fSanPham";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSanPham)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private FontAwesome.Sharp.IconButton iconButtonThemSP;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private FontAwesome.Sharp.IconButton iconButtonCapnhatSP;
        private FontAwesome.Sharp.IconButton iconButtonXoaSP;
        private System.Windows.Forms.TextBox textBoxFoodName;
        private System.Windows.Forms.ComboBox comboBoxDanhMuc;
        private FontAwesome.Sharp.IconButton iconButtonTimkiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colunm5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewImageColumn Column8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private FontAwesome.Sharp.IconButton iconButtonIn;
        public System.Windows.Forms.DataGridView dataGridViewSanPham;
    }
}
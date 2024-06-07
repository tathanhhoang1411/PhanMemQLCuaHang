namespace PBL3_QuanLyQuanCafe
{
    partial class fDanhMuc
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
            this.dataGridViewDanhMuc = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iconButtonTimkiem = new FontAwesome.Sharp.IconButton();
            this.textBoxCateName = new System.Windows.Forms.TextBox();
            this.iconButtonXoaDM = new FontAwesome.Sharp.IconButton();
            this.iconButtonCapnhatDM = new FontAwesome.Sharp.IconButton();
            this.iconButtonThemDM = new FontAwesome.Sharp.IconButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.iconButtonIn = new FontAwesome.Sharp.IconButton();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDanhMuc)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewDanhMuc
            // 
            this.dataGridViewDanhMuc.AllowUserToAddRows = false;
            this.dataGridViewDanhMuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewDanhMuc.ColumnHeadersHeight = 32;
            this.dataGridViewDanhMuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewDanhMuc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            this.dataGridViewDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewDanhMuc.Location = new System.Drawing.Point(0, 58);
            this.dataGridViewDanhMuc.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridViewDanhMuc.Name = "dataGridViewDanhMuc";
            this.dataGridViewDanhMuc.RowHeadersWidth = 51;
            this.dataGridViewDanhMuc.RowTemplate.Height = 45;
            this.dataGridViewDanhMuc.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewDanhMuc.Size = new System.Drawing.Size(1184, 543);
            this.dataGridViewDanhMuc.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 30F;
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Tên";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Số lượng sản phẩm";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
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
            this.iconButtonTimkiem.Location = new System.Drawing.Point(360, 5);
            this.iconButtonTimkiem.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonTimkiem.Name = "iconButtonTimkiem";
            this.iconButtonTimkiem.Size = new System.Drawing.Size(110, 50);
            this.iconButtonTimkiem.TabIndex = 13;
            this.iconButtonTimkiem.Text = "Tìm";
            this.iconButtonTimkiem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonTimkiem.UseVisualStyleBackColor = false;
            this.iconButtonTimkiem.Click += new System.EventHandler(this.iconButtonTimkiem_Click);
            // 
            // textBoxCateName
            // 
            this.textBoxCateName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCateName.ForeColor = System.Drawing.Color.Gray;
            this.textBoxCateName.Location = new System.Drawing.Point(25, 15);
            this.textBoxCateName.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxCateName.Name = "textBoxCateName";
            this.textBoxCateName.Size = new System.Drawing.Size(300, 28);
            this.textBoxCateName.TabIndex = 11;
            this.textBoxCateName.Text = "Nhập ID hoặc tên danh mục";
            this.textBoxCateName.Click += new System.EventHandler(this.textBoxCateName_Click);
            this.textBoxCateName.TextChanged += new System.EventHandler(this.textBoxCateName_TextChanged);
            // 
            // iconButtonXoaDM
            // 
            this.iconButtonXoaDM.BackColor = System.Drawing.Color.White;
            this.iconButtonXoaDM.FlatAppearance.BorderSize = 0;
            this.iconButtonXoaDM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonXoaDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonXoaDM.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.iconButtonXoaDM.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonXoaDM.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonXoaDM.IconSize = 32;
            this.iconButtonXoaDM.Location = new System.Drawing.Point(960, 5);
            this.iconButtonXoaDM.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonXoaDM.Name = "iconButtonXoaDM";
            this.iconButtonXoaDM.Size = new System.Drawing.Size(110, 50);
            this.iconButtonXoaDM.TabIndex = 10;
            this.iconButtonXoaDM.Text = "Xoá ";
            this.iconButtonXoaDM.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonXoaDM.UseVisualStyleBackColor = false;
            this.iconButtonXoaDM.Click += new System.EventHandler(this.iconButtonXoaDM_Click);
            // 
            // iconButtonCapnhatDM
            // 
            this.iconButtonCapnhatDM.BackColor = System.Drawing.Color.White;
            this.iconButtonCapnhatDM.FlatAppearance.BorderSize = 0;
            this.iconButtonCapnhatDM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonCapnhatDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonCapnhatDM.IconChar = FontAwesome.Sharp.IconChar.PencilAlt;
            this.iconButtonCapnhatDM.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonCapnhatDM.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonCapnhatDM.IconSize = 32;
            this.iconButtonCapnhatDM.Location = new System.Drawing.Point(850, 5);
            this.iconButtonCapnhatDM.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonCapnhatDM.Name = "iconButtonCapnhatDM";
            this.iconButtonCapnhatDM.Size = new System.Drawing.Size(110, 50);
            this.iconButtonCapnhatDM.TabIndex = 9;
            this.iconButtonCapnhatDM.Text = "Sửa";
            this.iconButtonCapnhatDM.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonCapnhatDM.UseVisualStyleBackColor = false;
            this.iconButtonCapnhatDM.Click += new System.EventHandler(this.iconButtonCapnhatDM_Click);
            // 
            // iconButtonThemDM
            // 
            this.iconButtonThemDM.BackColor = System.Drawing.Color.White;
            this.iconButtonThemDM.FlatAppearance.BorderSize = 0;
            this.iconButtonThemDM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonThemDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonThemDM.IconChar = FontAwesome.Sharp.IconChar.PlusCircle;
            this.iconButtonThemDM.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonThemDM.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonThemDM.IconSize = 32;
            this.iconButtonThemDM.Location = new System.Drawing.Point(740, 5);
            this.iconButtonThemDM.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonThemDM.Name = "iconButtonThemDM";
            this.iconButtonThemDM.Size = new System.Drawing.Size(110, 50);
            this.iconButtonThemDM.TabIndex = 8;
            this.iconButtonThemDM.Text = "Thêm ";
            this.iconButtonThemDM.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonThemDM.UseVisualStyleBackColor = false;
            this.iconButtonThemDM.Click += new System.EventHandler(this.iconButtonThemDM_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.iconButtonIn);
            this.panel1.Controls.Add(this.iconButtonXoaDM);
            this.panel1.Controls.Add(this.iconButtonTimkiem);
            this.panel1.Controls.Add(this.iconButtonCapnhatDM);
            this.panel1.Controls.Add(this.textBoxCateName);
            this.panel1.Controls.Add(this.iconButtonThemDM);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1184, 58);
            this.panel1.TabIndex = 14;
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
            this.iconButtonIn.TabIndex = 18;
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
            this.panel2.TabIndex = 15;
            // 
            // fDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 601);
            this.Controls.Add(this.dataGridViewDanhMuc);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "fDanhMuc";
            this.Text = "fDanhMuc";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDanhMuc)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewDanhMuc;
        private FontAwesome.Sharp.IconButton iconButtonTimkiem;
        private System.Windows.Forms.TextBox textBoxCateName;
        private FontAwesome.Sharp.IconButton iconButtonXoaDM;
        private FontAwesome.Sharp.IconButton iconButtonCapnhatDM;
        private FontAwesome.Sharp.IconButton iconButtonThemDM;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private FontAwesome.Sharp.IconButton iconButtonIn;
    }
}
namespace PBL3_QuanLyQuanCafe
{
    partial class fBan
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
            this.iconButtonTimkiem = new FontAwesome.Sharp.IconButton();
            this.comboBoxTrangThai = new System.Windows.Forms.ComboBox();
            this.textBoxTableName = new System.Windows.Forms.TextBox();
            this.iconButtonXoaBan = new FontAwesome.Sharp.IconButton();
            this.iconButtonThemBan = new FontAwesome.Sharp.IconButton();
            this.dataGridViewBan = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.iconButtonIn = new FontAwesome.Sharp.IconButton();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBan)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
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
            this.iconButtonTimkiem.Size = new System.Drawing.Size(104, 48);
            this.iconButtonTimkiem.TabIndex = 14;
            this.iconButtonTimkiem.Text = "Tìm";
            this.iconButtonTimkiem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonTimkiem.UseVisualStyleBackColor = false;
            this.iconButtonTimkiem.Click += new System.EventHandler(this.iconButtonTimkiem_Click);
            // 
            // comboBoxTrangThai
            // 
            this.comboBoxTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxTrangThai.FormattingEnabled = true;
            this.comboBoxTrangThai.Location = new System.Drawing.Point(360, 15);
            this.comboBoxTrangThai.Margin = new System.Windows.Forms.Padding(2);
            this.comboBoxTrangThai.Name = "comboBoxTrangThai";
            this.comboBoxTrangThai.Size = new System.Drawing.Size(150, 28);
            this.comboBoxTrangThai.TabIndex = 13;
            // 
            // textBoxTableName
            // 
            this.textBoxTableName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxTableName.ForeColor = System.Drawing.Color.Gray;
            this.textBoxTableName.Location = new System.Drawing.Point(25, 15);
            this.textBoxTableName.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxTableName.Name = "textBoxTableName";
            this.textBoxTableName.Size = new System.Drawing.Size(300, 28);
            this.textBoxTableName.TabIndex = 12;
            this.textBoxTableName.Text = "Nhập ID hoặc tên bàn";
            this.textBoxTableName.Click += new System.EventHandler(this.textBoxTableName_Click);
            this.textBoxTableName.TextChanged += new System.EventHandler(this.textBoxTableName_TextChanged);
            // 
            // iconButtonXoaBan
            // 
            this.iconButtonXoaBan.BackColor = System.Drawing.Color.White;
            this.iconButtonXoaBan.FlatAppearance.BorderSize = 0;
            this.iconButtonXoaBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonXoaBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonXoaBan.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.iconButtonXoaBan.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonXoaBan.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonXoaBan.IconSize = 32;
            this.iconButtonXoaBan.Location = new System.Drawing.Point(863, 6);
            this.iconButtonXoaBan.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonXoaBan.Name = "iconButtonXoaBan";
            this.iconButtonXoaBan.Size = new System.Drawing.Size(104, 48);
            this.iconButtonXoaBan.TabIndex = 11;
            this.iconButtonXoaBan.Text = "Xoá ";
            this.iconButtonXoaBan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonXoaBan.UseVisualStyleBackColor = false;
            this.iconButtonXoaBan.Click += new System.EventHandler(this.iconButtonXoaBan_Click);
            // 
            // iconButtonThemBan
            // 
            this.iconButtonThemBan.BackColor = System.Drawing.Color.White;
            this.iconButtonThemBan.FlatAppearance.BorderSize = 0;
            this.iconButtonThemBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonThemBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonThemBan.IconChar = FontAwesome.Sharp.IconChar.PlusCircle;
            this.iconButtonThemBan.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonThemBan.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonThemBan.IconSize = 32;
            this.iconButtonThemBan.Location = new System.Drawing.Point(740, 5);
            this.iconButtonThemBan.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonThemBan.Name = "iconButtonThemBan";
            this.iconButtonThemBan.Size = new System.Drawing.Size(104, 48);
            this.iconButtonThemBan.TabIndex = 9;
            this.iconButtonThemBan.Text = "Thêm ";
            this.iconButtonThemBan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonThemBan.UseVisualStyleBackColor = false;
            this.iconButtonThemBan.Click += new System.EventHandler(this.iconButtonThemBan_Click);
            // 
            // dataGridViewBan
            // 
            this.dataGridViewBan.AllowUserToAddRows = false;
            this.dataGridViewBan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBan.ColumnHeadersHeight = 32;
            this.dataGridViewBan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewBan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            this.dataGridViewBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewBan.Location = new System.Drawing.Point(0, 58);
            this.dataGridViewBan.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridViewBan.Name = "dataGridViewBan";
            this.dataGridViewBan.RowHeadersWidth = 32;
            this.dataGridViewBan.RowTemplate.Height = 45;
            this.dataGridViewBan.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewBan.Size = new System.Drawing.Size(1184, 543);
            this.dataGridViewBan.TabIndex = 8;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 60F;
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Tên bàn";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Trạng thái";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.iconButtonIn);
            this.panel1.Controls.Add(this.iconButtonXoaBan);
            this.panel1.Controls.Add(this.iconButtonTimkiem);
            this.panel1.Controls.Add(this.iconButtonThemBan);
            this.panel1.Controls.Add(this.comboBoxTrangThai);
            this.panel1.Controls.Add(this.textBoxTableName);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1184, 58);
            this.panel1.TabIndex = 15;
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
            this.iconButtonIn.Location = new System.Drawing.Point(973, 5);
            this.iconButtonIn.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonIn.Name = "iconButtonIn";
            this.iconButtonIn.Size = new System.Drawing.Size(104, 48);
            this.iconButtonIn.TabIndex = 19;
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
            this.panel2.TabIndex = 16;
            // 
            // fBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 601);
            this.Controls.Add(this.dataGridViewBan);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "fBan";
            this.Text = "fBan";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBan)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton iconButtonTimkiem;
        private System.Windows.Forms.ComboBox comboBoxTrangThai;
        private System.Windows.Forms.TextBox textBoxTableName;
        private FontAwesome.Sharp.IconButton iconButtonXoaBan;
        private FontAwesome.Sharp.IconButton iconButtonThemBan;
        private System.Windows.Forms.DataGridView dataGridViewBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private FontAwesome.Sharp.IconButton iconButtonIn;
    }
}
namespace PBL3_QuanLyQuanCafe
{
    partial class ChartForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.sp_BaoCaoSanPham = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.lblRevenueYear = new System.Windows.Forms.Label();
            this.cbbRevenueYear = new System.Windows.Forms.ComboBox();
            this.drvTotalRevenue = new System.Windows.Forms.DataGridView();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.iconButtonIn = new FontAwesome.Sharp.IconButton();
            this.cbbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.drvFood = new System.Windows.Forms.DataGridView();
            this.chartFood = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.sp_BaoCaoSanPham.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.drvTotalRevenue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.drvFood)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFood)).BeginInit();
            this.SuspendLayout();
            // 
            // sp_BaoCaoSanPham
            // 
            this.sp_BaoCaoSanPham.Controls.Add(this.tabPage1);
            this.sp_BaoCaoSanPham.Controls.Add(this.tabPage2);
            this.sp_BaoCaoSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sp_BaoCaoSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_BaoCaoSanPham.ItemSize = new System.Drawing.Size(110, 50);
            this.sp_BaoCaoSanPham.Location = new System.Drawing.Point(0, 0);
            this.sp_BaoCaoSanPham.Name = "sp_BaoCaoSanPham";
            this.sp_BaoCaoSanPham.SelectedIndex = 0;
            this.sp_BaoCaoSanPham.Size = new System.Drawing.Size(1184, 601);
            this.sp_BaoCaoSanPham.TabIndex = 0;
            this.sp_BaoCaoSanPham.Tag = "sp_BaoCaoSanPham";
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.iconButton1);
            this.tabPage1.Controls.Add(this.lblRevenueYear);
            this.tabPage1.Controls.Add(this.cbbRevenueYear);
            this.tabPage1.Controls.Add(this.drvTotalRevenue);
            this.tabPage1.Controls.Add(this.chartRevenue);
            this.tabPage1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.tabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.ForeColor = System.Drawing.Color.Black;
            this.tabPage1.Location = new System.Drawing.Point(4, 54);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1176, 543);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Doanh thu";
            // 
            // iconButton1
            // 
            this.iconButton1.BackColor = System.Drawing.Color.White;
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.iconButton1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 32;
            this.iconButton1.Location = new System.Drawing.Point(446, 36);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(2);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(104, 48);
            this.iconButton1.TabIndex = 18;
            this.iconButton1.Text = "In";
            this.iconButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // lblRevenueYear
            // 
            this.lblRevenueYear.AutoSize = true;
            this.lblRevenueYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRevenueYear.Location = new System.Drawing.Point(50, 50);
            this.lblRevenueYear.Name = "lblRevenueYear";
            this.lblRevenueYear.Size = new System.Drawing.Size(53, 25);
            this.lblRevenueYear.TabIndex = 10;
            this.lblRevenueYear.Text = "Năm";
            // 
            // cbbRevenueYear
            // 
            this.cbbRevenueYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbRevenueYear.FormattingEnabled = true;
            this.cbbRevenueYear.Items.AddRange(new object[] {
            "2024"});
            this.cbbRevenueYear.Location = new System.Drawing.Point(190, 46);
            this.cbbRevenueYear.Name = "cbbRevenueYear";
            this.cbbRevenueYear.Size = new System.Drawing.Size(150, 33);
            this.cbbRevenueYear.TabIndex = 9;
            this.cbbRevenueYear.SelectedIndexChanged += new System.EventHandler(this.cbbRevenueYear_SelectedIndexChanged);
            // 
            // drvTotalRevenue
            // 
            this.drvTotalRevenue.AllowUserToAddRows = false;
            this.drvTotalRevenue.AllowUserToDeleteRows = false;
            this.drvTotalRevenue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.drvTotalRevenue.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.drvTotalRevenue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.drvTotalRevenue.Location = new System.Drawing.Point(50, 100);
            this.drvTotalRevenue.MultiSelect = false;
            this.drvTotalRevenue.Name = "drvTotalRevenue";
            this.drvTotalRevenue.ReadOnly = true;
            this.drvTotalRevenue.RowHeadersVisible = false;
            this.drvTotalRevenue.RowHeadersWidth = 51;
            this.drvTotalRevenue.RowTemplate.Height = 24;
            this.drvTotalRevenue.Size = new System.Drawing.Size(500, 400);
            this.drvTotalRevenue.TabIndex = 8;
            // 
            // chartRevenue
            // 
            this.chartRevenue.BorderlineColor = System.Drawing.Color.Transparent;
            this.chartRevenue.BorderlineWidth = 3;
            chartArea1.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartRevenue.Legends.Add(legend1);
            this.chartRevenue.Location = new System.Drawing.Point(560, 100);
            this.chartRevenue.Name = "chartRevenue";
            series1.ChartArea = "ChartArea1";
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "Tổng thu";
            this.chartRevenue.Series.Add(series1);
            this.chartRevenue.Size = new System.Drawing.Size(500, 400);
            this.chartRevenue.TabIndex = 7;
            this.chartRevenue.Text = "chart1";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.iconButtonIn);
            this.tabPage2.Controls.Add(this.cbbCategory);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.drvFood);
            this.tabPage2.Controls.Add(this.chartFood);
            this.tabPage2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 54);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1176, 543);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Đồ uống";
            // 
            // iconButtonIn
            // 
            this.iconButtonIn.BackColor = System.Drawing.Color.White;
            this.iconButtonIn.FlatAppearance.BorderSize = 0;
            this.iconButtonIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonIn.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.iconButtonIn.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.iconButtonIn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonIn.IconSize = 32;
            this.iconButtonIn.Location = new System.Drawing.Point(446, 36);
            this.iconButtonIn.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonIn.Name = "iconButtonIn";
            this.iconButtonIn.Size = new System.Drawing.Size(104, 48);
            this.iconButtonIn.TabIndex = 17;
            this.iconButtonIn.Text = "In";
            this.iconButtonIn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonIn.UseVisualStyleBackColor = false;
            this.iconButtonIn.Click += new System.EventHandler(this.iconButtonIn_Click);
            // 
            // cbbCategory
            // 
            this.cbbCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbCategory.FormattingEnabled = true;
            this.cbbCategory.Location = new System.Drawing.Point(190, 48);
            this.cbbCategory.Name = "cbbCategory";
            this.cbbCategory.Size = new System.Drawing.Size(166, 30);
            this.cbbCategory.TabIndex = 6;
            this.cbbCategory.Tag = "LoaiSanPham";
            this.cbbCategory.SelectedIndexChanged += new System.EventHandler(this.cbbCategory_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(50, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Loại sản phẩm:";
            // 
            // drvFood
            // 
            this.drvFood.AllowUserToAddRows = false;
            this.drvFood.AllowUserToDeleteRows = false;
            this.drvFood.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.drvFood.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.drvFood.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.drvFood.Location = new System.Drawing.Point(50, 100);
            this.drvFood.MultiSelect = false;
            this.drvFood.Name = "drvFood";
            this.drvFood.ReadOnly = true;
            this.drvFood.RowHeadersVisible = false;
            this.drvFood.RowHeadersWidth = 51;
            this.drvFood.RowTemplate.Height = 24;
            this.drvFood.Size = new System.Drawing.Size(500, 400);
            this.drvFood.TabIndex = 4;
            // 
            // chartFood
            // 
            chartArea2.Name = "ChartArea1";
            this.chartFood.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartFood.Legends.Add(legend2);
            this.chartFood.Location = new System.Drawing.Point(560, 100);
            this.chartFood.Name = "chartFood";
            this.chartFood.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.IsValueShownAsLabel = true;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartFood.Series.Add(series2);
            this.chartFood.Size = new System.Drawing.Size(500, 400);
            this.chartFood.TabIndex = 2;
            this.chartFood.Text = "chart1";
            // 
            // ChartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 601);
            this.Controls.Add(this.sp_BaoCaoSanPham);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ChartForm";
            this.Text = "ChartForm";
            this.Load += new System.EventHandler(this.ChartForm_Load);
            this.sp_BaoCaoSanPham.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.drvTotalRevenue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.drvFood)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFood)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl sp_BaoCaoSanPham;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label lblRevenueYear;
        private System.Windows.Forms.ComboBox cbbRevenueYear;
        private System.Windows.Forms.DataGridView drvTotalRevenue;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ComboBox cbbCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView drvFood;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFood;
        private FontAwesome.Sharp.IconButton iconButtonIn;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}
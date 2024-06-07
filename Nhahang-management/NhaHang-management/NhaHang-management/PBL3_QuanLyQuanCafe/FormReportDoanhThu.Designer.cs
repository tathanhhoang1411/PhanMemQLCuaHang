
namespace PBL3_QuanLyQuanCafe
{
    partial class FormReportDoanhThu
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
            this.rptDoanhThu = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // rptDoanhThu
            // 
            this.rptDoanhThu.ActiveViewIndex = -1;
            this.rptDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rptDoanhThu.Cursor = System.Windows.Forms.Cursors.Default;
            this.rptDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptDoanhThu.Location = new System.Drawing.Point(0, 0);
            this.rptDoanhThu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rptDoanhThu.Name = "rptDoanhThu";
            this.rptDoanhThu.Size = new System.Drawing.Size(1067, 554);
            this.rptDoanhThu.TabIndex = 0;
            this.rptDoanhThu.ToolPanelWidth = 267;
            // 
            // FormReportDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.rptDoanhThu);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormReportDoanhThu";
            this.Text = "FormReportDoanhThu";
            this.Load += new System.EventHandler(this.FormReportDoanhThu_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public CrystalDecisions.Windows.Forms.CrystalReportViewer rptDoanhThu;
    }
}
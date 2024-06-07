
namespace PBL3_QuanLyQuanCafe
{
    partial class FormReportDoUong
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
            this.rptDoUong = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // rptDoUong
            // 
            this.rptDoUong.ActiveViewIndex = -1;
            this.rptDoUong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rptDoUong.Cursor = System.Windows.Forms.Cursors.Default;
            this.rptDoUong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptDoUong.Location = new System.Drawing.Point(0, 0);
            this.rptDoUong.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rptDoUong.Name = "rptDoUong";
            this.rptDoUong.Size = new System.Drawing.Size(1067, 554);
            this.rptDoUong.TabIndex = 0;
            this.rptDoUong.ToolPanelWidth = 267;
            // 
            // FormReportDoUong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.rptDoUong);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormReportDoUong";
            this.Text = "FormReportDoUong";
            this.Load += new System.EventHandler(this.FormReportDoUong_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public CrystalDecisions.Windows.Forms.CrystalReportViewer rptDoUong;
    }
}
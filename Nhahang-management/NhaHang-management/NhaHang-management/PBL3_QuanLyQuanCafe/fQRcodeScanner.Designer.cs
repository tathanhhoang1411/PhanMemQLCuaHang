namespace PBL3_QuanLyQuanCafe
{
    partial class fQRcodeScanner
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
            this.ptb = new System.Windows.Forms.PictureBox();
            this.txtResultQRCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.ptrContaiQRCode = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ptb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptrContaiQRCode)).BeginInit();
            this.SuspendLayout();
            // 
            // ptb
            // 
            this.ptb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ptb.Location = new System.Drawing.Point(12, 86);
            this.ptb.Name = "ptb";
            this.ptb.Size = new System.Drawing.Size(895, 476);
            this.ptb.TabIndex = 1;
            this.ptb.TabStop = false;
            // 
            // txtResultQRCode
            // 
            this.txtResultQRCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResultQRCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResultQRCode.Location = new System.Drawing.Point(1043, 86);
            this.txtResultQRCode.Multiline = true;
            this.txtResultQRCode.Name = "txtResultQRCode";
            this.txtResultQRCode.ReadOnly = true;
            this.txtResultQRCode.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtResultQRCode.Size = new System.Drawing.Size(221, 476);
            this.txtResultQRCode.TabIndex = 2;
            this.txtResultQRCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(925, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "kết quả=>";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(552, 36);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(113, 20);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Quét mã QR";
            // 
            // ptrContaiQRCode
            // 
            this.ptrContaiQRCode.Location = new System.Drawing.Point(1043, 374);
            this.ptrContaiQRCode.Name = "ptrContaiQRCode";
            this.ptrContaiQRCode.Size = new System.Drawing.Size(221, 188);
            this.ptrContaiQRCode.TabIndex = 5;
            this.ptrContaiQRCode.TabStop = false;
            // 
            // fQRcodeScanner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1292, 584);
            this.Controls.Add(this.ptrContaiQRCode);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtResultQRCode);
            this.Controls.Add(this.ptb);
            this.Name = "fQRcodeScanner";
            this.Text = "fQRcodeScanercs";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.fQRcodeScanner_FormClosed);
            this.Load += new System.EventHandler(this.fQRcodeScanner_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptrContaiQRCode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox ptb;
        private System.Windows.Forms.TextBox txtResultQRCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox ptrContaiQRCode;
    }
}
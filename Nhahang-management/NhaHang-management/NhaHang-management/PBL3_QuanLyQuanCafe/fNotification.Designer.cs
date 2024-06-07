namespace PBL3_QuanLyQuanCafe
{
    partial class fNotification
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
            this.btnPress = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPress
            // 
            this.btnPress.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnPress.Location = new System.Drawing.Point(296, 168);
            this.btnPress.Name = "btnPress";
            this.btnPress.Size = new System.Drawing.Size(172, 119);
            this.btnPress.TabIndex = 0;
            this.btnPress.Text = "PRESS";
            this.btnPress.UseVisualStyleBackColor = false;
            this.btnPress.Click += new System.EventHandler(this.btnPress_Click);
            // 
            // fNotification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPress);
            this.Name = "fNotification";
            this.Text = "fNotification";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPress;
    }
}
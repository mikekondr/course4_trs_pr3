namespace var_8
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblA = new Label();
            lblB = new Label();
            lblSum = new Label();
            lblDiff = new Label();
            lblProd = new Label();
            lblQuot = new Label();
            SuspendLayout();
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Location = new Point(24, 41);
            lblA.Name = "lblA";
            lblA.Size = new Size(78, 32);
            lblA.TabIndex = 0;
            lblA.Text = "label1";
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Location = new Point(24, 95);
            lblB.Name = "lblB";
            lblB.Size = new Size(78, 32);
            lblB.TabIndex = 1;
            lblB.Text = "label2";
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Location = new Point(24, 149);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(78, 32);
            lblSum.TabIndex = 2;
            lblSum.Text = "label3";
            // 
            // lblDiff
            // 
            lblDiff.AutoSize = true;
            lblDiff.Location = new Point(24, 203);
            lblDiff.Name = "lblDiff";
            lblDiff.Size = new Size(78, 32);
            lblDiff.TabIndex = 3;
            lblDiff.Text = "label4";
            // 
            // lblProd
            // 
            lblProd.AutoSize = true;
            lblProd.Location = new Point(24, 257);
            lblProd.Name = "lblProd";
            lblProd.Size = new Size(78, 32);
            lblProd.TabIndex = 4;
            lblProd.Text = "label5";
            // 
            // lblQuot
            // 
            lblQuot.AutoSize = true;
            lblQuot.Location = new Point(24, 311);
            lblQuot.Name = "lblQuot";
            lblQuot.Size = new Size(78, 32);
            lblQuot.TabIndex = 5;
            lblQuot.Text = "label6";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 391);
            Controls.Add(lblQuot);
            Controls.Add(lblProd);
            Controls.Add(lblDiff);
            Controls.Add(lblSum);
            Controls.Add(lblB);
            Controls.Add(lblA);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblA;
        private Label lblB;
        private Label lblSum;
        private Label lblDiff;
        private Label lblProd;
        private Label lblQuot;
    }
}

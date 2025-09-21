namespace WindowsFormsApp1
{
    partial class Form2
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtnewpass = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtcurrent = new System.Windows.Forms.TextBox();
            this.txtrepeat = new System.Windows.Forms.TextBox();
            this.btnok = new System.Windows.Forms.Button();
            this.btnexit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Cyan;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(85, 153);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = " NEW PASS:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtnewpass
            // 
            this.txtnewpass.BackColor = System.Drawing.Color.Gray;
            this.txtnewpass.Location = new System.Drawing.Point(90, 231);
            this.txtnewpass.Name = "txtnewpass";
            this.txtnewpass.Size = new System.Drawing.Size(170, 26);
            this.txtnewpass.TabIndex = 1;
            this.txtnewpass.TextChanged += new System.EventHandler(this.txtnewpass_TextChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Cyan;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(85, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(175, 34);
            this.label2.TabIndex = 2;
            this.label2.Text = "CURRENT PASSWORD";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Cyan;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(85, 290);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(253, 40);
            this.label3.TabIndex = 3;
            this.label3.Text = "REPEAT PASSWORD";
            // 
            // txtcurrent
            // 
            this.txtcurrent.BackColor = System.Drawing.Color.Gray;
            this.txtcurrent.Location = new System.Drawing.Point(90, 92);
            this.txtcurrent.Name = "txtcurrent";
            this.txtcurrent.Size = new System.Drawing.Size(170, 26);
            this.txtcurrent.TabIndex = 4;
            this.txtcurrent.TabStop = false;
            this.txtcurrent.TextChanged += new System.EventHandler(this.txtcurrent_TextChanged);
            // 
            // txtrepeat
            // 
            this.txtrepeat.BackColor = System.Drawing.Color.Gray;
            this.txtrepeat.Location = new System.Drawing.Point(90, 367);
            this.txtrepeat.Name = "txtrepeat";
            this.txtrepeat.Size = new System.Drawing.Size(170, 26);
            this.txtrepeat.TabIndex = 5;
            this.txtrepeat.TextChanged += new System.EventHandler(this.txtrepeat_TextChanged);
            // 
            // btnok
            // 
            this.btnok.BackColor = System.Drawing.Color.Yellow;
            this.btnok.Location = new System.Drawing.Point(43, 444);
            this.btnok.Name = "btnok";
            this.btnok.Size = new System.Drawing.Size(122, 56);
            this.btnok.TabIndex = 6;
            this.btnok.Text = "OK";
            this.btnok.UseVisualStyleBackColor = false;
            // 
            // btnexit
            // 
            this.btnexit.BackColor = System.Drawing.Color.Lime;
            this.btnexit.Location = new System.Drawing.Point(266, 444);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(122, 56);
            this.btnexit.TabIndex = 7;
            this.btnexit.Text = "EXIT";
            this.btnexit.UseVisualStyleBackColor = false;
            this.btnexit.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.download;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(455, 526);
            this.Controls.Add(this.btnexit);
            this.Controls.Add(this.btnok);
            this.Controls.Add(this.txtrepeat);
            this.Controls.Add(this.txtcurrent);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtnewpass);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtnewpass;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtcurrent;
        private System.Windows.Forms.TextBox txtrepeat;
        private System.Windows.Forms.Button btnok;
        private System.Windows.Forms.Button btnexit;
    }
}
namespace calculadora002
{
    partial class calculadora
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
            this.Btnsuma = new System.Windows.Forms.Button();
            this.Btnresta = new System.Windows.Forms.Button();
            this.Btndiv = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.textnum1 = new System.Windows.Forms.TextBox();
            this.textnum2 = new System.Windows.Forms.TextBox();
            this.textnum3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Btnsuma
            // 
            this.Btnsuma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.Btnsuma.Location = new System.Drawing.Point(533, 12);
            this.Btnsuma.Name = "Btnsuma";
            this.Btnsuma.Size = new System.Drawing.Size(75, 23);
            this.Btnsuma.TabIndex = 0;
            this.Btnsuma.Text = "suma";
            this.Btnsuma.UseVisualStyleBackColor = false;
            this.Btnsuma.Click += new System.EventHandler(this.button1_Click);
            // 
            // Btnresta
            // 
            this.Btnresta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Btnresta.Location = new System.Drawing.Point(533, 52);
            this.Btnresta.Name = "Btnresta";
            this.Btnresta.Size = new System.Drawing.Size(75, 23);
            this.Btnresta.TabIndex = 1;
            this.Btnresta.Text = "resta";
            this.Btnresta.UseVisualStyleBackColor = false;
            this.Btnresta.Click += new System.EventHandler(this.button2_Click);
            // 
            // Btndiv
            // 
            this.Btndiv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.Btndiv.Location = new System.Drawing.Point(533, 93);
            this.Btndiv.Name = "Btndiv";
            this.Btndiv.Size = new System.Drawing.Size(75, 23);
            this.Btndiv.TabIndex = 2;
            this.Btndiv.Text = "division";
            this.Btndiv.UseVisualStyleBackColor = false;
            this.Btndiv.Click += new System.EventHandler(this.Btndiv_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Green;
            this.button4.Location = new System.Drawing.Point(533, 137);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 3;
            this.button4.Text = "producto";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // textnum1
            // 
            this.textnum1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.textnum1.Location = new System.Drawing.Point(229, 29);
            this.textnum1.Name = "textnum1";
            this.textnum1.Size = new System.Drawing.Size(100, 20);
            this.textnum1.TabIndex = 4;
            // 
            // textnum2
            // 
            this.textnum2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.textnum2.Location = new System.Drawing.Point(246, 93);
            this.textnum2.Name = "textnum2";
            this.textnum2.Size = new System.Drawing.Size(100, 20);
            this.textnum2.TabIndex = 5;
            // 
            // textnum3
            // 
            this.textnum3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textnum3.Location = new System.Drawing.Point(260, 180);
            this.textnum3.Name = "textnum3";
            this.textnum3.Size = new System.Drawing.Size(100, 20);
            this.textnum3.TabIndex = 6;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textnum3);
            this.Controls.Add(this.textnum2);
            this.Controls.Add(this.textnum1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.Btndiv);
            this.Controls.Add(this.Btnresta);
            this.Controls.Add(this.Btnsuma);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btnsuma;
        private System.Windows.Forms.Button Btnresta;
        private System.Windows.Forms.Button Btndiv;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox textnum1;
        private System.Windows.Forms.TextBox textnum2;
        private System.Windows.Forms.TextBox textnum3;
    }
}
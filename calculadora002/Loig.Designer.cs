namespace calculadora002
{
    partial class Loig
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
            this.textuser = new System.Windows.Forms.TextBox();
            this.textconclave = new System.Windows.Forms.TextBox();
            this.Btningresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textuser
            // 
            this.textuser.Location = new System.Drawing.Point(399, 187);
            this.textuser.Name = "textuser";
            this.textuser.Size = new System.Drawing.Size(100, 20);
            this.textuser.TabIndex = 0;
            // 
            // textconclave
            // 
            this.textconclave.Location = new System.Drawing.Point(289, 246);
            this.textconclave.Name = "textconclave";
            this.textconclave.Size = new System.Drawing.Size(100, 20);
            this.textconclave.TabIndex = 1;
            // 
            // Btningresar
            // 
            this.Btningresar.Location = new System.Drawing.Point(486, 48);
            this.Btningresar.Name = "Btningresar";
            this.Btningresar.Size = new System.Drawing.Size(75, 23);
            this.Btningresar.TabIndex = 2;
            this.Btningresar.Text = "ingresar";
            this.Btningresar.UseVisualStyleBackColor = true;
            this.Btningresar.Click += new System.EventHandler(this.Btningresar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Btningresar);
            this.Controls.Add(this.textconclave);
            this.Controls.Add(this.textuser);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textuser;
        private System.Windows.Forms.TextBox textconclave;
        private System.Windows.Forms.Button Btningresar;
    }
}


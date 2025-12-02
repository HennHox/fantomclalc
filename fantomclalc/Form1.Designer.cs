namespace fantomclalc
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.txtBroj1 = new fantomclalc.ValidatedTextBox();
            this.txtBroj2 = new fantomclalc.ValidatedTextBox();
            this.txtOp = new fantomclalc.ValidatedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(389, 235);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Izrachunaj";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtBroj1
            // 
            this.txtBroj1.IsValid = true;
            this.txtBroj1.Location = new System.Drawing.Point(89, 67);
            this.txtBroj1.Name = "txtBroj1";
            this.txtBroj1.Size = new System.Drawing.Size(100, 22);
            this.txtBroj1.TabIndex = 3;
            // 
            // txtBroj2
            // 
            this.txtBroj2.IsValid = true;
            this.txtBroj2.Location = new System.Drawing.Point(89, 215);
            this.txtBroj2.Name = "txtBroj2";
            this.txtBroj2.Size = new System.Drawing.Size(100, 22);
            this.txtBroj2.TabIndex = 4;
            // 
            // txtOp
            // 
            this.txtOp.IsValid = true;
            this.txtOp.Location = new System.Drawing.Point(228, 144);
            this.txtOp.Name = "txtOp";
            this.txtOp.Size = new System.Drawing.Size(33, 22);
            this.txtOp.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(86, 302);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Rezultat:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtOp);
            this.Controls.Add(this.txtBroj2);
            this.Controls.Add(this.txtBroj1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private ValidatedTextBox txtBroj1;
        private ValidatedTextBox txtBroj2;
        private ValidatedTextBox txtOp;
        private System.Windows.Forms.Label label1;
    }
}


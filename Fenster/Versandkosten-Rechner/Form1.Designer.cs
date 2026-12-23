
namespace VersandkostenRechner
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.Eingabe = new System.Windows.Forms.TextBox();
            this.Kaufen = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Reset = new System.Windows.Forms.Button();
            this.Ausgabe = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Eingabe
            // 
            this.Eingabe.Location = new System.Drawing.Point(4, 38);
            this.Eingabe.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Eingabe.Name = "Eingabe";
            this.Eingabe.Size = new System.Drawing.Size(186, 20);
            this.Eingabe.TabIndex = 0;
            this.Eingabe.TextChanged += new System.EventHandler(this.Eingabe_TextChanged);
            // 
            // Kaufen
            // 
            this.Kaufen.BackColor = System.Drawing.Color.White;
            this.Kaufen.ForeColor = System.Drawing.Color.Black;
            this.Kaufen.Location = new System.Drawing.Point(4, 61);
            this.Kaufen.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Kaufen.Name = "Kaufen";
            this.Kaufen.Size = new System.Drawing.Size(80, 19);
            this.Kaufen.TabIndex = 1;
            this.Kaufen.Text = "Kaufen";
            this.Kaufen.UseVisualStyleBackColor = false;
            this.Kaufen.Click += new System.EventHandler(this.Kaufen_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Reset);
            this.groupBox1.Controls.Add(this.Ausgabe);
            this.groupBox1.Controls.Add(this.Kaufen);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.Eingabe);
            this.groupBox1.Location = new System.Drawing.Point(17, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(240, 176);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Formular";
            // 
            // Reset
            // 
            this.Reset.Location = new System.Drawing.Point(92, 61);
            this.Reset.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Reset.Name = "Reset";
            this.Reset.Size = new System.Drawing.Size(98, 19);
            this.Reset.TabIndex = 4;
            this.Reset.Text = "Reset";
            this.Reset.UseVisualStyleBackColor = true;
            this.Reset.Click += new System.EventHandler(this.Reset_Click);
            // 
            // Ausgabe
            // 
            this.Ausgabe.AutoSize = true;
            this.Ausgabe.BackColor = System.Drawing.Color.Transparent;
            this.Ausgabe.Location = new System.Drawing.Point(2, 93);
            this.Ausgabe.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Ausgabe.Name = "Ausgabe";
            this.Ausgabe.Size = new System.Drawing.Size(0, 13);
            this.Ausgabe.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(4, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Bitte geben Sie Ihren Auftragswert ein!";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(275, 200);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Versandkosten-Rechner";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox Eingabe;
        private System.Windows.Forms.Button Kaufen;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Ausgabe;
        private System.Windows.Forms.Button Reset;
    }
}

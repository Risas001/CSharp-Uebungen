
namespace Getraenkeautomat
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
            this.plus_wasser = new System.Windows.Forms.Button();
            this.Wasser = new System.Windows.Forms.Label();
            this.minus_wasser = new System.Windows.Forms.Button();
            this.Auswahl_der_getränke = new System.Windows.Forms.GroupBox();
            this.reset = new System.Windows.Forms.Button();
            this.Text_wasser = new System.Windows.Forms.TextBox();
            this.Text_Bier = new System.Windows.Forms.TextBox();
            this.Text_Limonade = new System.Windows.Forms.TextBox();
            this.minus_Bier = new System.Windows.Forms.Button();
            this.plus_Bier = new System.Windows.Forms.Button();
            this.Bier = new System.Windows.Forms.Label();
            this.minus_limonade = new System.Windows.Forms.Button();
            this.plus_limonade = new System.Windows.Forms.Button();
            this.Limonade = new System.Windows.Forms.Label();
            this.Auswertung = new System.Windows.Forms.GroupBox();
            this.betrag = new System.Windows.Forms.Label();
            this.kaufen = new System.Windows.Forms.Button();
            this.Auswahl_der_getränke.SuspendLayout();
            this.Auswertung.SuspendLayout();
            this.SuspendLayout();
            // 
            // plus_wasser
            // 
            this.plus_wasser.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.plus_wasser.AutoSize = true;
            this.plus_wasser.Location = new System.Drawing.Point(143, 23);
            this.plus_wasser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.plus_wasser.Name = "plus_wasser";
            this.plus_wasser.Size = new System.Drawing.Size(36, 42);
            this.plus_wasser.TabIndex = 0;
            this.plus_wasser.Text = "+";
            this.plus_wasser.UseVisualStyleBackColor = true;
            this.plus_wasser.Click += new System.EventHandler(this.plus_Click);
            // 
            // Wasser
            // 
            this.Wasser.AutoSize = true;
            this.Wasser.Location = new System.Drawing.Point(9, 32);
            this.Wasser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Wasser.Name = "Wasser";
            this.Wasser.Size = new System.Drawing.Size(113, 25);
            this.Wasser.TabIndex = 2;
            this.Wasser.Text = "Wasser (50¢)";
            // 
            // minus_wasser
            // 
            this.minus_wasser.Location = new System.Drawing.Point(187, 23);
            this.minus_wasser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.minus_wasser.Name = "minus_wasser";
            this.minus_wasser.Size = new System.Drawing.Size(36, 42);
            this.minus_wasser.TabIndex = 3;
            this.minus_wasser.Text = "-";
            this.minus_wasser.UseVisualStyleBackColor = true;
            this.minus_wasser.Click += new System.EventHandler(this.minus_Click);
            // 
            // Auswahl_der_getränke
            // 
            this.Auswahl_der_getränke.Controls.Add(this.reset);
            this.Auswahl_der_getränke.Controls.Add(this.Text_wasser);
            this.Auswahl_der_getränke.Controls.Add(this.Text_Bier);
            this.Auswahl_der_getränke.Controls.Add(this.Text_Limonade);
            this.Auswahl_der_getränke.Controls.Add(this.minus_Bier);
            this.Auswahl_der_getränke.Controls.Add(this.plus_Bier);
            this.Auswahl_der_getränke.Controls.Add(this.Bier);
            this.Auswahl_der_getränke.Controls.Add(this.minus_limonade);
            this.Auswahl_der_getränke.Controls.Add(this.plus_limonade);
            this.Auswahl_der_getränke.Controls.Add(this.Limonade);
            this.Auswahl_der_getränke.Controls.Add(this.Wasser);
            this.Auswahl_der_getränke.Controls.Add(this.minus_wasser);
            this.Auswahl_der_getränke.Controls.Add(this.plus_wasser);
            this.Auswahl_der_getränke.Location = new System.Drawing.Point(3, 2);
            this.Auswahl_der_getränke.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Auswahl_der_getränke.Name = "Auswahl_der_getränke";
            this.Auswahl_der_getränke.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Auswahl_der_getränke.Size = new System.Drawing.Size(337, 320);
            this.Auswahl_der_getränke.TabIndex = 4;
            this.Auswahl_der_getränke.TabStop = false;
            this.Auswahl_der_getränke.Text = "Auswahl der Getränke";
            // 
            // reset
            // 
            this.reset.Location = new System.Drawing.Point(9, 198);
            this.reset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(321, 38);
            this.reset.TabIndex = 11;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // Text_wasser
            // 
            this.Text_wasser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Text_wasser.Location = new System.Drawing.Point(231, 32);
            this.Text_wasser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Text_wasser.Name = "Text_wasser";
            this.Text_wasser.ReadOnly = true;
            this.Text_wasser.Size = new System.Drawing.Size(99, 24);
            this.Text_wasser.TabIndex = 6;
            this.Text_wasser.Text = "0";
            this.Text_wasser.TextChanged += new System.EventHandler(this.Text_wasser_TextChanged);
            // 
            // Text_Bier
            // 
            this.Text_Bier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Text_Bier.Location = new System.Drawing.Point(231, 133);
            this.Text_Bier.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Text_Bier.Name = "Text_Bier";
            this.Text_Bier.ReadOnly = true;
            this.Text_Bier.Size = new System.Drawing.Size(99, 24);
            this.Text_Bier.TabIndex = 10;
            this.Text_Bier.Text = "0";
            // 
            // Text_Limonade
            // 
            this.Text_Limonade.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Text_Limonade.Location = new System.Drawing.Point(231, 83);
            this.Text_Limonade.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Text_Limonade.Name = "Text_Limonade";
            this.Text_Limonade.ReadOnly = true;
            this.Text_Limonade.Size = new System.Drawing.Size(99, 24);
            this.Text_Limonade.TabIndex = 7;
            this.Text_Limonade.Text = "0";
            // 
            // minus_Bier
            // 
            this.minus_Bier.Location = new System.Drawing.Point(187, 127);
            this.minus_Bier.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.minus_Bier.Name = "minus_Bier";
            this.minus_Bier.Size = new System.Drawing.Size(36, 42);
            this.minus_Bier.TabIndex = 9;
            this.minus_Bier.Text = "-";
            this.minus_Bier.UseVisualStyleBackColor = true;
            this.minus_Bier.Click += new System.EventHandler(this.minus_Bier_Click);
            // 
            // plus_Bier
            // 
            this.plus_Bier.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.plus_Bier.AutoSize = true;
            this.plus_Bier.Location = new System.Drawing.Point(143, 127);
            this.plus_Bier.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.plus_Bier.Name = "plus_Bier";
            this.plus_Bier.Size = new System.Drawing.Size(36, 42);
            this.plus_Bier.TabIndex = 8;
            this.plus_Bier.Text = "+";
            this.plus_Bier.UseVisualStyleBackColor = true;
            this.plus_Bier.Click += new System.EventHandler(this.plus_Bier_Click);
            // 
            // Bier
            // 
            this.Bier.AutoSize = true;
            this.Bier.Location = new System.Drawing.Point(9, 133);
            this.Bier.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Bier.Name = "Bier";
            this.Bier.Size = new System.Drawing.Size(76, 25);
            this.Bier.TabIndex = 7;
            this.Bier.Text = "Bier (2€)";
            // 
            // minus_limonade
            // 
            this.minus_limonade.Location = new System.Drawing.Point(187, 75);
            this.minus_limonade.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.minus_limonade.Name = "minus_limonade";
            this.minus_limonade.Size = new System.Drawing.Size(36, 42);
            this.minus_limonade.TabIndex = 6;
            this.minus_limonade.Text = "-";
            this.minus_limonade.UseVisualStyleBackColor = true;
            this.minus_limonade.Click += new System.EventHandler(this.minus_limonade_Click);
            // 
            // plus_limonade
            // 
            this.plus_limonade.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.plus_limonade.AutoSize = true;
            this.plus_limonade.Location = new System.Drawing.Point(143, 75);
            this.plus_limonade.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.plus_limonade.Name = "plus_limonade";
            this.plus_limonade.Size = new System.Drawing.Size(36, 42);
            this.plus_limonade.TabIndex = 5;
            this.plus_limonade.Text = "+";
            this.plus_limonade.UseVisualStyleBackColor = true;
            this.plus_limonade.Click += new System.EventHandler(this.plus_limonade_Click);
            // 
            // Limonade
            // 
            this.Limonade.AutoSize = true;
            this.Limonade.Location = new System.Drawing.Point(9, 83);
            this.Limonade.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Limonade.Name = "Limonade";
            this.Limonade.Size = new System.Drawing.Size(130, 25);
            this.Limonade.TabIndex = 4;
            this.Limonade.Text = "Limonade (1€)";
            // 
            // Auswertung
            // 
            this.Auswertung.Controls.Add(this.betrag);
            this.Auswertung.Controls.Add(this.kaufen);
            this.Auswertung.Location = new System.Drawing.Point(1, 320);
            this.Auswertung.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Auswertung.Name = "Auswertung";
            this.Auswertung.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Auswertung.Size = new System.Drawing.Size(339, 240);
            this.Auswertung.TabIndex = 5;
            this.Auswertung.TabStop = false;
            this.Auswertung.Text = "Auswertung";
            this.Auswertung.Enter += new System.EventHandler(this.Auswertung_Enter);
            // 
            // betrag
            // 
            this.betrag.AutoSize = true;
            this.betrag.Location = new System.Drawing.Point(9, 73);
            this.betrag.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.betrag.Name = "betrag";
            this.betrag.Size = new System.Drawing.Size(0, 25);
            this.betrag.TabIndex = 7;
            // 
            // kaufen
            // 
            this.kaufen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.kaufen.AutoSize = true;
            this.kaufen.Location = new System.Drawing.Point(9, 27);
            this.kaufen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.kaufen.Name = "kaufen";
            this.kaufen.Size = new System.Drawing.Size(104, 41);
            this.kaufen.TabIndex = 6;
            this.kaufen.Text = "Kaufen";
            this.kaufen.UseVisualStyleBackColor = true;
            this.kaufen.Click += new System.EventHandler(this.kaufen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(346, 457);
            this.Controls.Add(this.Auswertung);
            this.Controls.Add(this.Auswahl_der_getränke);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Getränkeautomat";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Auswahl_der_getränke.ResumeLayout(false);
            this.Auswahl_der_getränke.PerformLayout();
            this.Auswertung.ResumeLayout(false);
            this.Auswertung.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button plus_wasser;
        private System.Windows.Forms.Label Wasser;
        private System.Windows.Forms.Button minus_wasser;
        private System.Windows.Forms.GroupBox Auswahl_der_getränke;
        private System.Windows.Forms.GroupBox Auswertung;
        private System.Windows.Forms.Button kaufen;
        private System.Windows.Forms.Button minus_limonade;
        private System.Windows.Forms.Button plus_limonade;
        private System.Windows.Forms.Label Limonade;
        private System.Windows.Forms.Button minus_Bier;
        private System.Windows.Forms.Button plus_Bier;
        private System.Windows.Forms.Label Bier;
        private System.Windows.Forms.TextBox Text_wasser;
        private System.Windows.Forms.TextBox Text_Limonade;
        private System.Windows.Forms.TextBox Text_Bier;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Label betrag;
    }
}

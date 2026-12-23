
namespace Zinsrechner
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Eingabe_prozentsatz = new System.Windows.Forms.TextBox();
            this.Ok_knopf = new System.Windows.Forms.Button();
            this.Eingabe_Jahre = new System.Windows.Forms.TextBox();
            this.Jahre = new System.Windows.Forms.Label();
            this.Kapital = new System.Windows.Forms.Label();
            this.Eingabe_Kapital = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.reset = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.Eingabe_prozentsatz);
            this.groupBox1.Controls.Add(this.Ok_knopf);
            this.groupBox1.Controls.Add(this.Eingabe_Jahre);
            this.groupBox1.Controls.Add(this.Jahre);
            this.groupBox1.Controls.Add(this.Kapital);
            this.groupBox1.Controls.Add(this.Eingabe_Kapital);
            this.groupBox1.Location = new System.Drawing.Point(18, 9);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(275, 318);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Eingabe";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "Geben Sie den Zinssatz in % ein.";
            // 
            // Eingabe_prozentsatz
            // 
            this.Eingabe_prozentsatz.Location = new System.Drawing.Point(6, 137);
            this.Eingabe_prozentsatz.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Eingabe_prozentsatz.Name = "Eingabe_prozentsatz";
            this.Eingabe_prozentsatz.Size = new System.Drawing.Size(162, 23);
            this.Eingabe_prozentsatz.TabIndex = 5;
            // 
            // Ok_knopf
            // 
            this.Ok_knopf.Location = new System.Drawing.Point(6, 272);
            this.Ok_knopf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Ok_knopf.Name = "Ok_knopf";
            this.Ok_knopf.Size = new System.Drawing.Size(96, 22);
            this.Ok_knopf.TabIndex = 4;
            this.Ok_knopf.Text = "Bestätigen";
            this.Ok_knopf.UseVisualStyleBackColor = true;
            this.Ok_knopf.Click += new System.EventHandler(this.Ok_knopf_Click);
            // 
            // Eingabe_Jahre
            // 
            this.Eingabe_Jahre.Location = new System.Drawing.Point(6, 86);
            this.Eingabe_Jahre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Eingabe_Jahre.Name = "Eingabe_Jahre";
            this.Eingabe_Jahre.Size = new System.Drawing.Size(162, 23);
            this.Eingabe_Jahre.TabIndex = 3;
            // 
            // Jahre
            // 
            this.Jahre.AutoSize = true;
            this.Jahre.Location = new System.Drawing.Point(6, 69);
            this.Jahre.Name = "Jahre";
            this.Jahre.Size = new System.Drawing.Size(238, 15);
            this.Jahre.TabIndex = 2;
            this.Jahre.Text = "Wie viele Jahre wollen Sie sparen?";
            // 
            // Kapital
            // 
            this.Kapital.AutoSize = true;
            this.Kapital.Location = new System.Drawing.Point(6, 17);
            this.Kapital.Name = "Kapital";
            this.Kapital.Size = new System.Drawing.Size(146, 15);
            this.Kapital.TabIndex = 1;
            this.Kapital.Text = "Geben Sie Ihr Kapital ein.";
            // 
            // Eingabe_Kapital
            // 
            this.Eingabe_Kapital.Location = new System.Drawing.Point(6, 33);
            this.Eingabe_Kapital.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Eingabe_Kapital.Name = "Eingabe_Kapital";
            this.Eingabe_Kapital.Size = new System.Drawing.Size(162, 23);
            this.Eingabe_Kapital.TabIndex = 0;
            this.Eingabe_Kapital.TextChanged += new System.EventHandler(this.Eingabe_Kapital_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(296, 9);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(404, 318);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Ausgabe der Jahre mit Kapital";
            // 
            // reset
            // 
            this.reset.Location = new System.Drawing.Point(173, 272);
            this.reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(96, 22);
            this.reset.TabIndex = 7;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 338);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Zinsrechner";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button Ok_knopf;
        private System.Windows.Forms.TextBox Eingabe_Jahre;
        private System.Windows.Forms.Label Jahre;
        private System.Windows.Forms.Label Kapital;
        private System.Windows.Forms.TextBox Eingabe_Kapital;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox Eingabe_prozentsatz;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button reset;
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zinsrechner
{
    public partial class Form1 : Form
    {
 
        public Form1()
        {
            InitializeComponent();
        }
        private void Eingabe_Kapital_TextChanged(object sender, EventArgs e)
        {

        }

        private void rechneJahreAus()
        {

        }

        private void Ok_knopf_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Eingabe_Jahre.Text, out int Jahre) ||
                !double.TryParse(Eingabe_prozentsatz.Text, out double zinssatz) ||
                !double.TryParse(Eingabe_Kapital.Text, out double kapital))
            {
                MessageBox.Show("Bitte nur Zahlen eingeben.");
                return;
            }

            // Alte Ergebnisse entfernen, sonst liegen sie übereinander
            groupBox2.Controls.Clear();
            int X = 5;
            int Y = 20;

            for (int i = 1; i <= Jahre; i++)
            {

                double zinsen = (1 + (zinssatz / 100));
                double Zinsen_mit_jahre = Math.Pow(zinsen, i);
                double Endkapital = kapital * Zinsen_mit_jahre;
                Endkapital = Math.Round(Endkapital, 2);

                Label Ausgabe = new Label();
                Ausgabe.AutoSize = true;
                Ausgabe.Location = new Point(X, Y);
                Ausgabe.Text =i + ". Jahr: " + Endkapital.ToString("0.00");
                groupBox2.Controls.Add(Ausgabe);
                Y = Y + 20;

                if(i == 15 || i == 30 || i == 45 || i == 60)
                {
                    X = X + 130;
                    Y = 20;        
                }
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            Application.Restart();
            Environment.Exit(0);
        }
    }
}

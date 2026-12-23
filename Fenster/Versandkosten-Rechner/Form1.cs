using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VersandkostenRechner
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Kaufen_Click(object sender, EventArgs e)
        {
            {
                try
                {

                    if (Convert.ToDouble(Eingabe.Text) <= 0)
                    {
                        Ausgabe.Text = "Bitte geben Sie nur gültige Zahlen ein!";
                    }
                    else if (Convert.ToDouble(Eingabe.Text) < 100)
                    {
                        Ausgabe.Text = "Danke für Ihren Kauf \nDas macht dann " + Versandpauschale(Eingabe).ToString("0.00") + " Euro";
                    }
                    else if (Convert.ToDouble(Eingabe.Text) >= 200)
                    {
                        Ausgabe.Text = "Danke für Ihren Kauf \nDas macht dann " + Rabatt(Eingabe).ToString("0.00") + " Euro";
                    }
                    else
                    {
                        Ausgabe.Text = "Danke für Ihren Kauf \nDas macht dann " + Convert.ToDouble(Eingabe.Text).ToString("0.00") + " Euro";
                    }

                }
                catch 
                {

                    Ausgabe.Text = "Es ist ein Fehler passiert,\nbitte versuchen Sie es erneut.";
                }
            }

        }

        static double Versandpauschale(TextBox Eingabe)
        {
            return Convert.ToDouble(Eingabe.Text) + 3.5;

        }

        static double Rabatt(TextBox Eingabe)
        {
            return Convert.ToDouble(Eingabe.Text) * 0.98;

        }

        private void Reset_Click(object sender, EventArgs e)
        {
            Ausgabe.Text = " ";
            Eingabe.Text = " ";
        }

        private void Eingabe_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

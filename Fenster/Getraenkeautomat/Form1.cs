using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Getraenkeautomat
{
    public partial class Form1 : Form
    {
        public static class Global

        {
            public static decimal wasser_Anzahl = 0;
            public static decimal Limonade_Anzahl = 0;
            public static decimal Bier_Anzahl = 0;
            public static decimal Wasser = 0.50m;
            public static decimal Limonade = 1.00m;
            public static decimal Bier = 2.00m;
            public static decimal EndWasser;
            public static decimal EndLimonade;
            public static decimal EndBier;
            public static decimal EndBetrag;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void plus_Click(object sender, EventArgs e)
        {
            Global.wasser_Anzahl = Global.wasser_Anzahl + 1;
            Text_wasser.Text = Convert.ToString(Global.wasser_Anzahl);
        }

        private void minus_Click(object sender, EventArgs e)
        {
            if (Global.wasser_Anzahl > 0)
            {
                Global.wasser_Anzahl = Global.wasser_Anzahl - 1;
                Text_wasser.Text = Convert.ToString(Global.wasser_Anzahl);
            }

            else if (Global.wasser_Anzahl < 0)
            {
                Global.wasser_Anzahl = 0;
                Text_wasser.Text = Convert.ToString(Global.wasser_Anzahl);
            }
        }

        private void kaufen_Click(object sender, EventArgs e)
        {
            Global.EndWasser = Global.Wasser * Global.wasser_Anzahl;
            Global.EndLimonade = Global.Limonade * Global.Limonade_Anzahl;
            Global.EndBier = Global.Bier * Global.Bier_Anzahl;
            Global.EndBetrag = Global.EndWasser + Global.EndLimonade + Global.EndBier;
            if(Global.EndBetrag == 0)
            {
                betrag.Text = "Bitte geben Sie erst Ihre Menge ein";
            }
            else if (Global.EndBetrag < 1)
            {
                betrag.Text = "Das kostet 50 ¢" + "\nVielen Dank für Ihren Einkauf";
            }

            else
            {
                betrag.Text = "Das kostet " + Global.EndBetrag.ToString("0.00") + " €" + "\nVielen Dank für Ihren Einkauf";
            }
        }

        private void plus_limonade_Click(object sender, EventArgs e)
        {
            Global.Limonade_Anzahl = Global.Limonade_Anzahl + 1;
            Text_Limonade.Text = Convert.ToString(Global.Limonade_Anzahl);
        }

        private void minus_limonade_Click(object sender, EventArgs e)
        {
            if (Global.Limonade_Anzahl > 0)
            {
                Global.Limonade_Anzahl = Global.Limonade_Anzahl - 1;
                Text_Limonade.Text = Convert.ToString(Global.Limonade_Anzahl);
            }

            else if (Global.Limonade_Anzahl < 0)
            {
                Global.Limonade_Anzahl = 0;
                Text_Limonade.Text = Convert.ToString(Global.Limonade_Anzahl);
            }
        }

        private void plus_Bier_Click(object sender, EventArgs e)
        {
            Global.Bier_Anzahl = Global.Bier_Anzahl + 1;
            Text_Bier.Text = Convert.ToString(Global.Bier_Anzahl);
        }

        private void minus_Bier_Click(object sender, EventArgs e)
        {
            if (Global.Bier_Anzahl > 0)
            {
                Global.Bier_Anzahl = Global.Bier_Anzahl - 1;
                Text_Bier.Text = Convert.ToString(Global.Bier_Anzahl);
            }

            else if (Global.Limonade_Anzahl < 0)
            {
                Global.Bier_Anzahl = 0;
                Text_Bier.Text = Convert.ToString(Global.Bier_Anzahl);
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            Global.wasser_Anzahl = 0;
            Text_wasser.Text = Convert.ToString(Global.wasser_Anzahl);
            Global.Limonade_Anzahl = 0;
            Text_Limonade.Text = Convert.ToString(Global.Limonade_Anzahl);
            Global.Bier_Anzahl = 0;
            Text_Bier.Text = Convert.ToString(Global.Bier_Anzahl);
            Global.EndBetrag = 0;
            betrag.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void Auswertung_Enter(object sender, EventArgs e)
        {

        }
        private void Betrag_Click(object sender, EventArgs e)
        {

        }
        private void Text_wasser_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

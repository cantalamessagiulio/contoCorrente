using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace contoCorrente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] nome = new string[] { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
        string[] numero = new string[] { "11264", "99780", "00322", "03419", "34562", "09887", "02341" };
        int[] saldo = new int[] { 11534, -2345, 3451, 127, 45673, -13, 3452 };
        bool trovato = false;
        private void btn_1_Click(object sender, EventArgs e)
        {
            
            if (String.IsNullOrEmpty(txt_1.Text))
            {
                lbl_3.Text = "Non trovato";
                lbl_4.Text = "Non trovato";
            }
            else
            {
                string s = Convert.ToString(txt_1.Text);

                for (int i = 0; i < 7; i++)
                {
                    if (s == numero[i])
                    {
                        lbl_3.Text = nome[i];
                        lbl_4.Text = Convert.ToString(saldo[i]);
                        trovato = true;
                    }
                    if (trovato == false)
                    {
                        lbl_3.Text = "Non trovato";
                        lbl_4.Text = "Non trovato";
                    }
                }
            }
        }

        private void btn_2_Click(object sender, EventArgs e)
        {

            string n = Convert.ToString(txt_2.Text);
            for (int i = 0; i < 7; i++)
            {
                if (n == nome[i])
                {
                    lbl_6.Text = Convert.ToString(numero[i]);
                    lbl_5.Text = Convert.ToString(saldo[i]);
                    trovato = true;
                }
                if (trovato == false)
                {
                    lbl_6.Text = "Non trovato";
                    lbl_5.Text = "Non trovato";
                }
            }
        }

        private void btn_3_Click(object sender, EventArgs e)
        {

            for(int i=0; i < 7; i++)
            {
                if (0 > saldo[i] )
                {
                    lbl_7.Text = lbl_7.Text + ", " + nome[i];
                }
            }
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            int sMax = 0;
            string nMax = "";
            for(int i=0 ; i < 7 ; i++)
            {
                if( i == 0 )
                {
                    sMax = saldo[i];
                    nMax = nome[i];
                }
                else if(sMax < saldo[i])
                {
                    sMax = saldo[i];
                    nMax = nome[i];
                }
            }
            lbl_8.Text = nMax;
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            int saldoTot = 0;
            float media = 0;
            for (int i = 0; i < 7; i++)
            {
                saldoTot = saldo[i] + saldoTot;
            }
            media = saldoTot / 7;
            lbl_10.Text = Convert.ToString(media);
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            lst_nome.Items.Clear();
            lst_numero.Items.Clear();
            lst_saldo.Items.Clear();
            for (int i = 0; i < 7; i++)
            {
                lst_nome.Items.Add(nome[i]);
                lst_numero.Items.Add(numero[i]);
                lst_saldo.Items.Add(saldo[i]);
            }
        }

        private void btn_cambia2_Click(object sender, EventArgs e)
        {
            if(String.IsNullOrEmpty(txt_posizione2.Text) || String.IsNullOrEmpty(txt_numero.Text))
            {
            MessageBox.Show("Inserire entrambi i valori");
            }
            else
            {
                int i = Convert.ToInt32(txt_posizione2.Text);
                string numeroNew = txt_numero.Text;
                numero[i] = numeroNew;
            }
               
        }

        private void btn_cambia3_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txt_posizione3.Text) || String.IsNullOrEmpty(txt_saldo.Text))
            {
                MessageBox.Show("Inserire entrambi i valori");
            }
            else
            {
                int i = Convert.ToInt32(txt_posizione3.Text);
                int saldoNew = Convert.ToInt32(txt_saldo.Text);
                saldo[i] = saldoNew;
            }
                
        }

        private void btn_cambia1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txt_posizione1.Text) || String.IsNullOrEmpty(txt_nome.Text))
            {
                MessageBox.Show("Inserire entrambi i valori");
            }
            else
            {
                int i = Convert.ToInt32(txt_posizione1.Text);
                string nomeNew = txt_nome.Text;
                nome[i] = nomeNew;
            }

        }

        private void btn_crescente_Click(object sender, EventArgs e)
        {

        }
    }
}

   
        
   

   
        
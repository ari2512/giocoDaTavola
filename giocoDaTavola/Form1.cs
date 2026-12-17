using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace giocoDaTavola
{
    public partial class Form1 : Form
    {
        int casellaG1 = 0;
        int casellaG2 = 0;
        int turno = 1;

        int startX = 41;
        int startY = 87;
        int offsetG2 = 30;

        int larghezzaCasella = 80;
        int altezzaCasella = 76;
        int viteG1 = 3;
        int viteG2 = 3;
        bool fermoG1 = false; 
        bool fermoG2 = false;
        public Form1()
        {
            InitializeComponent();
            btnLanciaDado.Visible = false;
            pictureBox2.Visible = false;
            comboBox1.Visible = false;
            pictureBox3.Visible = false;
            Random rng = new Random();
            pictureBox4.Visible = false;
            comboBox2.Visible = false;
            label1.Visible = false; 


        }




        private void btn_gioca_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources._0;
            btn_gioca.Visible = false;
            btnLanciaDado.Visible = true;
            pictureBox2.Visible = true;
            comboBox2.Visible = false;
            comboBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            label1 .Visible = true;

        }
     
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null) return;

            string scelta = comboBox2.SelectedItem.ToString().ToLower();

            switch (scelta)
            {


                case "esploratore":
                    pictureBox3.Image = Properties.Resources.pedina_esploratore__1_;
                    break;
                case "ranger":
                    pictureBox3.Image = Properties.Resources.pedina_ranger;
                    break;
                case "pilota":
                    pictureBox3.Image = Properties.Resources.pedina_pilota;
                    break;
                case "archeologa":
                    pictureBox3.Image = Properties.Resources.pedina_archeologa;
                    break;

            }
            comboBox1.Visible = true;
            comboBox2.Visible = false;



        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            string scelta = comboBox1.SelectedItem.ToString().ToLower();

            switch (scelta)
            {
                case "esploratore":
                    pictureBox2.Image = Properties.Resources.pedina_esploratore__1_;
                    break;
                case "ranger":
                    pictureBox2.Image = Properties.Resources.pedina_ranger;
                    break;
                case "pilota":
                    pictureBox2.Image = Properties.Resources.pedina_pilota;
                    break;
                case "archeologa":
                    pictureBox2.Image = Properties.Resources.pedina_archeologa;
                    break;
            }

            comboBox1.Visible = false;
            comboBox2.Visible = true;
            turno = 1;
            label1.Text = "Turno: Giocatore 1";
            label1.Visible = true;
            btnLanciaDado.Enabled = true;
        }

        private void btnLanciaDado_Click(object sender, EventArgs e)
        {

            Random rng = new Random();
            int n = rng.Next(1, 7);

            switch (n)
            {
                case 1: pictureBox4.Image = Properties.Resources.dice1; break;
                case 2: pictureBox4.Image = Properties.Resources.dice2; break;
                case 3: pictureBox4.Image = Properties.Resources.dice3; break;
                case 4: pictureBox4.Image = Properties.Resources.dice4; break;
                case 5: pictureBox4.Image = Properties.Resources.dice5; break;
                case 6: pictureBox4.Image = Properties.Resources.dice6; break;
            }
            comboBox1 .Visible = false; 
            comboBox2.Visible = false;  
            if (turno == 1)
            {
                casellaG1 += n;
                if (casellaG1 >= 30) casellaG1 = 30;

                int riga = casellaG1 / 8;
                int colonna = casellaG1 % 8;
                if (riga % 2 == 1) colonna = 7 - colonna;

                pictureBox2.Location = new Point(
                    startX + (colonna * larghezzaCasella),
                    startY + (riga * altezzaCasella)
                );

                // Controllo vittoria Giocatore 1
                if (casellaG1 == 30)
                {
                    MessageBox.Show("CONGRATULAZIONI PLAYER1 SEI IL VINCITORE!!!");
                    btnLanciaDado.Enabled = false;
                    label1.Text = ("WINNER:PLAYER1");
                    return;
                }

                // Passa al turno successivo
                turno = 2;
                label1.Text = "Turno: Giocatore 2";
            }
            else
            {
                casellaG2 += n;
                if (casellaG2 >= 30) casellaG2 = 30;

                int riga = casellaG2 / 8;
                int colonna = casellaG2 % 8;
                if (riga % 2 == 1) colonna = 7 - colonna;

                pictureBox3.Location = new Point(
                    startX + offsetG2 + (colonna * larghezzaCasella),
                    startY + (riga * altezzaCasella)
                );

                // Controllo vittoria Giocatore 2
                if (casellaG2 == 30)
                {
                    MessageBox.Show("CONGRATULAZIONI PLAYER2 SEI IL VINCITORE!!!");
                    btnLanciaDado.Enabled = false;
                    label1.Text = ("WINNER:PLAYER2");
                    return;
                }

                // Torna al turno del Giocatore 1
                turno = 1;
                label1.Text = "Turno: Giocatore 1";
            }
        }
    }
    
}




    

            

        
            
        
    
    



          
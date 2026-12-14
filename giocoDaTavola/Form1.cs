using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace giocoDaTavola
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnLanciaDado.Visible = false;
            pictureBox2.Visible = false;
            comboBox1.Visible = false;
            pictureBox3.Visible=false;
             Random rng = new Random();
            pictureBox4.Visible = false;    

        }




        private void btn_gioca_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources._0;
            btn_gioca.Visible = false;
            btnLanciaDado.Visible = true;
            pictureBox2.Visible = true;
            comboBox1.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible=true;   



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
            pictureBox2.Left += n * 80;
        }
    }
    
}
            

        
            
        
    
    



          
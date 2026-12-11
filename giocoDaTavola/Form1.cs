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
        }
             
        

        private void btn_gioca_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources._0;
            btn_gioca.Visible = false;
            btnLanciaDado.Visible = true;
            pictureBox2.Visible = true;


        }
    }
}
            

        
            
        
    
    



          
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace yılbasiodev
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buton_Click(object sender, EventArgs e)
        {
            string[] ileti = { "şans", "mutluluk", "sevgi", "barış", "başarı" };
            Random rnd = new Random();
            int i = rnd.Next(0, 5);

            Form2 dilekForm = new Form2("Yeni yıl size " + ileti[i] + " getirsin.");
            dilekForm.Show();
        }

        private void agacresmi_Click(object sender, EventArgs e)
        {
            
        }
    }
}

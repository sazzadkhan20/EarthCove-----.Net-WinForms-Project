using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EarthCove.Classes;

namespace EarthCove.ManagementGUI
{
    public partial class AddServiceProviders : Form
    {
        Management management;
        public AddServiceProviders(Management management)
        {
            InitializeComponent();
            this.management = management;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form8_Load(object sender, EventArgs e)
        {

        }

        private void AddServiceProviders_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(management);
            this.Hide();
        }
    }
}

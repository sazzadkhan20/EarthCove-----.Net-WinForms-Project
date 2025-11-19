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
using System.Text.RegularExpressions;

namespace EarthCove.UserGUI
{
    public partial class SignUp : Form
    {
        SignIn signIn;
        PersonInfoDetails personInfo;
        public SignUp(SignIn signIn)
        {
            InitializeComponent();
            this.signIn = signIn;
            personInfo = new PersonInfoDetails();
             
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void SignUp_Load(object sender, EventArgs e)
        {
            label_Hide();
        }

        private void SignUp_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label_Hide()
        {
            label22.Hide();
            label23.Hide();
            label24.Hide();
        }
        private void button15_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string mobilePattern = @"^\d{11}$";
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";
            string passwordPattern = @"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";

            if (!Regex.IsMatch(textBox1.Text, mobilePattern))
            {
                label_Hide();
                label22.Show();
                return;
            }

            if (!Regex.IsMatch(textBox2.Text, emailPattern))
            {
                label_Hide();
                label23.Show();
                return;
            }

            if (!Regex.IsMatch(textBox3.Text, passwordPattern))
            {
                label_Hide();
                label24.Show();
                return;
            }
            personInfo.insertUserDetails(textBox2.Text, textBox3.Text, textBox1.Text);
            MessageBox.Show("Sign-up successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

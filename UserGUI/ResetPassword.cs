using System;
using System.Net;
using System.Net.Mail;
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
using System.Data.SqlClient;

namespace EarthCove.UserGUI
{
    public partial class ResetPassword : Form
    {
        private string generatedOTP;
        PersonInfoDetails personInfoDetails;
        SignIn signIn;
        public ResetPassword(SignIn signIn)
        {
            InitializeComponent();
            this.signIn = signIn;
            /*panel4.Visible = false;
            button2.Visible = false;*/
            panel5.Visible = false;
            panel6.Visible = false;
           personInfoDetails = new PersonInfoDetails();
        }

        private void ResetPassword_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ResetPassword_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string userEmail = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(userEmail))
            {
                MessageBox.Show("Please enter your email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!IsValidEmail(userEmail) || userEmail.Equals("someone@example.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            generatedOTP = EmailVerification.SendVerificationEmail(userEmail);

            if (generatedOTP != null)
            {
                MessageBox.Show("Verification code sent successfully. Please check your email.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                panel2.Visible = false;
                panel5.Location = new System.Drawing.Point(176, 146);
                panel5.Visible = true;
            }
            else
            {
                MessageBox.Show("Failed to send verification code. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool IsValidEmail(string email)
        {
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string enteredOTP = textBox2.Text.Trim();

            if (enteredOTP == generatedOTP)
            {
                MessageBox.Show("OTP verified successfully! You can now reset your password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Proceed with password reset logic
                panel5.Visible = false;
                panel6.Location = new System.Drawing.Point(176, 146);
                panel6.Visible = true;
            }
            else
            {
                MessageBox.Show("Invalid OTP. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string newPassword = textBox3.Text.Trim();
            string confirmPassword = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Password fields cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Password Update Successfully Done");
            personInfoDetails.User_Info(newPassword, textBox1.Text.Trim());
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        /*private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }*/
    }
}

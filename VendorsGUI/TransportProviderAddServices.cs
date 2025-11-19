using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using EarthCove.UserGUI;
using EarthCove.Classes;

namespace EarthCove.VendorsGUI
{
    public partial class TransportProviderAddServices : Form
    {
        private ServiceProvider transportProvider;
        private string serviceProviderType;
        private int serviceProviderId;
        private int transportId = 109393;
        HomePage homePage;
        public TransportProviderAddServices(ServiceProvider tp,HomePage homePage, string sptype,int id)
        {
            InitializeComponent();
            transportProvider = tp;
            this.homePage = homePage;
            serviceProviderType = sptype;
            serviceProviderId = id;
        }

        private void label_Hide()
        { 
            label14.Hide();
            label15.Hide();
             label16.Hide();
            label22.Hide();
            label23.Hide();
            label24.Hide();
            label25.Hide();
            label26.Hide();
            label27.Hide();
            label28.Hide();
        }
        private void BusProviderAddServices_Load(object sender, EventArgs e)
        {
            label_Hide();
        }

        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true; // Prevent typing
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void insertProviderAndTransport(DataBaseConnection dbc,string query)
        {
            using (SqlCommand cmd = new SqlCommand(query,dbc.con))
            {
                cmd.Parameters.AddWithValue("@spid", serviceProviderId);
                cmd.Parameters.AddWithValue("@tid", transportId);
                cmd.ExecuteNonQuery();
            }
        }
        private void insertNewTransport(int n)
        {
            DataBaseConnection dbc = new DataBaseConnection();
            try
            {
                dbc.dbcon();
                Queries queries = new Queries();
                using (SqlCommand cmd = new SqlCommand(queries.addNewTransport, dbc.con))
                {
                    transportId = int.Parse(textBox1.Text);
                    cmd.Parameters.AddWithValue("@tid", transportId);
                    cmd.Parameters.AddWithValue("@tname", textBox2.Text);
                    cmd.Parameters.AddWithValue("@ttype", serviceProviderType);
                    cmd.Parameters.AddWithValue("@tdep", textBox4.Text);
                    cmd.Parameters.AddWithValue("@tdes", textBox5.Text);
                    if (radioButton1.Checked)
                        cmd.Parameters.AddWithValue("@tri", 1);
                    else cmd.Parameters.AddWithValue("@tri", 2);
                    if (n == 1)
                    {
                        cmd.Parameters.AddWithValue("@tbusp", textBox6.Text);
                        cmd.Parameters.AddWithValue("@tbusaseats", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@tecop", textBox3.Text);
                        cmd.Parameters.AddWithValue("@tecoaseats", numericUpDown2.Value);
                    }
                    else if(n == 2)
                    {
                        cmd.Parameters.AddWithValue("@tbusp", textBox6.Text);
                        cmd.Parameters.AddWithValue("@tbusaseats", numericUpDown1.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@tecop", textBox3.Text);
                        cmd.Parameters.AddWithValue("@tecoaseats", numericUpDown2.Value);
                    }

                    cmd.ExecuteNonQuery();
                }
                //Insert Data ProviderAndTransport Table
                insertProviderAndTransport(dbc, queries.providerIdAndTransportId);
                MessageBox.Show("Sucessfully Add New " + serviceProviderType);
                UIThreadHelper.ShowFormSafe(homePage);
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found: " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //Check TextBox Empty or not
            if (!string.IsNullOrWhiteSpace(textBox1.Text) &&
                textBox1.Text.All(char.IsDigit)           &&
               !string.IsNullOrWhiteSpace(textBox2.Text)  &&
               !string.IsNullOrWhiteSpace(textBox4.Text)  &&
               !string.IsNullOrWhiteSpace(textBox5.Text)  &&
               !string.IsNullOrWhiteSpace(comboBox1.Text) &&
               (radioButton1.Checked || radioButton2.Checked) &&
               textBox4.Text.ToUpper() != textBox5.Text.ToUpper())
            { 
                       //check atleast one Transport Fare empty or not
                        if(!string.IsNullOrWhiteSpace(textBox6.Text) ||
                           !string.IsNullOrWhiteSpace(textBox3.Text))
                        {
                            bool businessFair = float.TryParse(textBox6.Text, out _);
                            bool economyFair = float.TryParse(textBox3.Text, out _);
                            if (businessFair || economyFair)
                            {
                                label_Hide();
                                if(businessFair && economyFair)
                                     insertNewTransport(1);
                                else
                                {
                                      if (businessFair) insertNewTransport(2);
                                      else insertNewTransport(3);
                                }
                               
                            }
                            else
                            {
                            label_Hide();
                            label24.Show();
                            label24.Text = "***Need Valid Fare";
                            //label24.ForeColor();
                            label25.Show();
                            label25.Text = "***Need Valid Fare";
                            }
                        }
                        else
                        {
                             label_Hide();
                             label24.Show();
                             label25.Show();
                        }

                }
            else if (string.IsNullOrWhiteSpace(textBox1.Text) || !textBox1.Text.All(char.IsDigit))
            {
                label_Hide();
                label16.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                label_Hide();
                label23.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                label_Hide();
                label14.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                label_Hide();
                label15.Show();
            }
            else if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                label_Hide();
                label22.Show();
            }
            else if(textBox4.Text.ToUpper() == textBox5.Text.ToUpper())
            {
                label_Hide();
                label14.Text = "***Need Different Departure Destination";
                label15.Text = "***Need Different Departure Destination";
                label14.Show();
                label15.Show();
            }
            else
            {
                label_Hide();
                label28.Show();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(transportProvider);
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox3.Text, out _))
            {
                label24.Text = "***Need Valid Fare";
                label24.Show();
            }
            else label24.Hide();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox3.Text, out _))
            {
                label25.Text = "***Need Valid Fare";
                label25.Show();
            }
            else label25.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click_1(object sender, EventArgs e)
        {

        }

        private void TransportProviderAddServices_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

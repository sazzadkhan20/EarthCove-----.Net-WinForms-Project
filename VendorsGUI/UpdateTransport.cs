using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EarthCove.UserGUI;
using System.Data.SqlClient;
using System.IO;
using EarthCove.Classes;

namespace EarthCove.VendorsGUI
{
    public partial class UpdateTransport : Form
    {
        SignIn signIn;
        ServiceProvider transportProvider;
        Transport transport;
        int classIndentifier;
        HomePage homePage;
        UpdateTransportDetails transportDetails;
        public UpdateTransport(ServiceProvider transportProvider, HomePage homePage, SignIn signIn,Transport transport,int classIndentifier)
        {
            InitializeComponent();
            transportDetails = new UpdateTransportDetails();
            this.transportProvider = transportProvider;
            this.homePage = homePage;
            this.signIn = signIn;
            this.transport = transport;
            this.classIndentifier = classIndentifier;

        }

        private void label_Hide()
        {
            label25.Hide();
            label17.Hide();
            label16.Hide();
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void UpdateTransport_Load(object sender, EventArgs e)
        {
            label7.Text = transport.TransportName + " : " + transport.TransportId.ToString();
            textBox2.Text = transport.TransportName;
            textBox4.Text = transport.TransportDeparture;
            textBox5.Text = transport.TransportDestination;
            if(classIndentifier == 0)
            {
                label9.Text = "Business Class";
                label1.Text = "Available Seats Right Now  "+transport.TransportBusinessClassAvailableSeats.ToString();
                textBox6.Text = transport.TransportBusinessClassPrice.ToString();
            }
            else
            {
                label9.Text = "Economy Class";
                label1.Text = "Available Seats Right Now  " + transport.TransportEconomyClassAvailableSeats.ToString();
                textBox6.Text = transport.TransportEconomyClassPrice.ToString();
            }
            if (transport.TransportRouteInfo == 1) radioButton1.Checked = true;
            else radioButton2.Checked = true;
            label_Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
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

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox6.Text, out _)) label25.Show();
            else label25.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(transportProvider);
            this.Hide();
        }

        private void update_Transport(Queries queries,ref bool flag)
        {
            int tid = transport.TransportId;
             try
            {
                if (!string.IsNullOrWhiteSpace(textBox2.Text) && textBox2.Text.ToUpper() != transport.TransportName.ToUpper())
                {
                    transportDetails.updateTransportDetailsForString(queries.updateTransportName, textBox2.Text, tid);
                    Console.WriteLine(1);
                    flag = true;
                }
                if (!string.IsNullOrWhiteSpace(textBox4.Text) &&  textBox4.Text.ToUpper() != transport.TransportDeparture.ToUpper())
                {
                    transportDetails.updateTransportDetailsForString(queries.updateTransportDeparture, textBox4.Text, tid);
                    Console.WriteLine(2);
                    flag = true;
                }
                if (!string.IsNullOrWhiteSpace(textBox5.Text) && textBox5.Text.ToUpper() != transport.TransportDestination.ToUpper())
                {
                    transportDetails.updateTransportDetailsForString(queries.updateTransportDestination, textBox5.Text, tid);
                    Console.WriteLine(3);
                    flag = true;
                }
                if (float.TryParse(textBox6.Text, out _))
                {
                    if (classIndentifier == 0 && Convert.ToSingle(textBox6.Text) != transport.TransportBusinessClassPrice)
                    {
                        transportDetails.updateTransportDetailsForFloat(queries.updateTransportBusinessClassPrice, Convert.ToSingle(textBox6.Text), tid);
                        Console.WriteLine(4);
                        flag = true;
                    }
                    else if (classIndentifier == 1 && Convert.ToSingle(textBox6.Text) != transport.TransportEconomyClassPrice)
                    {
                        transportDetails.updateTransportDetailsForFloat(queries.updateTransportEconomyClassPrice, Convert.ToSingle(textBox6.Text), tid);
                        Console.WriteLine(5);
                        flag = true;
                    }
                }
                if (radioButton1.Checked && transport.TransportRouteInfo == 2)
                {
                    transportDetails.updateTransportDetailsForFloat(queries.updateTransportRouteInfo, 1, tid);
                    flag = true;
                    Console.WriteLine(6);
                }
                if (radioButton2.Checked && transport.TransportRouteInfo == 1)
                {
                    transportDetails.updateTransportDetailsForFloat(queries.updateTransportRouteInfo, 2, tid);
                    flag = true;
                    Console.WriteLine(7);
                }
                if (numericUpDown1.Value != 0 && numericUpDown2.Value != 0)
                {
                    label16.Show();
                }
                else if (numericUpDown1.Value != 0)
                {
                    label16.Hide();
                    if (classIndentifier == 0)
                    {
                        transportDetails.updateTransportDetailsForFloat(queries.updateTransportBusinessClassSeats, transport.TransportBusinessClassAvailableSeats + Convert.ToInt32(numericUpDown1.Value), tid);
                        flag = true;
                        Console.WriteLine(8);
                    }
                    else
                    {
                        transportDetails.updateTransportDetailsForFloat(queries.updateTransportEconomyClassSeats, transport.TransportEconomyClassAvailableSeats + Convert.ToInt32(numericUpDown1.Value), tid);
                        flag = true;
                        Console.WriteLine(9);
                    }
                }
                else
                {
                    label16.Hide();
                    if (classIndentifier == 0)
                    {
                        if (transport.TransportBusinessClassAvailableSeats < numericUpDown2.Value)
                            label17.Show();
                        else
                        {
                            if (transport.TransportBusinessClassAvailableSeats != transport.TransportBusinessClassAvailableSeats - Convert.ToInt32(numericUpDown2.Value))
                            {
                                transportDetails.updateTransportDetailsForFloat(queries.updateTransportBusinessClassSeats, transport.TransportBusinessClassAvailableSeats - Convert.ToInt32(numericUpDown2.Value), tid);
                                label17.Hide();
                                flag = true;
                            }
                        }
                    }
                    else
                    {
                        if (transport.TransportEconomyClassAvailableSeats < numericUpDown2.Value)
                            label17.Show();
                        else
                        {
                            if(transport.TransportEconomyClassAvailableSeats != transport.TransportEconomyClassAvailableSeats - Convert.ToInt32(numericUpDown2.Value))
                            {
                                transportDetails.updateTransportDetailsForFloat(queries.updateTransportEconomyClassSeats, transport.TransportEconomyClassAvailableSeats - Convert.ToInt32(numericUpDown2.Value), tid);
                                label17.Hide();
                                flag = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found: " + ex.Message);
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Queries queries = new Queries();
                bool flag = false;
                update_Transport(queries,ref flag);
                if(flag) MessageBox.Show("Update Successfully done");
                else MessageBox.Show("Nothing Update here");
                /*this.Hide();
                homePage.Show();*/
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found: " + ex.Message);
            }
        }
        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private string image_path()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Multiselect = false, // Allow selecting only one file
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFile = openFileDialog.FileName;
                return selectedFile;
            }
            return null;
        }

        private void UpdateTransport_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

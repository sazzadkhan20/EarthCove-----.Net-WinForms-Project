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
using System.Text.RegularExpressions;
using EarthCove.Classes;

namespace EarthCove.VendorsGUI
{
    public partial class HotelProviderAddNewRooms : Form
    {
        ServiceProvider serviceProvider;
        HomePage homePage;
        SignIn signIn;
        Hotel hotel;
        List<string> uniqueRoom;
        public HotelProviderAddNewRooms(ServiceProvider serviceProvider,HomePage homePage,SignIn signIn,Hotel hotel, List<string> uniqueRoom)
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            this.homePage = homePage;
            this.signIn = signIn;
            this.hotel = hotel;
            this.uniqueRoom = uniqueRoom;
        }

        private void label_Hide()
        {
            //label24.Hide(); //picture requirement
            label25.Hide();
            label26.Hide();
            label28.Hide();
            label29.Hide();
            label38.Hide();
            label3.Hide();
        }
        private void HotelProviderAddNewRooms_Load(object sender, EventArgs e)
        {
            label_Hide();
            label1.Text = hotel.HotelName;
        }

        private string string_Validation(string description)
        {
            // Trim leading/trailing whitespace, newlines, and carriage returns
            description = description.Trim('\n', '\r', ' ');

            // Replace all internal whitespace (including multiple spaces, tabs, or newlines) with a single space
            description = Regex.Replace(description, @"\s+", " ");
            return description;
        }
        private bool room_Details_check()
        {
            if (!string.IsNullOrEmpty(textBox7.Text) &&
                comboBox1.SelectedIndex != -1 &&
                !string.IsNullOrEmpty(textBox3.Text) &&
                textBox3.Text.All(char.IsDigit) &&
                numericUpDown2.Value >= 1
                )
            {
                label_Hide();
                return true;
            }
            else if (string.IsNullOrEmpty(textBox7.Text))
            {
                label_Hide();
                label25.Show();
            }
            else if (comboBox1.SelectedIndex == -1)
            {
                label_Hide();
                label26.Show();
            }
            else if (string.IsNullOrEmpty(textBox3.Text))
            {
                label_Hide();
                label3.Show();
            }
            else if (!textBox3.Text.All(char.IsDigit))
            {
                label_Hide();
                label38.Show();
            }
            else if (numericUpDown2.Value < 1)
            {
                label_Hide();
                label28.Show();
            }
            return false;
        }
        private void create_Empty_Feild()
        {
            textBox7.Text = "";
            textBox3.Text = "";
            numericUpDown1.Value = 0;
            comboBox1.SelectedIndex = -1;
            numericUpDown2.Value = 1;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if(room_Details_check())
            {
                string roomDetails = string_Validation(textBox7.Text);
                int numberOfRooms = Convert.ToInt32(numericUpDown1.Value);
                string bedType = string_Validation(comboBox1.SelectedItem.ToString());
                foreach (var room in uniqueRoom)
                {
                    if (room.ToLower() == (roomDetails + " " + bedType).ToLower())
                    {
                        MessageBox.Show("You Already provide same type of room before,please provide unique Room");
                        create_Empty_Feild();
                        return;
                    }
                }
                float pricePerNight = Convert.ToSingle(textBox3.Text);
                int maxRoomCapacity = Convert.ToInt32(numericUpDown2.Value);
                string otherFacilities = "";
                if (checkBox1.Checked)
                    otherFacilities += checkBox1.Text + ",";
                if (checkBox2.Checked)
                    otherFacilities += checkBox2.Text + ",";
                if (checkBox3.Checked)
                    otherFacilities += checkBox3.Text + ",";
                otherFacilities += " ";
                RoomDetails roomInfo = new RoomDetails(roomDetails, numberOfRooms, bedType, pricePerNight, maxRoomCapacity, otherFacilities);
                DialogResult result = MessageBox.Show(
                    "Are you sure to Add Room: " + roomDetails,
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                    );
                if (result == DialogResult.Yes)
                {
                    PicturesForHotelRoom picturesForHotelRoom = new PicturesForHotelRoom(serviceProvider,homePage, hotel, roomInfo);
                    UIThreadHelper.ShowFormSafe(picturesForHotelRoom);
                    this.Hide();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(serviceProvider);
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox3.Text, out _)) label38.Show();
            else label38.Hide();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_KeyPress(object sender,KeyPressEventArgs e)
        {
            e.Handled = true;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void HotelProviderAddNewRooms_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

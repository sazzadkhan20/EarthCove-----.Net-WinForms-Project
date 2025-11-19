using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;
using EarthCove.UserGUI;
using System.Data.SqlClient;
using EarthCove.Classes;

namespace EarthCove.VendorsGUI
{
    public partial class HotelProviderAddServices : Form
    {
        private List<RoomDetails> roomList;
        public static List<Image> imageList;
        ServiceProvider serviceProvider;
        HomePage homePage;
        string Sp_Type;
        int serviceProviderId;
        private float startingPriceForRoom = int.MaxValue;
        private int totalAvailableRooms = 0;
        private List<string> uniqueRoom;
        private UpdateHotelAndRooms hotelRoom;
        public HotelProviderAddServices(ServiceProvider tp, HomePage homePage, string sptype, int id)
        {
            roomList =  new List<RoomDetails>();
            imageList = new List<Image>();
            hotelRoom = new UpdateHotelAndRooms();
            uniqueRoom = new List<string>();
            serviceProvider = tp;
            this.homePage = homePage;
            Sp_Type = sptype;
            serviceProviderId = id;
            InitializeComponent();
        }

        private void HotelProviderAddServices_Load(object sender, EventArgs e)
        {
            label_Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void label_Hide()
        {
            label14.Hide();
            label15.Hide();
            label16.Hide();
            label17.Hide();
            label18.Hide();
            //label24.Hide(); //picture requirement
            label25.Hide();
            label26.Hide();
            label27.Hide();
            label28.Hide();
            label29.Hide();
            label30.Hide();
            label38.Hide();
        }
        private string string_Validation(string description)
        {
            // Trim leading/trailing whitespace, newlines, and carriage returns
            description = description.Trim('\n', '\r', ' ');

            // Replace all internal whitespace (including multiple spaces, tabs, or newlines) with a single space
            description = Regex.Replace(description, @"\s+", " ");
            return description;
        }
        private bool hotel_Details_check()
        {
            string description = string_Validation(textBox6.Text);
            if (!string.IsNullOrWhiteSpace(textBox1.Text) &&
                textBox1.Text.All(char.IsDigit)      &&
                !string.IsNullOrWhiteSpace(textBox2.Text) &&
                !string.IsNullOrWhiteSpace(textBox4.Text) &&
                !string.IsNullOrWhiteSpace(textBox5.Text) &&
                description.Length >= 200            &&
                roomList.Count >= 1)
             {
                label_Hide();
                return true;
             }
            else if (string.IsNullOrWhiteSpace(textBox1.Text) || !textBox1.Text.All(char.IsDigit))
            {
                label_Hide();
                label14.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                label_Hide();
                label15.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                label_Hide();
                label16.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                label_Hide();
                label17.Show();
            }
            else if(description.Length < 200)
            {
                label_Hide();
                label18.Show();
            }
            else if (roomList.Count == 0)
            {
                label_Hide();
                label30.Show();
            }
            return false;
        }

        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true; // Prevent typing
        }
        private bool room_Details_check()
        {
            if (!string.IsNullOrWhiteSpace(textBox7.Text) &&
                comboBox1.SelectedIndex != -1        &&
                !string.IsNullOrWhiteSpace(textBox3.Text) &&
                textBox3.Text.All(char.IsDigit)      &&
                numericUpDown2.Value >= 1
                )
            {
                label_Hide();
                return true;
            }
            else if(string.IsNullOrWhiteSpace(textBox7.Text))
            {
                label_Hide();
                label25.Show();
            }
            else if (comboBox1.SelectedIndex == -1)
            {
                label_Hide();
                label26.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                label_Hide();
                label27.Show();
            }
            else if (!textBox3.Text.All(char.IsDigit))
            {
                label_Hide();
                label38.Show();
            }
            else if(numericUpDown2.Value < 1)
            {
                label_Hide();
                label28.Show();
            }
            return false;
        }

        private byte[] ImageToByteArray(Image imageIn)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                imageIn.Save(ms, imageIn.RawFormat);
                return ms.ToArray();
            }
        }

        private byte[] CombineImages(params byte[][] images)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                foreach (var image in images)
                {
                    ms.Write(image, 0, image.Length);  // Write each image into the stream
                }
                return ms.ToArray();
            }
        }

        private bool picture_check()
        {
            if (pictureBox1.Image != null &&
                pictureBox2.Image != null &&
                pictureBox3.Image != null &&
                pictureBox4.Image != null &&
                pictureBox5.Image != null) return true;
            return false;
        }

        private void insertNewHotel(string query, DataBaseConnection dbc,int hotelId, byte[] img1, byte[] img2, byte[] img3, byte[] img4, byte[] img5)
        {
            string hotelName = string_Validation(textBox2.Text);
            string hotelCityName = string_Validation(textBox4.Text);
            string hotelLocationDetails = string_Validation(textBox5.Text);
            if (!hotelLocationDetails.ToLower().Contains(hotelCityName.ToLower()))
                hotelLocationDetails += "," + hotelCityName;
            string hotelDescription = string_Validation(textBox6.Text);
            // Combine the byte arrays into one
            byte[] hotelImages = CombineImages(img1, img2, img3, img4, img5);
            //Add HotelDetails Table data 
            using (SqlCommand cmd = new SqlCommand(query, dbc.con))
            {
                cmd.Parameters.AddWithValue("@hid",hotelId);
                cmd.Parameters.AddWithValue("@hname", hotelName);
                cmd.Parameters.AddWithValue("@hcname", hotelCityName);
                cmd.Parameters.AddWithValue("@hlocdetails", hotelLocationDetails);
                cmd.Parameters.AddWithValue("@hdescription", hotelDescription);
                cmd.Parameters.AddWithValue("@himages", hotelImages);
                cmd.Parameters.AddWithValue("@hstartingprice", startingPriceForRoom);
                cmd.Parameters.AddWithValue("@htotalarooms", totalAvailableRooms);
                cmd.ExecuteNonQuery();
            }
        }

        private void insertProviderAndHotel(string query,DataBaseConnection dbc,int hotelId)
        {
            using (SqlCommand cmd = new SqlCommand(query,dbc.con))
            {
                cmd.Parameters.AddWithValue("@spid", serviceProviderId);
                cmd.Parameters.AddWithValue("@hid", hotelId);
                cmd.ExecuteNonQuery();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (hotel_Details_check() && picture_check())
            {
                int hotelId = Convert.ToInt32(textBox1.Text);
                DataBaseConnection dbc = new DataBaseConnection();
                Queries queries = new Queries();
                try
                {
                    dbc.dbcon();
                    byte[] img1 = ImageToByteArray(pictureBox1.Image);
                    byte[] img2 = ImageToByteArray(pictureBox2.Image);
                    byte[] img3 = ImageToByteArray(pictureBox3.Image);
                    byte[] img4 = ImageToByteArray(pictureBox4.Image);
                    byte[] img5 = ImageToByteArray(pictureBox5.Image);
                    //Add HotelDetails Table data
                    insertNewHotel(queries.addNewHotel, dbc, hotelId, img1, img2, img3, img4, img5);
                    //Add HotelAndRoomDetails Table Data
                    int i = 0;
                    for (int j = 0; j < imageList.Count; j++)
                    {
                        if ((j + 1) % 3 == 0)
                        {
                            byte[] imag1 = ImageToByteArray(imageList[j - 2]);
                            byte[] imag2 = ImageToByteArray(imageList[j - 1]);
                            byte[] imag3 = ImageToByteArray(imageList[j]);
                            byte[] roomImages = CombineImages(imag1, imag2, imag3);
                            hotelRoom.insertHotelAndRoomDetails(hotelId,roomImages,roomList[i]);
                            i++;
                        }
                    }
                    //Add ProviderAndHotel Table Data
                    insertProviderAndHotel(queries.providerIdAndHotelId, dbc, hotelId);
                    MessageBox.Show("Sucessfully Add New " + Sp_Type + " And Rooms");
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
            else if (!picture_check())
                MessageBox.Show("You must Provide Exactly 5 Pictures For Hotel","Error");

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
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

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox3.Text, out _)) label38.Show();
            else label38.Hide();
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        private void create_Empty_Feild()
        {
            textBox7.Text = "";
            numericUpDown1.Value = 0;
            comboBox1.SelectedIndex = -1;
            numericUpDown2.Value = 1;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            textBox3.Text = "";
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (room_Details_check())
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
                    "Are you sure to Add Room: "+ roomDetails,
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                    ) ;
                if(result == DialogResult.Yes)
                {
                    uniqueRoom.Add(roomDetails + " "+ bedType);
                    totalAvailableRooms += (int)numericUpDown1.Value;
                    startingPriceForRoom = Math.Min(startingPriceForRoom,Convert.ToSingle(textBox3.Text));
                    roomList.Add(roomInfo);
                    PicturesForHotelRoom picturesForHotelRoom = new PicturesForHotelRoom(this);
                    UIThreadHelper.ShowFormSafe(picturesForHotelRoom);
                    this.Hide();
                    //picturesForHotelRoom.FormClosed += (s, args) => this.Close();
                    create_Empty_Feild();
                }
            }
        }
        private string image_Path()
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string selectedFile = image_Path();
            if (selectedFile != null) pictureBox1.Image = Image.FromFile(selectedFile);

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            string selectedFile = image_Path();
            if (selectedFile != null) pictureBox2.Image = Image.FromFile(selectedFile);

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            string selectedFile = image_Path();
            if (selectedFile != null) pictureBox3.Image = Image.FromFile(selectedFile);

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            string selectedFile = image_Path();
            if (selectedFile != null) pictureBox4.Image = Image.FromFile(selectedFile);

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            string selectedFile = image_Path();
            if (selectedFile != null) pictureBox5.Image = Image.FromFile(selectedFile);

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(serviceProvider);
            this.Hide();
        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label34_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label36_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void HotelProviderAddServices_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

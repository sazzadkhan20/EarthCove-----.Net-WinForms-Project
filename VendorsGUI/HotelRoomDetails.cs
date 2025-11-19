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
using EarthCove.UserGUI;

namespace EarthCove.VendorsGUI
{
    public partial class HotelRoomDetails : Form
    {
        ServiceProvider serviceProvider;
        Hotel hotel;
        List<RoomDetails> roomList;
        int roomId = 100;
        UpdateHotelAndRooms updatehotel;
        int row = 0, column = 0;
        Queries queries;
        HomePage homePage;
        public HotelRoomDetails(ServiceProvider serviceProvider,HomePage homePage,Hotel hotel,List<RoomDetails> roomList)
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            this.homePage = homePage;
            this.hotel = hotel;
            this.roomList = roomList;
            updatehotel = new UpdateHotelAndRooms();
            queries = new Queries();
        }

        private void LoadDataIntoGrid()
        {
            dataGridView1.Rows.Clear(); // Clear existing rows

            foreach (var room in roomList)
            {
                dataGridView1.Rows.Add(
                    room.RoomDetailsInfo,
                    room.RoomBedType,
                    room.NumberOfRooms,
                    room.NumberOfBookedRooms,
                    room.RoomPrice,
                    room.RoomCapacity,
                    room.OtherFacilities
                );
            }
        }
        private void DisableSorting()
        {
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        private void show_HotelData()
        {
            textBox2.Text = hotel.HotelName;
            textBox1.Text = hotel.HotelCityName;
            textBox3.Text = hotel.HotelLocationDetails;
            textBox4.Text = hotel.HotelDescription;
        }
        private void HotelRoomDetails_Load(object sender, EventArgs e)
        {
            LoadDataIntoGrid();
            show_HotelData();
            label_Hide();
            panel_Hide();
            DisableSorting();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cellValue = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                string selectedData = cellValue != null ? cellValue.ToString() : "Empty Cell";
                MessageBox.Show("Selected Data: " + selectedData);
            }
        }

        private void set_Panel6_Data(List<string> rowData)
        {
            textBox9.Text = rowData[0];
            comboBox2.Text = rowData[1];
            numericUpDown4.Value = Convert.ToInt32(rowData[2]);
            textBox8.Text = rowData[4];
            numericUpDown3.Value = Convert.ToInt32(rowData[5]);
            string[] CheckBoxData = rowData[6].Split(',');

            // Reset checkboxes before checking values
            checkBox6.Checked = false;
            checkBox5.Checked = false;
            checkBox4.Checked = false;

            foreach (var data in CheckBoxData)
            {
                if (data.Trim() == "TV") checkBox6.Checked = true;
                if (data.Trim() == "Wifi") checkBox5.Checked = true;
                if (data.Trim() == "Air Condition") checkBox4.Checked = true;
            }


        }
       /* private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Prevent sorting when clicking column headers
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }*/

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            panel7.Show();
            panel6.Hide();
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                List<string> rowData = new List<string>();

                foreach (DataGridViewCell cell in selectedRow.Cells)
                {
                    rowData.Add(cell.Value?.ToString() ?? "N/A");
                }
                row = e.RowIndex;
                column = e.ColumnIndex;
                roomId = roomList[e.RowIndex].RoomId;
                set_Panel6_Data(rowData);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(serviceProvider);
            this.Hide();
        }

        // Event handler for Search Enter
        private void textBox6_Enter(object sender, EventArgs e)
        {
            if (textBox6.Text == "Search")
            {
                textBox6.Text = ""; // Clear placeholder
                textBox6.ForeColor = System.Drawing.Color.Black; // Set active text color
            }
        }

        // Event handler for Search Leave
        private void textBox6_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                textBox6.Text = "Search"; // Restore placeholder
                textBox6.ForeColor = System.Drawing.SystemColors.GrayText; // Set placeholder color
            }
        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox5.Text, out _))
            {
                label16.Show();
                label8.Hide();
            }
            else label16.Hide();
        }
        private void ComboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }
        private void numericUpDown2_ValueChanged_1(object sender, EventArgs e)
        {
            
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {

        }
        private string string_Validation(string description)
        {
            // Trim leading/trailing whitespace, newlines, and carriage returns
            description = description.Trim('\n', '\r', ' ');

            // Replace all internal whitespace (including multiple spaces, tabs, or newlines) with a single space
            description = Regex.Replace(description, @"\s+", " ");
            return description;
        }
        private void label_Hide()
        {
            label38.Hide();
            label25.Hide();
            label26.Hide();
            label16.Hide();
            label8.Hide();
            label18.Hide();
            label19.Hide();
            label20.Hide();
            label23.Hide();
        }
        private void panel_Hide()
        {
            panel6.Hide();
            panel7.Hide();
        }
        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox8.Text, out _)) label15.Show();
            else label15.Hide();
        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }
        private void update_HotelStartingPrice()
        {
            float price = int.MaxValue;
            foreach (var room in roomList)
            {
                if (room.RoomPrice < price)
                    price = room.RoomPrice;
            }
            updatehotel.updateHotelDetailsForFloat(queries.updateHotelStartingPrice, price, hotel.HotelId);
            hotel.HotelStartingPrice = price;
        }
        private void button5_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                   "Are you sure to Delete "+roomList[row].RoomDetailsInfo + " Room",
                   "Confirmation",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question
                   );
            if (result == DialogResult.Yes)
            {
                //Delete Room
                updatehotel.deleteInfoFromTable(queries.deleteHotelRoom, roomId);
                //update hotel Available Rooms
                updatehotel.updateHotelDetailsForFloat(queries.updateHotelAvailableRooms, hotel.HotelTotalAvaialbeRooms - roomList[row].NumberOfRooms, hotel.HotelId);
                hotel.HotelTotalAvaialbeRooms -= roomList[row].NumberOfRooms; //update hotel Total Available Rooms
                if (hotel.HotelStartingPrice == roomList[row].RoomPrice)
                {
                    roomList.RemoveAt(row); // delete from roomList
                    update_HotelStartingPrice(); //update hotel Starting Price
                }
                else roomList.RemoveAt(row); // delete from roomList
                dataGridView1.Rows.RemoveAt(row); //remove row from the List
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            panel7.Hide();
            panel6.Show();
        }

        private void label38_Click_1(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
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

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
        private void update_HotelInfo(ref bool flag)
        {
            try
            {
                string hotelName = string_Validation(textBox2.Text);
                string hotelCityName = string_Validation(textBox1.Text);
                string hotelLocation = string_Validation(textBox3.Text);
                if (!hotelLocation.ToLower().Contains(hotelCityName.ToLower()))
                    hotelLocation += "," + hotelCityName;
                string hotelDescription = string_Validation(textBox4.Text);
                if(!string.IsNullOrWhiteSpace(hotelName) && hotelName.ToLower() != hotel.HotelName.ToLower())
                {
                    updatehotel.updateHotelDetailsForString(queries.updateHotelName, hotelName, hotel.HotelId);
                    flag = true;
                }
                if(string.IsNullOrWhiteSpace(hotelName))
                {
                    label_Hide();
                    label18.Show();
                }
                if (!string.IsNullOrWhiteSpace(hotelCityName) && hotelCityName.ToLower() != hotel.HotelCityName.ToLower())
                {
                    updatehotel.updateHotelDetailsForString(queries.updateHotelCityName, hotelCityName, hotel.HotelId);
                    flag = true;
                }
                if(string.IsNullOrWhiteSpace(hotelCityName))
                {
                    label_Hide();
                    label19.Show();
                }
                if (!string.IsNullOrWhiteSpace(hotelLocation) && hotelLocation.ToLower() != hotel.HotelLocationDetails.ToLower())
                {
                    updatehotel.updateHotelDetailsForString(queries.updateHotelLocation, hotelLocation, hotel.HotelId);
                    flag = true;
                }
                if (string.IsNullOrWhiteSpace(hotelLocation))
                {
                    label_Hide();
                    label20.Show();
                }
                if (!string.IsNullOrWhiteSpace(hotelDescription) && hotelDescription.Length >= 200 && hotelDescription.ToLower() != hotel.HotelDescription.ToLower())
                {
                    updatehotel.updateHotelDetailsForString(queries.updateHotelDescription, hotelDescription, hotel.HotelId);
                    flag = true;
                }
                if(hotelDescription.Length < 200)
                {
                    label_Hide();
                    label23.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found: " + ex.Message);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            bool flag = false;
            update_HotelInfo(ref flag);
            if (flag) MessageBox.Show("Update Successfully done");
            else MessageBox.Show("Nothing to update");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void update_RoomInfo(ref bool flag)
        {
            try
            {
                string roomDetails = string_Validation(textBox9.Text);
                int availableRooms = Convert.ToInt32(numericUpDown4.Value);
                string roomBedType = string_Validation(comboBox2.Text);
                int capacity = Convert.ToInt32(numericUpDown3.Value);
                string otherFacilities = "";
                if (checkBox6.Checked)
                    otherFacilities += checkBox6.Text + ",";
                if (checkBox5.Checked)
                    otherFacilities += checkBox5.Text + ",";
                if (checkBox4.Checked)
                    otherFacilities += checkBox4.Text + ",";
                otherFacilities += " ";
                if (!string.IsNullOrWhiteSpace(roomDetails) && roomDetails != roomList[row].RoomDetailsInfo)
                {
                    updatehotel.updateHotelDetailsForString(queries.updateHotelRoomDetails, roomDetails, roomId);
                    //update data in table
                    dataGridView1.Rows[row].Cells[0].Value = roomDetails;
                    //update in roomList 
                    roomList[row].RoomDetailsInfo = roomDetails;
                    flag = true;
                }
                if(string.IsNullOrWhiteSpace(roomDetails))
                {
                    label_Hide();
                    label38.Show();
                }
                if (availableRooms != roomList[row].NumberOfRooms)
                {
                    updatehotel.updateHotelDetailsForFloat(queries.updateHotelNumOfRooms, availableRooms, roomId);
                    //update data in table
                    dataGridView1.Rows[row].Cells[2].Value = availableRooms;
                    //update hotel total avialable rooms
                    int totalaroom = hotel.HotelTotalAvaialbeRooms - roomList[row].NumberOfRooms + availableRooms;
                    updatehotel.updateHotelDetailsForFloat(queries.updateHotelAvailableRooms, totalaroom, hotel.HotelId);
                    hotel.HotelTotalAvaialbeRooms = totalaroom; //update hotel Total Available Rooms
                    roomList[row].NumberOfRooms = availableRooms; //update romList
                    flag = true;
                }
                if (comboBox2.SelectedIndex != -1 && roomBedType != roomList[row].RoomBedType)
                {
                    updatehotel.updateHotelDetailsForString(queries.updateHotelRoomBedType, roomBedType, roomId);
                    //update data in table
                    dataGridView1.Rows[row].Cells[1].Value = roomBedType;
                    //update data in table
                    dataGridView1.Rows[row].Cells[column].Value = availableRooms;
                    roomList[row].RoomBedType = roomBedType; //update roomList
                    flag = true;
                }
                if(float.TryParse(textBox8.Text,out _) && Convert.ToSingle(textBox8.Text) != roomList[row].RoomPrice)
                {
                    updatehotel.updateHotelDetailsForFloat(queries.updateHotelRoomPrice, Convert.ToSingle(textBox8.Text), roomId);
                    //update data in table
                    dataGridView1.Rows[row].Cells[4].Value = Convert.ToSingle(textBox8.Text);
                    roomList[row].RoomPrice = Convert.ToSingle(textBox8.Text); //update roomList
                    //update hotel Starting Price
                    if (hotel.HotelStartingPrice > Convert.ToSingle(textBox8.Text))
                    {
                        updatehotel.updateHotelDetailsForFloat(queries.updateHotelStartingPrice, Convert.ToSingle(textBox8.Text), hotel.HotelId);
                        hotel.HotelStartingPrice = Convert.ToSingle(textBox8.Text);
                    }
                    else
                        update_HotelStartingPrice();
                    flag = true;
                }
                if (capacity != roomList[row].RoomCapacity)
                {
                    updatehotel.updateHotelDetailsForFloat(queries.updateHotelRoomCapacity, capacity, roomId);
                    //update data in table
                    dataGridView1.Rows[row].Cells[5].Value = capacity;
                    roomList[row].RoomCapacity = capacity; //update roomList
                    flag = true;
                }
                if (!string.IsNullOrWhiteSpace(otherFacilities) && otherFacilities != roomList[row].OtherFacilities)
                {
                    updatehotel.updateHotelDetailsForString(queries.updateHotelRoomOtherFacilities, otherFacilities, roomId);
                    //update data in table
                    dataGridView1.Rows[row].Cells[6].Value = otherFacilities;
                    roomList[row].OtherFacilities = otherFacilities; //update roomList
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found: " + ex.Message);
            }
        }

        private bool room_Details_check()
        {
            if (!string.IsNullOrWhiteSpace(textBox7.Text) &&
                comboBox1.SelectedIndex != -1 &&
                !string.IsNullOrWhiteSpace(textBox5.Text) &&
                textBox5.Text.All(char.IsDigit)
                )
            {
                label_Hide();
                return true;
            }
            else if (string.IsNullOrWhiteSpace(textBox7.Text))
            {
                label_Hide();
                label25.Show();
            }
            else if (comboBox1.SelectedIndex == -1)
            {
                label_Hide();
                label26.Show();
            }
            else if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                label_Hide();
                label8.Show();
            }
            return false;
        }
        private void create_Empty_Feild()
        {
            textBox7.Text = "";
            textBox5.Text = "";
            numericUpDown1.Value = 0;
            comboBox1.SelectedIndex = -1;
            numericUpDown2.Value = 1;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(room_Details_check())
            {
                string roomDetails = string_Validation(textBox7.Text);
                int numberOfRooms = Convert.ToInt32(numericUpDown1.Value);
                string bedType = string_Validation(comboBox1.SelectedItem.ToString());
                foreach (var room in roomList)
                {
                    if ((room.RoomDetailsInfo + " " + room.RoomBedType).ToLower() == (roomDetails + " " + bedType).ToLower())
                    {
                        MessageBox.Show("You Already provide same type of room before,please provide unique Room");
                        create_Empty_Feild();
                        return;
                    }
                }
                float pricePerNight = Convert.ToSingle(textBox5.Text);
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

        private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
        {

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

        private void HotelRoomDetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            bool flag = false;
            update_RoomInfo(ref flag);
            if (flag) MessageBox.Show("Update Successfully done");
            else MessageBox.Show("Nothing to update");
        }
    }
}

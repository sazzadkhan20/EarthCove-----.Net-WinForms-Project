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
    public partial class Admin_HotelDetails : Form
    {
        Management management; 
        string Sp_Type;
        List<Provider> providerList;
        Admin admin;
        int row = 0, column = 0;
        ListOfDataFromTables list;
        public Admin_HotelDetails(Management management,string Sp_Type,List<Provider> providerList,Admin admin)
        {
            InitializeComponent();
            this.management = management;
            this.Sp_Type = Sp_Type;
            this.providerList = providerList;
            this.admin = admin;
            list = new ListOfDataFromTables();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                ConfigureColumnsForTable2(dataGridView2);
                List<int> Hids = new List<int>();
                list.get_Hotel_Id(Hids, Convert.ToInt32(textBox1.Text));

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void Admin_HotelDetails_Load(object sender, EventArgs e)
        {
            DisableSorting();
        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void show_Table_DataForProvider(Provider provider)
        {
            dataGridView1.Rows.Add(
                provider.ID,
                provider.Name,
                provider.Address,
                provider.Mobile,
                provider.Email,
                provider.Password,
                provider.Balance
                ); ;
        }
        private void show_Table_DataInTextBox(List<string> rowData)
        {
            //Show Data
            textBox1.Text = rowData[0];
            textBox2.Text = rowData[1];
            textBox3.Text = Sp_Type;
            textBox4.Text = rowData[5];
            textBox5.Text = rowData[4];
            textBox6.Text = rowData[3];
            textBox7.Text = rowData[2];
        }
        private void Admin_HotelDetails_Load_1(object sender, EventArgs e)
        {
            ConfigureColumnsForTable1(dataGridView1);
            foreach (var provider in providerList)
            {
                if (Sp_Type == provider.Type)
                {
                    show_Table_DataForProvider(provider);
                }
            }
        }
        public static void ConfigureColumnsForTable2(DataGridView dataGridView)
        {
            // Clear existing columns
            dataGridView.Columns.Clear();

            // Add columns dynamically based on your Transport table
            dataGridView.Columns.Add("H_ID", "Service Provider ID");
            dataGridView.Columns.Add("H_Name", "Name");
            dataGridView.Columns.Add("H_CityName", "City");
            dataGridView.Columns.Add("H_LocationDetails", "Location");
            dataGridView.Columns.Add("H_Description", "Description");
            dataGridView.Columns.Add("H_AllRatingCount", "All Rating");
            dataGridView.Columns.Add("H_StartingPrice", "Starting Price");
            dataGridView.Columns.Add("H_TotalAvailableRooms", "Available Rooms");
            dataGridView.Columns.Add("H_TotalBookedRooms", "Booked Rooms");

            // Set column properties
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Auto-resize columns
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.ReadOnly = true; // Make columns read-only (if required)
            }
        }
        public static void ConfigureColumnsForTable1(DataGridView dataGridView)
        {
            // Clear existing columns
            dataGridView.Columns.Clear();

            // Add columns dynamically based on your Transport table
            dataGridView.Columns.Add("SP_ID", "Service Provider ID");
            dataGridView.Columns.Add("SP_Name", "Name");
            dataGridView.Columns.Add("SP_Address", "Address");
            dataGridView.Columns.Add("SP_Mobile", "Mobile");
            dataGridView.Columns.Add("SP_Email", "Email");
            dataGridView.Columns.Add("SP_Password", "Password");
            dataGridView.Columns.Add("SP_Balance", "Balance");

            // Set column properties
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Auto-resize columns
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.ReadOnly = true; // Make columns read-only (if required)
            }
        }
        private void Admin_HotelDetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        public void AddRowsForTable1(DataGridView dataGridView, List<Transport> transports)
        {
            dataGridView2.Rows.Clear();
            foreach (var tansport in transports)
            {
                dataGridView.Rows.Add(
                tansport.TransportId,
                tansport.TransportName,
                tansport.TransportDeparture,
                tansport.TransportDestination,
                tansport.TransportRouteInfo,
                tansport.TransportBusinessClassPrice,
                tansport.TransportBusinessClassAvailableSeats,
                tansport.TransportEconomyClassBookedSeats,
                tansport.TransportBusinessClassIncreasingPrice,
                tansport.TransportEconomyClassPrice,
                tansport.TransportEconomyClassAvailableSeats,
                tansport.TransportEconomyClassBookedSeats,
                tansport.TransportEconomyClassIncreasingPrice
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
        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            panel3.Show();
            panel2.Hide();
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                List<string> rowData = new List<string>();

                foreach (DataGridViewCell cell in selectedRow.Cells)
                {
                    rowData.Add(cell.Value?.ToString() ?? "N/A");
                }
                show_Table_DataInTextBox(rowData);
                row = e.RowIndex;
                column = e.ColumnIndex;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(management);
            this.Hide();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using EarthCove.UserGUI;
using System.IO;
using EarthCove.Classes;

namespace EarthCove.ManagementGUI
{
    public partial class Admin_TransportDetails : Form
    {
        Management management;
        string Sp_Type;
        List<Provider> providerList;
        Admin admin;
        ListOfDataFromTables list;
        UpdateTransportDetails updateTransport;
        int row = 0, column = 0;
        List<Transport> transports;
        Queries queries;
        public Admin_TransportDetails(Management management,string Sp_Type, List<Provider> providerList,Admin admin)
        {
            InitializeComponent();
            this.management = management;
            this.providerList = providerList;
            this.admin = admin;
            this.Sp_Type = Sp_Type;
            list = new ListOfDataFromTables();
            updateTransport = new UpdateTransportDetails();
            transports = new List<Transport>();
            queries = new Queries();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void panel_Hide()
        {
            panel2.Hide();
            panel3.Hide();
            panel4.Hide();
        }
        private void label_Hide()
        {
            label7.Hide();
            textBox6.Hide();
            label6.Hide();
            textBox5.Hide();
            label5.Hide();
            textBox4.Hide();
            label8.Hide();
            textBox7.Hide();
            button4.Hide();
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
                );;
        }
        private void DisableSorting()
        {
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        private void Admin_TransportDetails_Load(object sender, EventArgs e)
        {
            label_Hide();
            panel_Hide();
            DisableSorting();
            ConfigureColumnsForTable(dataGridView2);
            if (Sp_Type == "Bus")
            {
                label17.Text = "Bus Provider List";
                label4.Text = "Bus Providers and Services";
            }
            else
            {
                label17.Text = "Flight Provider List";
                label4.Text = "Flight Providers and Services";
            }
            foreach(var provider in providerList)
            {
                if(Sp_Type == provider.Type)
                {
                    show_Table_DataForProvider(provider);
                }
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                List<string> rowData = new List<string>();

                foreach (DataGridViewCell cell in selectedRow.Cells)
                {
                    rowData.Add(cell.Value?.ToString() ?? "N/A");
                }
                show_Table_DataInTextBox(rowData);
            }
        }
       /* private void gridView1_RowEnter(object sender, DataGridViewCellEventArgs e, DataGridView gridView1)
        {
            if (e.RowIndex >= 0)
            {
                // Get selected row data
                DataGridViewRow selectedRow = gridView1.Rows[e.RowIndex];
                List<string> rowData = new List<string>();

                // Remove any previously created dynamic panels to avoid overlap
                foreach (Control ctrl in panel1.Controls.OfType<Panel>().ToList())
                {
                    if (ctrl.Tag != null && ctrl.Tag.ToString() == "ActionPanel")
                    {
                        panel1.Controls.Remove(ctrl);
                        ctrl.Dispose();
                    }
                }

                // Create new action panel inside dynamicPanel
                Panel panel = DynamicComponentCreation.dynamic_Panel_Create(panel1, 230, 470, 484, 41);
                panel.Tag = "ActionPanel"; // Assign tag to identify and remove later

                // Create Buttons (Update & Delete)
                Button delete = DynamicComponentCreation.dynamic_Button_Create(panel, "Update", 15, 6, 124, 32, 9);
                Button update = DynamicComponentCreation.dynamic_Button_Create(panel, "Delete", 285, 6, 124, 32, 9);

                // Capture selected row data
                foreach (DataGridViewCell cell in selectedRow.Cells)
                {
                    rowData.Add(cell.Value?.ToString() ?? "N/A");
                }
     }*/

        /*private void gridView1_RowEnter(object sender, DataGridViewCellEventArgs e,DataGridView gridView1)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = gridView1.Rows[e.RowIndex];
                List<string> rowData = new List<string>();
                Panel panel = DynamicComponentCreation.dynamic_Panel_Create(panel1,370, 887, 484, 41);
                Button delete = DynamicComponentCreation.dynamic_Button_Create(panel, "update", 83, 6, 124, 32, 9);
                Button update = DynamicComponentCreation.dynamic_Button_Create(panel, "delete", 273, 6, 124, 32, 9);
                foreach (DataGridViewCell cell in selectedRow.Cells)
                {
                    rowData.Add(cell.Value?.ToString() ?? "N/A");
                }
                
            }
        }*/
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.ReadOnly = false;
            label7.Show();
            textBox6.Show();
            label6.Show();
            textBox5.Show();
            label5.Show();
            textBox4.Show();
            label8.Show();
            textBox7.Show();
            button4.Show();

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }
        public static void ConfigureColumnsForTable(DataGridView dataGridView)
        {
            // Clear existing columns
            dataGridView.Columns.Clear();

            // Add columns dynamically based on your Transport table
            dataGridView.Columns.Add("T_ID", "Transport ID");
            dataGridView.Columns.Add("T_Name", "Name");
            dataGridView.Columns.Add("T_Departure", "Departure");
            dataGridView.Columns.Add("T_Destination", "Destination");
            dataGridView.Columns.Add("T_RouteInfo", "Route Info");
            dataGridView.Columns.Add("T_BusinessClassPrice", "Business Class Price");
            dataGridView.Columns.Add("T_BusinessClassAvailableSeats", "Business Class Available Seats");
            dataGridView.Columns.Add("T_BusinessClassBookedSeats", "Business Class Booked Seats");
            dataGridView.Columns.Add("T_BusinessClassIncreasingPrice", "Business Class Increasing Price");
            dataGridView.Columns.Add("T_EconomyClassPrice", "Economy Class Price");
            dataGridView.Columns.Add("T_EconomyClassAvailableSeats", "Economy Class Available Seats");
            dataGridView.Columns.Add("T_EconomyClassBookedSeats", "Economy Class Booked Seats");
            dataGridView.Columns.Add("T_EconomyClassIncreasingPrice", "Economy Class Increasing Price");

            // Set column properties
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Auto-resize columns
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.ReadOnly = true; // Make columns read-only (if required)
            }
        }

        public void AddRowsForTable1(DataGridView dataGridView, List<Transport> transports)
        {
            dataGridView2.Rows.Clear();
            foreach(var tansport in transports)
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
        /*private void dynamcic_Panel_Create(List<Transport> transports,int n)
        {
            // Remove previous panel if it exists
            foreach (Control ctrl in panel1.Controls.OfType<Panel>().ToList())
            {
                if (ctrl.Tag != null && ctrl.Tag.ToString() == "DynamicPanel")
                {
                    panel1.Controls.Remove(ctrl);
                    ctrl.Dispose();  // Free memory
                }
            }
            Panel dynamicPanel1 = DynamicComponentCreation.dynamic_Panel_Create(panel1,11,523, 865, 348);
            dynamicPanel1.Tag = "DynamicPanel";  // Set tag to identify later for removal
            if (n == 0)
            {
                DynamicComponentCreation.dynamic_Label_Create(dynamicPanel1, "No Services Available Right Now", 468, 150, 263, 31, 14);
                return;
            }
            DynamicComponentCreation.dynamic_Label_Create(dynamicPanel1,"Provider Service List",468,5,263,31,14);
            DataGridView gridView1 = DynamicComponentCreation.dynamic_Data_GirdView(dynamicPanel1, 8, 51, 865, 300);
            *//*gridView1.CellClick += new DataGridViewCellEventHandler(this.gridView1_RowEnter);*//*
            gridView1.RowEnter += (s, e) => gridView1_RowEnter(s, e, gridView1);
            ConfigureColumnsForTable1(gridView1);
            AddRowsForTable1(gridView1, transports);
        }*/

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                List<int> tids = new List<int>();
                list.get_Transport_Id(tids,Convert.ToInt32(textBox1.Text));
                transports.Clear();
                updateTransport.addTransportList(tids, transports);
                AddRowsForTable1(dataGridView2,transports);
                panel4.Show();
            }
            else MessageBox.Show("First Select Any Provider From Table");
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void Admin_TransportDetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(management);
            this.Hide();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView2_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            panel3.Show();
            panel2.Hide();
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView2.Rows[e.RowIndex];
                List<string> rowData = new List<string>();

                foreach (DataGridViewCell cell in selectedRow.Cells)
                {
                    rowData.Add(cell.Value?.ToString() ?? "N/A");
                }
                row = e.RowIndex;
                column = e.ColumnIndex;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            panel3.Hide();
            panel2.Show();
            setText();
        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox15.Text, out _)) label18.Show();
            else label18.Hide();
        }

        private void label18_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox16.Text, out _)) label25.Show();
            else label25.Hide();
        }
        private void setText()
        {
            textBox14.Text = transports[row].TransportName;
            textBox13.Text = Sp_Type;
            textBox11.Text = transports[row].TransportDeparture;
            textBox10.Text = transports[row].TransportDestination;
            textBox12.Text = transports[row].TransportBusinessClassAvailableSeats.ToString();
            textBox9.Text = transports[row].TransportBusinessClassBookedSeats.ToString();
            textBox8.Text = transports[row].TransportBusinessClassPrice.ToString();
            textBox15.Text = transports[row].TransportBusinessClassIncreasingPrice.ToString();
            textBox19.Text = transports[row].TransportEconomyClassAvailableSeats.ToString();
            textBox18.Text = transports[row].TransportEconomyClassBookedSeats.ToString();
            textBox17.Text = transports[row].TransportEconomyClassPrice.ToString();
            textBox16.Text = transports[row].TransportEconomyClassIncreasingPrice.ToString();
        }
        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(float.TryParse(textBox15.Text,out _))
            {
                updateTransport.updateTransportDetailsForFloat(queries.updateTransportBusinessClassIncreasingPrice, Convert.ToSingle(textBox15.Text), transports[row].TransportId);
                dataGridView2.Rows[row].Cells[8].Value = Convert.ToSingle(textBox15.Text);
            }
            if(float.TryParse(textBox16.Text, out _))
            {
                updateTransport.updateTransportDetailsForFloat(queries.updateTransportEconomyClassIncreasingPrice, Convert.ToSingle(textBox16.Text), transports[row].TransportId);
                dataGridView2.Rows[row].Cells[12].Value = Convert.ToSingle(textBox16.Text);
            }
        }

        //
        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox18_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

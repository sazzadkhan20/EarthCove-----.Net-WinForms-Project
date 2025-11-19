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
using EarthCove.VendorsGUI;
using EarthCove.ManagementGUI;
using EarthCove.Classes;

namespace EarthCove.UserGUI
{
    public partial class SignIn : Form
    {
        HomePage homePage;
        PersonInfoDetails personInfo;
        ListOfDataFromTables list;
        public SignIn(HomePage homePage)
        {
            InitializeComponent();
            this.homePage = homePage;
            personInfo = new PersonInfoDetails();
            list = new ListOfDataFromTables();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "someone@example.com")
            {
                textBox1.Text = ""; // Clear placeholder
                textBox1.ForeColor = System.Drawing.Color.Black; // Set active text color
            }
        }

        // Event handler for email text box (textBox1) - Leave
        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "someone@example.com"; // Restore placeholder
                textBox1.ForeColor = System.Drawing.SystemColors.GrayText; // Set placeholder color
            }
        }

        // Event handler for password text box (textBox2) - Enter
        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Some@pass#123")
            {
                textBox2.Text = ""; // Clear placeholder
                textBox2.ForeColor = System.Drawing.Color.Black; // Set active text color
                textBox2.UseSystemPasswordChar = true; // Enable password masking
            }
        }

        // Event handler for password text box (textBox2) - Leave
        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.UseSystemPasswordChar = false; // Disable password masking
                textBox2.Text = "Some@pass#123"; // Restore placeholder
                textBox2.ForeColor = System.Drawing.SystemColors.GrayText; // Set placeholder color
            }
        }
        private void SignIn_Loader(object sender, EventArgs e)
        {
            pictureBox3.Show();
            pictureBox2.Hide();
            label_Hide();
            // Resize the form dynamically on load
            //this.ClientSize = new System.Drawing.Size(850, 650); // New size: 800x600
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ResetPassword resetPassword = new ResetPassword(this);
            UIThreadHelper.ShowFormSafe(resetPassword);
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SignUp signUp = new SignUp(this);
            UIThreadHelper.ShowFormSafe(signUp);
            this.Hide();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            DataBaseConnection dbc = new DataBaseConnection();
            Queries queries = new Queries();
            try
            {
                dbc.dbcon();
                object mg = personInfo.Person_Info(queries.managementPassword, textBox1.Text);

                object sp = personInfo.Person_Info(queries.serviceProviderEmail, textBox1.Text);
                object user = personInfo.Person_Info(queries.userPassword, textBox1.Text);

                if (mg != null) // // Admin Table data Search
                {
                    label21.Hide();
                    string password = mg.ToString();
                    if (password == textBox2.Text)
                    {
                        label_Hide();
                        object id = personInfo.Person_Info(queries.adminId, textBox1.Text);
                        int adminId = Convert.ToInt32(id.ToString());
                        List<Provider> providerList = new List<Provider>();
                        List<Package> packageList = new List<Package>();
                        List<User> userList = new List<User>();
                        list.get_PackageList(adminId,packageList);
                        list.get_ProviderList(adminId,providerList);
                        list.get_UserList(adminId,userList);
                        Admin admin = list.get_AdminInfo(adminId);
                        Management management = new Management(this,providerList,userList, packageList, admin);
                        UIThreadHelper.ShowFormSafe(management);
                        this.Hide();
                        textBox1.Clear();
                        textBox2.Clear();
                    }
                    else label22.Show();
                }
                else if (sp != null) // // Provider Table data Search
                {
                    label21.Hide();
                    string password = sp.ToString();
                    if (password == textBox2.Text)
                    {
                        label_Hide();
                        SqlCommand cmd2 = new SqlCommand(queries.serviceProviderIDAndType, dbc.con);
                        cmd2.Parameters.AddWithValue("@Email", textBox1.Text);
                        int id = 0;
                        string Sp_Type = "";
                        using (SqlDataReader reader = cmd2.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                id = Convert.ToInt32(reader["SP_ID"]); // taking Service Provider Id
                                Sp_Type = reader["SP_Type"].ToString();
                            }

                        }
                        //Console.WriteLine(Sp_Type);
                        if (Sp_Type == "Hotel")
                        {
                            List<int> HIds = new List<int>();
                            list.get_Hotel_Id(HIds, id);
                            ServiceProvider serviceProvider = new ServiceProvider(homePage, this, id, HIds, Sp_Type);
                            UIThreadHelper.ShowFormSafe(serviceProvider);
                            this.Hide();
                        }
                        else
                        {
                            List<int> tIds = new List<int>();
                            list.get_Transport_Id(tIds, id);
                            ServiceProvider serviceProvider = new ServiceProvider(homePage, this, id, tIds, Sp_Type);
                            UIThreadHelper.ShowFormSafe(serviceProvider);
                            this.Hide();
                        }
                        textBox1.Clear();
                        textBox2.Clear();
                    }
                    else label22.Show();
                }
                else if (user != null) // user Table data Search
                {
                     label21.Hide();
                    string password = user.ToString();
                    if (password == textBox2.Text)
                    {
                        label_Hide();
                        HomePage homePage = new HomePage(true);
                        UIThreadHelper.ShowFormSafe(homePage);
                        this.Hide();
                        textBox1.Clear();
                        textBox2.Clear();
                    }
                    else label22.Show();
                }
                else label21.Show();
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Move focus to the next TextBox
                textBox2.Focus();
                e.Handled = true; // Prevent further handling of the key
                e.SuppressKeyPress = true; // Suppress the default behavior of the Enter key
            }
        }

        private void textBox2_KeyDown(object sender,KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button4.PerformClick(); // Simulate a button click
                e.Handled = true; // Optional: Mark the event as handled
                e.SuppressKeyPress = true; // Optional: Suppress the default behavior
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox3.Hide();
            pictureBox2.Show();
            textBox2.UseSystemPasswordChar = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox2.Hide();
            pictureBox3.Show();
            textBox2.UseSystemPasswordChar = true;
        }

        private void SignIn_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label_Hide()
        {
            label21.Hide();
            label22.Hide();
        }
        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUp signUp = new SignUp(this);
            UIThreadHelper.ShowFormSafe(signUp);
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            HomePage homePage = new HomePage();
            UIThreadHelper.ShowFormSafe(homePage);
            this.Hide();
        }

        /*private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }*/
    }
}

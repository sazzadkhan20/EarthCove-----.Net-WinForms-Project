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
using EarthCove.UserGUI;
using EarthCove.VendorsGUI;

namespace EarthCove.ManagementGUI
{
    public partial class Management : Form
    {
        private bool panelShow1;
        private bool panelShow2;
        List<Provider> providerList;
        List<User> userList;
        List<Package> packageList;
        Admin admin;
        SignIn signIn;
        public Management(SignIn signIn,List<Provider> providerList, List<User> userList,List<Package> packageList,Admin admin)
        {
            InitializeComponent();
            this.providerList = providerList;
            this.userList = userList;
            this.packageList = packageList;
            this.admin = admin;
            this.signIn = signIn;
            panelShow1 = false;
            panelShow2 = false;
        }

        private void panel_Hide1()
        {
            panel13.Hide();
            panel14.Hide();
            panel4.Hide();
            panel5.Hide();
        }
        private void panel_Hide2()
        {
            panel16.Hide();
            panel17.Hide();
            panel18.Hide();
        }
        private void panel_Show1()
        {
            panel13.Show();
            panel14.Show();
            panel4.Show();
            panel5.Show();
        }
        private void panel_Show2()
        {
            panel16.Show();
            panel17.Show();
            panel18.Show();
        }
        private void Management_Load(object sender, EventArgs e)
        {
            panel_Hide1();
            panel_Hide2();
            label14.Text = userList.Count().ToString();
            label15.Text = providerList.Count().ToString();
            label16.Text = admin.TotalOrders.ToString();
        }

        private void DashboardPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Management_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private void panel3_Click(object sender, EventArgs e)
        {
            panelShow1 = !panelShow1;
            if (panelShow1) panel_Show1();
            else panel_Hide1();
            panel_Hide2();
        }
        private void panel5_Click(object sender, EventArgs e)
        {
            panelShow2 = !panelShow2;
            if (panelShow2) panel_Show2();
            else panel_Hide2();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panel16_Click(object sender, EventArgs e)
        {
            Admin_HotelDetails admin_HotelDetails = new Admin_HotelDetails(this,"Hotel", providerList, admin);
            UIThreadHelper.ShowFormSafe(admin_HotelDetails);
            this.Hide();
        }
        private void panel16_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel17_Click(object sender, EventArgs e)
        {
            Admin_TransportDetails admin_TransportDetails = new Admin_TransportDetails(this, "Bus", providerList,admin);
            UIThreadHelper.ShowFormSafe(admin_TransportDetails);
            this.Hide();
        }
        private void panel18_Click(object sender, EventArgs e)
        {
            Admin_TransportDetails admin_TransportDetails = new Admin_TransportDetails(this, "Flight", providerList, admin);
            UIThreadHelper.ShowFormSafe(admin_TransportDetails);
            this.Hide();
        }
        private void panel17_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel18_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }

        private void panel12_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(signIn);
            this.Hide();
        }
        private void panel12_Paint(object sender, PaintEventArgs e)
        {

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

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panel19_Click(object sender, EventArgs e)
        {
            AddServiceProviders addServiceProviders = new AddServiceProviders(this);
            UIThreadHelper.ShowFormSafe(addServiceProviders);
            this.Hide();
        }
        private void panel19_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

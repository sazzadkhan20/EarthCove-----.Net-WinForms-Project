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

namespace EarthCove.VendorsGUI
{
    public partial class ServiceProvider : Form
    {
        private int serviceProviderId;
        SignIn signIn;
        HomePage homePage;
        private List<int> ListOfIds;
        string Sp_Type;
        UpdateHotelAndRooms room;
        public ServiceProvider(HomePage homePage,SignIn signIn,int spId,List<int> ListOfIds,string Sp_Type)
        {
            this.signIn = signIn;
            this.ListOfIds = ListOfIds;
            serviceProviderId = spId;
            this.homePage = homePage;
            this.Sp_Type = Sp_Type;
            room = new UpdateHotelAndRooms();
            InitializeComponent();
        }

        private void show_Profile(int serviceID)
        {
            DataBaseConnection dbc = new DataBaseConnection();
            Queries queries = new Queries();
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.serviceProviderProfile, dbc.con);
                cmd.Parameters.AddWithValue("@ServiceID", serviceID);
                SqlDataReader reader = cmd.ExecuteReader();
                if(reader.Read())
                {
                    label1.Text = "User Type        :   " + reader["SP_Type"].ToString() + " Provider";
                    label2.Text = "Service Type     :   " + reader["SP_Type"].ToString();
                    label3.Text = "User ID          :   " + serviceID.ToString();
                    label4.Text = "Name             :   " + reader["SP_Name"].ToString();
                    label5.Text = "Mobile           :   " + reader["SP_Mobile"].ToString();
                    label6.Text = "Email            :   " + reader["SP_Email"].ToString();
                    label7.Text = "Address          :   " + reader["SP_Address"].ToString();
                    label8.Text = "Balance          :   " + reader["SP_Balance"].ToString();
                }
                else MessageBox.Show("No User Found");
            }
            catch(Exception ex)
            {
                MessageBox.Show("An Error Found : " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }

        }

        private List<byte[]> SplitCombinedImages(byte[] combinedImages)
        {
            List<byte[]> images = new List<byte[]>();
            int index = 0;

            while (index < combinedImages.Length)
            {
                // Find the start of the next image (JPEG format: 0xFF, 0xD8)
                if (combinedImages[index] == 0xFF && combinedImages[index + 1] == 0xD8)
                {
                    int start = index;

                    // Find the end of the image (JPEG format: 0xFF, 0xD9)
                    while (index < combinedImages.Length - 1)
                    {
                        if (combinedImages[index] == 0xFF && combinedImages[index + 1] == 0xD9)
                        {
                            index += 2; // Move past the end marker
                            break;
                        }
                        index++;
                    }

                    // Extract the image bytes
                    int length = index - start;
                    byte[] imageBytes = new byte[length];
                    Array.Copy(combinedImages, start, imageBytes, 0, length);
                    images.Add(imageBytes);
                }
                else
                {
                    index++;
                }
            }

            return images;
        }

        private void AddPictureBoxesFromSplitImages(Panel dynamicPanel, List<byte[]> imageList)
        {
            int x = 22, y = 13; // Initial position for PictureBox
            int pictureBoxWidth = 101, pictureBoxHeight = 97;
            int spacing = 133; // Space between PictureBoxes
            int maxImages = Math.Min(imageList.Count, 4); // Limit to 4 images

            for (int i = 0; i < maxImages; i++)
            {
                if (imageList[i] != null && imageList[i].Length > 0) // Ensure image data exists
                {
                    using (var ms = new MemoryStream(imageList[i]))
                    {
                        PictureBox pictureBox = new PictureBox
                        {
                            Image = Image.FromStream(ms), // Convert byte[] to Image
                            Location = new Point(x, y),
                            Size = new Size(pictureBoxWidth, pictureBoxHeight),
                            SizeMode = PictureBoxSizeMode.StretchImage,
                            //BorderStyle = BorderStyle.FixedSingle
                        };

                        // Add PictureBox to the dynamic panel
                        dynamicPanel.Controls.Add(pictureBox);

                        // Update position for the next PictureBox
                        if (i % 2 == 0) // If it's the first or third image
                            x += spacing;
                        else // Move to the next row after 2 images
                        {
                            x = 22;
                            y += 103; // Move down
                        }
                    }
                }
            }
        }
        private void show_All_ServicesForHotel()
        {
            int xPos = 13, yPos = 10;
            int sz = 220;
            int gapSize = 22;
            int i = 0;
            DataBaseConnection dbc = new DataBaseConnection();
            Queries queries = new Queries();
            try
            {
                foreach (var hotelIds in ListOfIds)
                {
                    dbc.dbcon();
                    SqlCommand cmd = new SqlCommand(queries.hotelDetails, dbc.con);
                    cmd.Parameters.AddWithValue("@hId", hotelIds);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        //Create Transport Object
                        int hotelId = Convert.ToInt32(reader["H_ID"]);
                        string hotelName = reader["H_Name"].ToString();
                        string hotelCityName = reader["H_CityName"].ToString();
                        string hotelLocationDetails = reader["H_LocationDetails"].ToString();
                        string hotelDescription = reader["H_Description"].ToString();
                        int hotelRating = (int)Math.Round((double)Convert.ToInt32(reader["H_AllRatingSum"]) / Convert.ToInt32(reader["H_AllRatingCount"]));
                        float hotelStartingPrice = Convert.ToSingle(reader["H_StartingPrice"]);
                        int hotelTotalAvailabeRooms = Convert.ToInt32(reader["H_TotalAvailableRooms"]);
                        int hotelTotalBookedRooms = Convert.ToInt32(reader["H_TotalBookedRooms"]);
                        Hotel hotel = new Hotel(hotelId,hotelName,hotelCityName,hotelLocationDetails,
                                                hotelDescription,hotelRating,hotelStartingPrice,hotelTotalAvailabeRooms,
                                                hotelTotalBookedRooms);
                        //dynamic Panel--
                        Panel dynamicPanel = DynamicComponentCreation.dynamic_Panel_Create(panel2, xPos, yPos, 700, 220);
                        dynamicPanel.BorderStyle = BorderStyle.FixedSingle;
                        dynamicPanel.BackColor = Color.FromArgb(204, 229, 255);
                        dynamicPanel.Name = $"panel{i + 1}";

                        //Hotel Image Add

                        byte[] combinedImages = (byte[])reader["H_Images"];

                        // Split the combined images into individual image byte arrays
                        List<byte[]> imageList = SplitCombinedImages(combinedImages);
                        AddPictureBoxesFromSplitImages(dynamicPanel,imageList);

                        //Hotel Name with Id
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, hotel.HotelName, 325, 17, 400, 18, 11);

                        //Hotel Location
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, hotel.HotelLocationDetails, 325, 40, 400, 15, 9);

                        //Hotel Rating
                        string hRating = "Rating : " + hotel.HotelRating.ToString() +" Star";
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, hRating, 325, 60, 110, 14, 8);


                        //Hotel Total Available Rooms
                        string htaRooms = "Available Total Rooms : " + hotel.HotelTotalAvaialbeRooms.ToString();
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, htaRooms, 325, 77, 210, 14, 8);

                        //Hotel Total Booked Rooms
                        string htbRooms = "Booked Total Rooms : " + hotel.HotelTotalBookedRooms.ToString();
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, htbRooms, 325, 93, 210, 14, 8);

                        //Hotel Total Booked Rooms
                        string hPrice = "Price starting from : " + hotel.HotelStartingPrice.ToString() + " tk (1 Night)";
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, hPrice, 325, 108, 340, 14, 8);

                        //Hotel Room Details Button
                        Button roomDetails = DynamicComponentCreation.dynamic_Button_Create(dynamicPanel, "Room Details", 325, 150, 130, 30, 9);
                        roomDetails.Font = new Font("Arial", 9, FontStyle.Bold);
                        roomDetails.BackColor = Color.FromArgb(102, 178, 255);
                        roomDetails.Tag = i + 1; // Unique tag to identify the panel
                        roomDetails.Click += (sender, e) =>
                                Hotel_RoomDetails(sender, e, hotel);

                        //Hotel Add Rooms Button
                        Button addRooms = DynamicComponentCreation.dynamic_Button_Create(dynamicPanel, "Add Rooms", 490, 150, 130, 30, 9);
                        addRooms.Font = new Font("Arial", 9, FontStyle.Bold);
                        addRooms.BackColor = Color.FromArgb(102, 178, 255);
                        addRooms.Tag = i + 1; // Unique tag to identify the panel
                        addRooms.Click += (sender, e) =>
                                Hotel_AddNew_Rooms(sender, e, hotel);

                        yPos += sz + gapSize;
                        i++;
                    }
                    reader.Close();
                }
                dbc.con.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine("ServiceProvider");
                MessageBox.Show("An Error Found : " + ex.Message);
            }
        }

        private void show_All_ServicesForTransport()
        {
            int xPos = 16, yPos = 13;
            int sz = 249;
            int gapSize = 22;
            int i = 0;
            DataBaseConnection dbc = new DataBaseConnection();
            Queries queries = new Queries();
            try
            {
                foreach(var tid in ListOfIds)
                {
                    dbc.dbcon();
                    SqlCommand cmd = new SqlCommand(queries.transportDetails, dbc.con);
                    cmd.Parameters.AddWithValue("@tId",tid);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if(reader.Read())
                    {
                        //Create Transport Object
                        int transportId = (int)reader["T_ID"];
                        string transportName = reader["T_Name"].ToString();
                        string transportType = reader["T_type"].ToString();
                        string transportDeparture = reader["T_Departure"].ToString();
                        string transportDestination = reader["T_Destination"].ToString();
                        int transportBusinessClassAvailableSeats = Convert.ToInt32(reader["T_BusinessClassAvailableSeats"]);
                        int transportEconomyClassAvailableSeats = Convert.ToInt32(reader["T_EconomyClassAvailableSeats"]);
                        int transportBusinessClassBookedSeats = Convert.ToInt32(reader["T_BusinessClassBookedSeats"]);
                        int transportEconomyClassBookedSeats = Convert.ToInt32(reader["T_EconomyClassBookedSeats"]);
                        float transportBusinessClassPrice = Convert.ToSingle(reader["T_BusinessClassPrice"]);
                        float transportEconomyClassPrice = Convert.ToSingle(reader["T_EconomyClassPrice"]);
                        int transportrouteInfo = Convert.ToInt32(reader["T_RouteInfo"]);
                        Transport transport = new Transport(transportId,transportName,transportType,transportDeparture,
                            transportDestination,transportBusinessClassAvailableSeats,
                            transportEconomyClassAvailableSeats,transportBusinessClassBookedSeats,transportEconomyClassBookedSeats,
                            transportBusinessClassPrice,transportEconomyClassPrice,transportrouteInfo);
                        //dynamic Panel--
                        Panel dynamicPanel = DynamicComponentCreation.dynamic_Panel_Create(panel2, xPos, yPos, 700, 260);
                        dynamicPanel.BorderStyle = BorderStyle.FixedSingle;
                        dynamicPanel.BackColor = Color.FromArgb(204,229,255);
                        dynamicPanel.Name = $"panel{i + 1}";

                        //Transport Name with Id
                        string tname = transport.TransportName + " : " + transport.TransportId.ToString();
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, tname, 30, 10, 350, 24, 14);

                        //Transport Departure to Destination with Id
                        string location = transport.TransportDeparture +" to "+ transport.TransportDestination;
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, location, 30, 40, 200, 18, 11);

                        //Transport RouteInfo
                        string routeInfo = "";
                        if (transport.TransportRouteInfo == 1)
                            routeInfo = "RouteInfo : One way";
                        else routeInfo = "RouteInfo : Round way";
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, routeInfo, 30, 66, 200, 18, 11);

                        //Transport Business Class
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, "Bussiness Class", 30, 100, 134, 18, 11);

                        //Transport Business Class Available Seats
                        string baSeats = "Available Seats : "+transport.TransportBusinessClassAvailableSeats.ToString();
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, baSeats, 30, 130, 150, 15, 9);

                        //Transport Business Class Booked Seats
                        string bbSeats = "Booked Seats : " + transport.TransportBusinessClassBookedSeats.ToString();
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, bbSeats, 30, 159, 150, 15, 9);

                        //Transport Business Class ticket Price
                        string btp = "Ticket Price Per Seats : " + transport.TransportBusinessClassPrice.ToString()+" Tk";
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, btp, 30, 188, 250, 15, 9);

                        //Transport Business Class Update Button
                        Button bupdate = DynamicComponentCreation.dynamic_Button_Create(dynamicPanel, "Update", 125, 212, 98, 34, 11);
                        bupdate.Font = new Font("Arial", 11, FontStyle.Bold);
                        bupdate.BackColor = Color.FromArgb(102, 178, 255);
                        bupdate.Tag = i + 1; // Unique tag to identify the panel
                        bupdate.Click += (sender, e) =>
                                BusinessClass_Update_Button(sender, e, transport);


                        //Transport Economy Class
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, "Economy Class", 460, 100, 127, 18, 11);

                        //Transport Economy Class Available Seats
                        string eaSeats = "Available Seats : " + transport.TransportEconomyClassAvailableSeats.ToString();
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, eaSeats, 460, 130, 150, 15, 9);

                        //Transport Business Class Booked Seats
                        string ebSeats = "Booked Seats : " + transport.TransportEconomyClassBookedSeats.ToString();
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, ebSeats, 460, 159, 150, 15, 9);

                        //Transport Business Class ticket Price
                        string etp = "Ticket Price Per Seats : " + transport.TransportEconomyClassPrice.ToString() + " Tk";
                        DynamicComponentCreation.dynamic_Label_Create(dynamicPanel, etp, 460, 188, 250, 15, 9);

                        //Transport Business Class Update Button
                        Button eupdate = DynamicComponentCreation.dynamic_Button_Create(dynamicPanel, "Update", 530, 212, 98, 34, 11);
                        eupdate.Font = new Font("Arial", 11, FontStyle.Bold);
                        eupdate.BackColor = Color.FromArgb(102, 178, 255);
                        eupdate.Tag = i + 2; // Unique tag to identify the panel
                        eupdate.Click += (sender, e) =>
                                EconomyClass_Update_Button(sender, e, transport);

                        yPos += sz + gapSize;
                        i++;
                    }
                    reader.Close();
                }
                dbc.con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found : " + ex.Message);
            }
        }

        private void get_HotelRoomDetails(int hotelId,List <string> roomDetailInfo)
        {
            DataBaseConnection dbc = new DataBaseConnection();
            Queries queries = new Queries();
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.roomDetails, dbc.con);
                cmd.Parameters.AddWithValue("@hId", hotelId);
                SqlDataReader reader = cmd.ExecuteReader();
                while(reader.Read())
                {
                    string info = reader["R_Details"].ToString() + " " + reader["R_BedType"].ToString();
                    roomDetailInfo.Add(info);
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("An Error Found "+ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
        }

        //Event handler For Hotel Provider Room Details
        private void Hotel_RoomDetails(object sender, EventArgs e, Hotel hotel)
        {
            Button clickedButton = sender as Button;
            int panelIndex = (int)clickedButton.Tag;
            List<RoomDetails> Rooms = new List<RoomDetails>();
            room.get_RoomDetails(hotel.HotelId, Rooms);
            HotelRoomDetails hotelRoomDetails = new HotelRoomDetails(this,homePage,hotel,Rooms);
            UIThreadHelper.ShowFormSafe(hotelRoomDetails);
            this.Hide();
        }
        //Event handler For Hotel Provider Add Room
        private void Hotel_AddNew_Rooms(object sender,EventArgs e,Hotel hotel)
        {
            Button clickedButton = sender as Button;
            int panelIndex = (int)clickedButton.Tag;
            List<string> uniqueRoom = new List<string>();
            get_HotelRoomDetails(hotel.HotelId, uniqueRoom);
            HotelProviderAddNewRooms addNewRooms = new HotelProviderAddNewRooms(this, homePage, signIn, hotel, uniqueRoom);
            UIThreadHelper.ShowFormSafe(addNewRooms);
            this.Hide();
        }
        // Event handler for Business Class
        private void BusinessClass_Update_Button(object sender, EventArgs e,Transport transport)
        {
            Button clickedButton = sender as Button;
            int panelIndex = (int)clickedButton.Tag;
            UpdateTransport updateTransport = new UpdateTransport(this,homePage, signIn, transport,0);
            UIThreadHelper.ShowFormSafe(updateTransport);
            this.Hide();
        }

        // Event handler for Economy Class
        private void EconomyClass_Update_Button(object sender, EventArgs e, Transport transport)
        {
            Button clickedButton = sender as Button;
            int panelIndex = (int)clickedButton.Tag;
            UpdateTransport updateTransport = new UpdateTransport(this,homePage, signIn, transport,1);
            UIThreadHelper.ShowFormSafe(updateTransport);
            this.Hide();
        }
        private void ServiceProvider_Load(object sender, EventArgs e)
        {
            //Console.WriteLine(tIds.Count());
            //foreach (var id in tIds) Console.WriteLine(id);
            if (Sp_Type == "Flight")
            {
                pictureBox2.Visible = false;
                pictureBox4.Visible = false;
            }
            else if (Sp_Type == "Hotel")
            {
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
            }
            else
            {
                pictureBox3.Visible = false;
                pictureBox4.Visible = false;
            }
            show_Profile(serviceProviderId);
            if(Sp_Type == "Hotel")
            {
                if (ListOfIds.Count() != 0) show_All_ServicesForHotel();
                else
                {
                    //Console.WriteLine(ListOfIds.Count);
                    Label label = new Label();
                    label.Text = "No Services Available Right Now";
                    label.Font = new Font("Century Gothic", 9, FontStyle.Regular);
                    label.Location = new Point(200, 150);
                    label.Size = new Size(200, 15);
                    panel2.Controls.Add(label);
                }
            }
            else
            {
                if (ListOfIds.Count() != 0) show_All_ServicesForTransport();
                else
                {
                    Label label = new Label();
                    label.Text = "No Services Available Right Now";
                    label.Font = new Font("Century Gothic", 9, FontStyle.Regular);
                    label.Location = new Point(200, 150);
                    label.Size = new Size(200, 15);
                    panel2.Controls.Add(label);
                }
            }
            panel3.Hide();
            panel1.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if(Sp_Type == "Hotel")
            {
                HotelProviderAddServices hotelProviderAddServices = new HotelProviderAddServices(this, homePage, Sp_Type, serviceProviderId);
                UIThreadHelper.ShowFormSafe(hotelProviderAddServices);
                this.Hide();

            }
            else
            {
                TransportProviderAddServices transportProviderAddServices= new TransportProviderAddServices(this, homePage, Sp_Type, serviceProviderId);
                UIThreadHelper.ShowFormSafe(transportProviderAddServices);
                this.Hide();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Show();
            panel2.Hide();
            panel4.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel1.Hide();
            panel2.Show();
            panel4.Show();
            //panel2.Controls.Add();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click_1(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            UIThreadHelper.ShowFormSafe(homePage);
            this.Hide();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            if(this.panel3.Visible)
                this.panel3.Hide();
            else
            this.panel3.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            /*Image image = Image.FromFile(@"C:\Users\zohur\OneDrive - American International University-Bangladesh\Desktop\All about AIUB\C#\Project Resources and Design\Asset v1\BUS\Hanif Paribahan\hanif2.png"); // Provide the fixed image path here

            if (image != null)
            {
                // Define the position and size of the image within the panel
                int x = 20;  // X-coordinate of the top-left corner of the image
                int y = 30;  // Y-coordinate of the top-left corner of the image
                int width = 300;  // Desired width of the image
                int height = 150; // Desired height of the image

                // Draw the image at the specified position and size
                e.Graphics.DrawImage(image, new Rectangle(x, y, width, height));
            }*/

        }

        private void button5_Click_1(object sender, EventArgs e)
        {

        }

        private void label10_Click_1(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click_2(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void ServiceProvider_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

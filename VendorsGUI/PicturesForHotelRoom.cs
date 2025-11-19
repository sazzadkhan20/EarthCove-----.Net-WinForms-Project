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
using System.IO;
using System.Data.SqlClient;
using EarthCove.Classes;

namespace EarthCove.VendorsGUI
{
    public partial class PicturesForHotelRoom : Form
    {
        HotelProviderAddServices hotelProviderAddServices;
        HomePage homePage;
        int AddRoom = 0;
        int AddNewRoom = 0;
        Hotel hotel;
        RoomDetails roomInfo;
        UpdateHotelAndRooms hotelRoom;
        //HotelRoomDetails hotelRoomDetails;
        ServiceProvider serviceProvider;
        public PicturesForHotelRoom(HotelProviderAddServices hotelProviderAddServices)
        {
            InitializeComponent();
            this.hotelProviderAddServices = hotelProviderAddServices;
            AddRoom++;
        }

        public PicturesForHotelRoom(ServiceProvider serviceProvider,HomePage homePage,Hotel hotel,RoomDetails roomInfo)
        {
            InitializeComponent();
            this.homePage = homePage;
            this.serviceProvider = serviceProvider;
            this.hotel = hotel;
            this.roomInfo = roomInfo;
            hotelRoom = new UpdateHotelAndRooms();
            AddNewRoom++;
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
                pictureBox3.Image != null)
                return true;
            return false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if(picture_check())
            {
                if(AddRoom == 1)
                {
                    HotelProviderAddServices.imageList.Add(pictureBox1.Image);
                    HotelProviderAddServices.imageList.Add(pictureBox2.Image);
                    HotelProviderAddServices.imageList.Add(pictureBox3.Image);
                    UIThreadHelper.ShowFormSafe(hotelProviderAddServices);
                    this.Hide();
                }
                else if(AddNewRoom == 1)
                {
                    byte[] img1 = ImageToByteArray(pictureBox1.Image);
                    byte[] img2 = ImageToByteArray(pictureBox2.Image);
                    byte[] img3 = ImageToByteArray(pictureBox3.Image);
                    byte[] roomImages = CombineImages(img1,img2,img3);
                    Queries queries = new Queries();
                    hotel.HotelTotalAvaialbeRooms += roomInfo.NumberOfRooms;
                    hotelRoom.updateHotelDetailsForFloat(queries.updateHotelAvailableRooms, hotel.HotelTotalAvaialbeRooms, hotel.HotelId);
                    if (roomInfo.RoomPrice < hotel.HotelStartingPrice)
                    {
                        hotel.HotelStartingPrice = roomInfo.RoomPrice;
                        hotelRoom.updateHotelDetailsForFloat(queries.updateHotelStartingPrice, roomInfo.RoomPrice,hotel.HotelId);
                    }
                    
                    hotelRoom.insertHotelAndRoomDetails(hotel.HotelId, roomImages,roomInfo);
                    UIThreadHelper.ShowFormSafe(serviceProvider);
                    this.Hide();

                }
            }
            else
            {
                MessageBox.Show("must have to provide 3 Pictures Each Room", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PicturesForHotelRoom_Load(object sender, EventArgs e)
        {

        }

        private void PicturesForHotelRoom_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

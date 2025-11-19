using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EarthCove.Classes
{
    public class UpdateHotelAndRooms
    {
        DataBaseConnection dbc = new DataBaseConnection();
        Queries queries = new Queries();
        public void insertHotelAndRoomDetails(int hotelId, byte[] RoomImages, RoomDetails roomInfo)
        {
            try
            {
                dbc.dbcon();
                string roomDetails = roomInfo.RoomDetailsInfo;
                int numberOfrooms = roomInfo.NumberOfRooms;
                string bedType = roomInfo.RoomBedType;
                float pricePerNight = roomInfo.RoomPrice;
                int maxRoomCapacity = roomInfo.RoomCapacity;
                string otherFacilities = roomInfo.OtherFacilities;
                using (SqlCommand cmd = new SqlCommand(queries.addNewRoomForHotel, dbc.con))
                {
                    cmd.Parameters.AddWithValue("@hid", hotelId);
                    cmd.Parameters.AddWithValue("@rdeatils", roomDetails);
                    cmd.Parameters.AddWithValue("@numofarooms", numberOfrooms);
                    cmd.Parameters.AddWithValue("@rbedtype", bedType);
                    cmd.Parameters.AddWithValue("@rprice", pricePerNight);
                    cmd.Parameters.AddWithValue("@rcapacity", maxRoomCapacity);
                    cmd.Parameters.AddWithValue("@rotherfacilities", otherFacilities);
                    cmd.Parameters.AddWithValue("@rimages", RoomImages);
                    cmd.ExecuteNonQuery();
                }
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
        public void get_RoomDetails(int hotelId, List<RoomDetails> roomDetailInfo)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.roomDetails, dbc.con);
                cmd.Parameters.AddWithValue("@hId", hotelId);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int roomId = (int)reader["R_ID"];
                    string roomDetails = reader["R_Details"].ToString();
                    int numOfaRooms = Convert.ToInt32(reader["NumberOfAvailableRooms"]);
                    int numOfbRooms = Convert.ToInt32(reader["NumberOfBookedRooms"]);
                    string roomBedType = reader["R_BedType"].ToString();
                    float price = Convert.ToSingle(reader["R_Price"]);
                    int capacity = Convert.ToInt32(reader["R_Capacity"]);
                    string otherFacilities = reader["R_OtherFacilities"].ToString();
                    float refundablePrice = Convert.ToSingle(reader["R_RefundableIncreasingPrice"]);
                    float nonRefundablePrice = Convert.ToSingle(reader["R_NonRefundableIncreasingPrice"]);
                    RoomDetails room = new RoomDetails(roomId, roomDetails, numOfaRooms, numOfbRooms, roomBedType, price, capacity, otherFacilities, refundablePrice, nonRefundablePrice);
                    roomDetailInfo.Add(room);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
        }
        public void updateHotelDetailsForString(string query, string val, int id)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(query, dbc.con);
                cmd.Parameters.AddWithValue("@value", val);
                cmd.Parameters.AddWithValue("@hId", id);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
        }
        public void updateHotelDetailsForFloat(string query, float val, int id)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(query, dbc.con);
                cmd.Parameters.AddWithValue("@value", val);
                cmd.Parameters.AddWithValue("@hId", id);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
        }
        public void deleteInfoFromTable(string query, int id)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(query, dbc.con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
        }
        public void LoadComboBox(ComboBox comboBox)
        {
            comboBox.Items.Clear();
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.hotelNameAndLocation,dbc.con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string item1 = reader["H_CityName"].ToString();
                    string item2 = reader["H_Name"].ToString();
                    // Check if the item already exists
                    if (!comboBox.Items.Contains(item1))
                    {
                        comboBox.Items.Add(item1);
                    }
                    if (!comboBox.Items.Contains(item2))
                    {
                        comboBox.Items.Add(item2);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
        }
}
}
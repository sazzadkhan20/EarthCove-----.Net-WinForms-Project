using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EarthCove.Classes
{
    public class UpdateTransportDetails
    {
        DataBaseConnection dbc = new DataBaseConnection();
        Queries queries = new Queries();
        public void updateTransportDetailsForString(string query, string val, int tId)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(query, dbc.con);
                cmd.Parameters.AddWithValue("@value", val);
                cmd.Parameters.AddWithValue("@tid", tId);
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
        public void updateTransportDetailsForFloat(string query, float val, int tId)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(query, dbc.con);
                cmd.Parameters.AddWithValue("@value", val);
                cmd.Parameters.AddWithValue("@tid", tId);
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
        public void addTransportList(List<int> ListOfIds,List<Transport> transports)
        {
            if (ListOfIds.Count() == 0) return;
            try
            {
                dbc.dbcon();
                foreach (var tid in ListOfIds)
                {
                    SqlCommand cmd = new SqlCommand(queries.transportDetails, dbc.con);
                    cmd.Parameters.AddWithValue("@tId", tid);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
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
                        float transportBusinessClassIncreasingPrice = Convert.ToSingle(reader["T_BusinessClassIncreasingPrice"]);
                        float transportEconomyClassIncreasingPrice = Convert.ToSingle(reader["T_EconomyClassIncreasingPrice"]);
                        Transport transport = new Transport(transportId, transportName, transportType, transportDeparture,
                            transportDestination, transportBusinessClassAvailableSeats,
                            transportEconomyClassAvailableSeats, transportBusinessClassBookedSeats, transportEconomyClassBookedSeats,
                            transportBusinessClassPrice, transportEconomyClassPrice, transportrouteInfo,transportBusinessClassIncreasingPrice,transportEconomyClassIncreasingPrice);
                        transports.Add(transport);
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
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EarthCove.Classes
{
    public class ListOfDataFromTables
    {
        DataBaseConnection dbc = new DataBaseConnection();
        Queries queries = new Queries();
        public void get_ProviderList(int id, List<Provider> providerList)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.ListOfProviders, dbc.con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int sid = (int)reader["SP_ID"];
                    string type = reader["SP_Type"].ToString();
                    string name = reader["SP_Name"].ToString();
                    string password = reader["SP_Password"].ToString();
                    string mobile = reader["SP_Mobile"].ToString();
                    string email = reader["SP_Email"].ToString();
                    string address = reader["SP_Address"].ToString();
                    float balanace = Convert.ToSingle(reader["SP_Balance"]);
                    //public Provider(int id, string name, string email, string password, string mobile, string type, string address, float balance)
                    Provider provider = new Provider(sid, name, email, password, mobile, type, address, balanace);
                    providerList.Add(provider);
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

        public void get_UserList(int id, List<User> userList)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.ListOfUsers, dbc.con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int uid = (int)reader["U_ID"];
                    string name = reader["U_Name"].ToString();
                    string password = reader["U_Password"].ToString();
                    string mobile = reader["U_Mobile"].ToString();
                    string email = reader["U_Email"].ToString();
                    string address = reader["U_Address"].ToString();
                    // public User(int id, string name, string email, string password, string mobile, string address)
                    User user = new User(uid, name, email, password, mobile, address);
                    userList.Add(user);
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

        public Admin get_AdminInfo(int id)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.adminInfo, dbc.con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int aid = (int)reader["M_ID"];
                    string name = reader["M_Name"].ToString();
                    string password = reader["M_Password"].ToString();
                    string email = reader["M_Email"].ToString();
                    float balanace = Convert.ToSingle(reader["M_Balance"]);
                    int orders = Convert.ToInt32(reader["totalOrders"]);
                    // public Admin(int id, string name, string email, string password, float balance, int totalOrders)
                    Admin admin = new Admin(aid, name, email, password, balanace, orders);
                    return admin;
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
            return null;
        }
        public void get_PackageList(int id, List<Package> packageList)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.ListOfPackages, dbc.con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int pid = (int)reader["P_ID"];
                    string name = reader["P_Name"].ToString();
                    string location = reader["P_Location"].ToString();
                    string duration = reader["P_Duration"].ToString();
                    string description = reader["P_Description"].ToString();
                    int capacity = (int)reader["P_Capacity"];
                    float price = Convert.ToSingle(reader["P_PerPersonCost"]);
                    //public Package(int packageID, string packageName, string packageLocation, string packageDuration, string packageDescription, int packageCapacity, float packagePerPersonCost)
                    Package package = new Package(pid, name, location, duration, description, capacity, price);
                    packageList.Add(package);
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
        public void get_Transport_Id(List<int> tIds, int id)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.transportIdsForServiceProviderId, dbc.con);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    tIds.Add((int)reader["T_ID"]);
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

        public void get_Hotel_Id(List<int> HIds, int id)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.hotelIdsForServiceProviderId, dbc.con);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HIds.Add((int)reader["H_ID"]);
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
    }
}

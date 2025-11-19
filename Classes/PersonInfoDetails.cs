using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EarthCove.Classes
{
    public class PersonInfoDetails
    {
        DataBaseConnection dbc = new DataBaseConnection();
        Queries queries = new Queries();
        public object Person_Info(string query,string val)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(query, dbc.con);
                cmd.Parameters.AddWithValue("@Email", val);

                object obj = cmd.ExecuteScalar();
                return obj;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Found: " + ex.Message);
            }
            finally
            {
                dbc.con.Close();
            }
            return null;
        }
        public  void User_Info(string val,string Email)
        {
            try
            {
                dbc.dbcon();
                SqlCommand cmd = new SqlCommand(queries.userPasswordChange, dbc.con);
                cmd.Parameters.AddWithValue("@val", val);
                cmd.Parameters.AddWithValue("@Email", Email);

                cmd.ExecuteScalar();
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
        public void insertUserDetails(string email,string pass,string mobile)
        {
            try
            {
                dbc.dbcon();
                
                using (SqlCommand cmd = new SqlCommand(queries.signInUser, dbc.con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pass", pass);
                    cmd.Parameters.AddWithValue("@mobile", mobile);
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
    }
}

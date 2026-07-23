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
using System.Net.Security; // Ensure you have the correct using directive for SQL Server

namespace BurnsBeachPhysioAdmin
{
    public partial class BBPAdminLogin : Form
    {
        public BBPAdminLogin()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=.;Initial Catalog=BurnsBeachDB;Integrated Security=True");

        private void btnLogin_Click(object sender, EventArgs e)
        {

            //If there is time I will implement a more secure way of storing passwords, such as hashing and salting.

            String username, password;

            username = txtUserName.Text.Trim();
            password = txtPassword.Text;

            //admin login hardcoded for testing purposes

            frmDashBoard dashboard = new frmDashBoard();
            this.Hide();
            dashboard.ShowDialog();
            dashboard = null; // Clear the reference to the dashboard form
            this.Show();

            txtPassword.Clear();
            txtUserName.Clear();

            txtUserName.Focus();



            if (Authenticate(username, password))
            {
                frmDashBoard dashboard = new frmDashBoard();
                this.Hide();
                dashboard.ShowDialog();
                dashboard = null; // Clear the reference to the dashboard form
                this.Show();

                txtPassword.Clear();
                txtUserName.Clear();

                txtUserName.Focus();
            }
            else
                            {
                MessageBox.Show("Error: User or Password not found, please try again");
                txtPassword.Clear();
                txtPassword.Focus();
            }

        }
        private bool Authenticate(string username, string password)
        {
            String query = "SELECT Name FROM AdminLogin WHERE UserName = '"+ username +"' AND PassWord = '"+ password +"'";

            DataSet ds = new DataSet();

            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

            try
            {
                adapter.Fill(ds,"Admins");
            }
            catch (SqlException )
            {
                conn.Close();
                return false;
            }
            finally
            {
                conn.Close();
            }

            if (ds.Tables["Admins"].Rows.Count > 0)
            {
                conn.Close();
                return true; // User found, authentication successful
            }
            else
            {
                conn.Close();
                return false; // User not found, authentication failed
            }






            //return true; // Placeholder for actual authentication logic
        }


    }
}

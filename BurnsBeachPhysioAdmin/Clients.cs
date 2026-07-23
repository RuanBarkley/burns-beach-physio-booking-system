using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // Ensure you have the correct using directive for SQL Server

namespace BurnsBeachPhysioAdmin
{
    public partial class frmRegisterClient : Form
    {
        public frmRegisterClient()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=.;Initial Catalog=BurnsBeachDB;Integrated Security=True");
        SqlCommand cmd = new SqlCommand();

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //VALIDATION

            //check if all fields are filled in
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtCell.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //check if dtpDOB is not today or in the future
            else if (dtpDOB.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("Date of Birth cannot be today or in the future.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //check if emergency contact name is filled in
            else if (string.IsNullOrWhiteSpace(txtEmerConName.Text) || string.IsNullOrWhiteSpace(txtEmergCell.Text.Trim()))
            {
                MessageBox.Show("Please fill in the Emergency Contact Name and number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // check if number of characters in txtCell and txtEmergCell is 10
            


            else if (txtCell.Text.Trim().Length != 10 || txtEmergCell.Text.Trim().Length != 10)
            {
                MessageBox.Show("Cell numbers must be 10 digits long.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string ClientName = txtName.Text.Trim();
            string ClientSurname = txtSurname.Text.Trim();
            string ClientEmail = txtEmail.Text.Trim();
            string ClientCell = txtCell.Text.Trim();
            string ClientEmerCon = txtEmerConName.Text.Trim()+","+txtEmergCell.Text.Trim();
            string Allergies = txtAllergies.Text.Trim();

            // date of birth as a DateTime object DD/MM/YYYY format
            DateTime ClintDOB = dtpDOB.Value;
            //Password is Surname+Initials of Name+ day of birth
            string ClientPassword = txtSurname.Text.Trim() + txtName.Text.Trim().Substring(0, 1) + dtpDOB.Value.Day.ToString("00");

            //Create UserName based on the first letter of the name and surname and 5 random digits
            Random rand = new Random();
            string ClientUserName = txtName.Text.Trim().Substring(0, 1).ToLower() + txtSurname.Text.Trim().ToLower() + rand.Next(10000, 99999).ToString();


            //DATABASE CONNECTION AND INSERTION
            //ClinentID, UserName, Name, Surname, Password, Email, CellNumber, Allergies,EmergencyContact, DOB
            
            conn.Open();

            string sqlCommand = "INSERT INTO ClientTable (UserName, Name, Surname, Password, Email, CellNumber, Allergies, EmergencyContact, DOB) " +
                                    "VALUES (@UserName, @Name, @Surname, @Password, @Email, @CellNumber, @Allergies, @EmergencyContact, @DOB)";
            
            cmd = new SqlCommand(sqlCommand, conn);

            cmd.Parameters.AddWithValue("@UserName", ClientUserName);
            cmd.Parameters.AddWithValue("@Name", ClientName);
            cmd.Parameters.AddWithValue("@Surname", ClientSurname);
            cmd.Parameters.AddWithValue("@Password", ClientPassword);
            cmd.Parameters.AddWithValue("@Email", ClientEmail);
            cmd.Parameters.AddWithValue("@CellNumber", ClientCell);
            cmd.Parameters.AddWithValue("@Allergies", Allergies);
            cmd.Parameters.AddWithValue("@EmergencyContact", ClientEmerCon);
            cmd.Parameters.AddWithValue("@DOB", ClintDOB);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Client registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show("Username: " + ClientUserName + "\nPassword: " + ClientPassword, "Credentials", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }

            this.Close(); // Close the form after successful registration



        }


    }
}

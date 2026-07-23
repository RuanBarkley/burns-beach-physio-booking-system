using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Management.Instrumentation; // Ensure you have the correct using directive for SQL Server
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BurnsBeachPhysioAdmin
{
    public partial class frmNewAppointment : Form
    {
        public frmNewAppointment()
        {
            InitializeComponent();
            pnlReferral.Enabled = false; // Initially disable the referral panel

            //Set dgViewClients to auto adjust columns to fit the content
            dgViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Adjust columns to fill the DataGridView
            dgViewClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgViewClients.MultiSelect = false; // Allow only single row selection
            dgViewClients.AllowUserToAddRows = false; // Disable the option to add new rows in the DataGridView
            dgViewClients.ReadOnly = true; // Make the DataGridView read-only to prevent editing

        }

        SqlConnection conn = new SqlConnection(@"Data Source=.;Initial Catalog=BurnsBeachDB;Integrated Security=True");

        //Variables for storing client and appointment details
        private int clientID;
        private string clientName;
        private string clientSurname;
        private string clientUserName;
        private string clientCellNumber;

        private DateTime appointmentDate = DateTime.Today; // Default to today 

        private string appointmentTime;
        private string appointmentType;
        private string appointmentPrice;
        private string appointmentRefferal;

        private string appointmentStatus;

        private void frmNewAppointment_Load(object sender, EventArgs e)
        {

            // Filter the DataGridView based on the text in txtFilter

            string filterText = txtFilter.Text.Trim().ToLower();
            try
            {
                conn.Open();

                SqlDataAdapter adapter = new SqlDataAdapter();
                DataSet ds = new DataSet();

                string query = "SELECT * FROM ClientTable";

                SqlCommand cmd = new SqlCommand(query, conn);

                adapter.SelectCommand = cmd;
                adapter.Fill(ds, "Clients");

                //only show the relevant columns in the DataGridView(Name, Surname, CellNumber and Email)
                dgViewClients.DataSource = ds.Tables["Clients"].DefaultView;
                dgViewClients.Columns["ClientID"].Visible = false; // Hide ClientID column
                dgViewClients.Columns["UserName"].Visible = false; // Hide UserName column
                dgViewClients.Columns["Password"].Visible = false; // Hide Password column
                dgViewClients.Columns["Allergies"].Visible = false; // Hide Allergies column
                dgViewClients.Columns["EmergencyContact"].Visible = false; // Hide EmergencyContact column
                dgViewClients.Columns["DOB"].Visible = false; // Hide DOB column

                dgViewClients.Columns["Name"].HeaderText = "First Name"; // Rename column header
                dgViewClients.Columns["CellNumber"].HeaderText = "Cellphone Number"; // Rename column header



            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();

            }

            // make calSelectDate not show past dates
            calSelectDate.MinDate = DateTime.Today; // Set the minimum date to today
            //make calSelectDate not show weekend dates

        }

        private void cbRefDoc_CheckedChanged(object sender, EventArgs e)
        {
            if(cbRefDoc.Checked)
            {
                // Enable the pnlReferal if checked
                pnlReferral.Enabled = true;
            }
            else
            {
                // Disable the pnlReferal if unchecked
                pnlReferral.Enabled = false;
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            // Filter the DataGridView based on the text in txtFilter

            string filterText = txtFilter.Text.Trim().ToLower();
            try
            {
                conn.Open();

                SqlDataAdapter adapter = new SqlDataAdapter();
                DataSet ds = new DataSet();

                string query = "SELECT * FROM ClientTable WHERE LOWER(Name) LIKE '%" + filterText + "%' OR LOWER(Surname) LIKE '%" + filterText + "%' OR CellNumber LIKE '%" + filterText + "%' ";

                SqlCommand cmd = new SqlCommand(query, conn);

                adapter.SelectCommand = cmd;
                adapter.Fill(ds, "Clients");

                //only show the relevant columns in the DataGridView(Name, Surname, CellNumber and Email)
                dgViewClients.DataSource = ds.Tables["Clients"].DefaultView;
                dgViewClients.Columns["ClientID"].Visible = false; // Hide ClientID column
                dgViewClients.Columns["UserName"].Visible = false; // Hide UserName column
                dgViewClients.Columns["Password"].Visible = false; // Hide Password column
                dgViewClients.Columns["Allergies"].Visible = false; // Hide Allergies column
                dgViewClients.Columns["EmergencyContact"].Visible = false; // Hide EmergencyContact column
                dgViewClients.Columns["DOB"].Visible = false; // Hide DOB column

                dgViewClients.Columns["Name"].HeaderText = "First Name"; // Rename column header
                dgViewClients.Columns["CellNumber"].HeaderText = "Cellphone Number"; // Rename column header

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the form when Cancel button is clicked
        }

        private void calSelectDate_DateChanged(object sender, DateRangeEventArgs e)
        {

            // Update the appointment date when a new date is selected in the calendar
            appointmentDate = calSelectDate.SelectionStart; // Get the selected date from the calendar

            if (appointmentDate.DayOfWeek == DayOfWeek.Saturday ||appointmentDate.DayOfWeek == DayOfWeek.Sunday)
            {

                // utomatically adjust the date to a nearby weekday.
                // If Saturday, move back to Friday; if Sunday, move forward to Monday.
                if (appointmentDate.DayOfWeek == DayOfWeek.Saturday)
                {
                    calSelectDate.SetDate(appointmentDate.AddDays(-1)); // sets to Friday
                }
                else // Sunday
                {
                    calSelectDate.SetDate(appointmentDate.AddDays(1)); // sets to Monday
                }
            }

            //check if the selected date is in the past
            if (appointmentDate < DateTime.Today)
            {
                lblDisplaySlot.Text = "NA";
                return;
            }

            string[] slots = { "08:00", "09:00", "10:00", "11:00", "12:00", "14:00", "15:00", "16:00" };

            //check what time slots are booked for the selected date and remove them from the slots array
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Time FROM AppointmentDetails WHERE Date = '" + appointmentDate + "'", conn);

                SqlDataReader reader = cmd.ExecuteReader();
                List<string> bookedSlots = new List<string>();

                while (reader.Read())
                {
                    bookedSlots.Add(reader["Time"].ToString());
                }
                reader.Close();

                // Remove booked slots from the slots array
                foreach (string slot in bookedSlots)
                {
                    if (slots.Contains(slot))
                    {
                        slots = slots.Where(s => s != slot).ToArray();
                    }
                }                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }

            //replace items in the combo box with the available slots in format HH:mm as a string
            cmbTimeSlot.Items.Clear(); 
            foreach (string slot in slots)
            {
                cmbTimeSlot.Items.Add(slot); // Add available time slots to the combo box
            }

            cmbTimeSlot.SelectedIndex = 0; // Select the first available slot by default
        }

        private void cmbTimeSlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            //display the selected time slot in the label with selected date
            lblDisplaySlot.Text = "Selected Date: " + appointmentDate.ToString("dd/MM/yyyy") + " at " + cmbTimeSlot.SelectedItem.ToString();
            appointmentTime = cmbTimeSlot.SelectedItem.ToString(); // Store the selected time slot
        }

        private void dgViewClients_SelectionChanged(object sender, EventArgs e)
        {
            //get the selected client details from the DataGridView
            try
            {
                if (dgViewClients.SelectedRows.Count > 0)
                {
                    var                 selectedRow = dgViewClients.SelectedRows[0];
                    clientID =          Convert.ToInt32(selectedRow.Cells["ClientID"].Value ?? 0);// Get the ClientID from the selected row, default to 0 if null
                    clientName =        selectedRow.Cells["Name"].Value?.ToString() ?? string.Empty;
                    clientSurname =     selectedRow.Cells["Surname"].Value?.ToString() ?? string.Empty;
                    clientUserName =    selectedRow.Cells["UserName"].Value?.ToString() ?? string.Empty;
                    clientCellNumber =  selectedRow.Cells["CellNumber"].Value?.ToString() ?? string.Empty;

                    txtClientName.Text = clientName;
                    txtClientSur.Text = clientSurname;
                    lblDisClUserName.Text = clientUserName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cmbTreatment_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
             *  • Sports massage – R800 
                • Conditioning session – R500 
                • Initial consultation – R700 
                • Injury rehabilitation – R1500
             * */

            // Set the appointment type and price based on the selected treatment
            switch (cmbTreatment.SelectedItem.ToString())
            {
                case "Sports massage":
                    appointmentType = "Sports massage";
                    appointmentPrice = "R800";
                    break;
                case "Conditioning session":
                    appointmentType = "Conditioning session";
                    appointmentPrice = "R500";
                    break;
                case "Initial consultation":
                    appointmentType = "Initial consultation";
                    appointmentPrice = "R700";
                    break;
                case "Injury rehabilitation":
                    appointmentType = "Injury rehabilitation";
                    appointmentPrice = "R1500";
                    break;
                default:
                    appointmentType = string.Empty;
                    appointmentPrice = string.Empty;
                    break;
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            /*
            private int clientID;
            private string clientName;
            private string clientSurname;
            private string clientUserName;
            private string clientCellNumber;

            private DateTime appointmentDate = DateTime.Today; // Default to today 

            private string appointmentTime;
            private string appointmentType;
            private string appointmentPrice;
            private string appointmentRefferal;

            private string appointmentStatus;             
             */

            // Validate that all required fields are filled in
            if (string.IsNullOrEmpty(cmbTimeSlot.Text) || string.IsNullOrEmpty(cmbTreatment.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //get treatement type and price from the combo box
            /* items in cmbTreatment
            Sports massage – R800
            Conditioning session – R500
            Initial consultation – R700
            Injury rehabilitation – R1500*/

            if (cmbTreatment.SelectedIndex == 0) // Sports massage
            {
                appointmentType = "Sports massage";
                appointmentPrice = "R800";
            }
            else if (cmbTreatment.SelectedIndex == 1) // Conditioning session
            {
                appointmentType = "Conditioning session";
                appointmentPrice = "R500";
            }
            else if (cmbTreatment.SelectedIndex == 2) // Initial consultation
            {
                appointmentType = "Initial consultation";
                appointmentPrice = "R700";
            }
            else if (cmbTreatment.SelectedIndex == 3) // Injury rehabilitation
            {
                appointmentType = "Injury rehabilitation";
                appointmentPrice = "R1500";
            }
            else
            {
                MessageBox.Show("Please select a treatment type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //check if checkbox cbRefDoc is checked and if so, get the referral details
            if (cbRefDoc.Checked)
            {
                appointmentRefferal = txtDocName.Text.Trim() + "," + txtDocPracNr.Text.Trim();
                if (string.IsNullOrEmpty(appointmentRefferal))
                {
                    MessageBox.Show("Please enter the referral details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                appointmentRefferal = string.Empty; // No referral if checkbox is not checked
            }

            // Set the appointment status to "Pending" by default
            appointmentStatus = "Booked";
            string appointmentPaid = "No"; // Default to not paid
            
            // Insert the appointment details into the database AppointmentDetails(ClientID, Date, Time, Treatment, Price, Status, Paid, Refferal)

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO AppointmentDetails (ClientID, Date, Time, Treatment, Price, Status, Paid, Refferal) " +
                                                                        "VALUES (@ClientID, @Date, @Time, @Treatment, @Price, @Status, @paid, @Refferal)", conn);

                cmd.Parameters.AddWithValue("@ClientID", clientID);
                cmd.Parameters.AddWithValue("@Date", appointmentDate);
                cmd.Parameters.AddWithValue("@Time", appointmentTime);
                cmd.Parameters.AddWithValue("@Treatment", appointmentType);
                cmd.Parameters.AddWithValue("@Price", appointmentPrice);
                cmd.Parameters.AddWithValue("@Status", appointmentStatus);
                cmd.Parameters.AddWithValue("@paid", appointmentPaid);
                cmd.Parameters.AddWithValue("@Refferal", appointmentRefferal);

                cmd.ExecuteNonQuery(); // Execute the insert command

                MessageBox.Show("Appointment created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }

            this.Close(); // Close the form after creating the appointment
        }
    }
}

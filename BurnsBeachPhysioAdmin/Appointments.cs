using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BurnsBeachPhysioAdmin
{
    public partial class frmAppointments : Form
    {
        public frmAppointments()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=.;Initial Catalog=BurnsBeachDB;Integrated Security=True");

        //Appointment Details and its client details variable declarations
        private int appointID;
        private DateTime appointDate;
        private string appointTime;
        private string treatmentType;
        private string price;
        private string status;
        private string paid;
        private string refferalDetails; //format [DoctorSurname],[10 DigitPractceNumber]

        //Client Details variable declarations
        private int clientID;//Linked to AppointmentDetails.ClientID
        private string clientUserName;
        private string clientName;
        private string clientSurname;
        private string clientEmail;
        private string clientCellNumber;
        private string clientAllerfies;
        private string clientEmergencyContact;//format [Name],[PhoneNumber(10Digits)]
        private string clientDOB;

        private void frmAppointments_Load(object sender, EventArgs e)
        {
            conn.Close();
            //Load appointments data into the DataGridView or other controls here

            dgViewAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Adjust columns to fill the DataGridView
            dgViewAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgViewAppointments.MultiSelect = false; // Allow only single row selection
            dgViewAppointments.AllowUserToAddRows = false; // Disable the option to add new rows in the DataGridView
            dgViewAppointments.ReadOnly = true; // Make the DataGridView read-only to prevent editing


            //Join the two table AppointmentDetails and ClientTable to get the required information
            SqlCommand cmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                "FROM AppointmentDetails a " +
                                "JOIN ClientTable c ON a.ClientID = c.ClientID", conn);
            LoadAppointments(cmd);

            // Select the first row in the DataGridView by default


        }

        private void LoadAppointments(SqlCommand cmd)
        {   //load appointments from the database into the DataGridView
            //From table AppointmentDetails = AppointID, Date, Treatment, Status
            //From table ClientTable(Linked by clientID in Apointment) =  Name, Cellnumber, Email


            dgViewAppointments.Columns.Clear();
            dgViewAppointments.DataSource = null; // Clear any existing data source


            try
            {
                conn.Close();
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgViewAppointments.DataSource = dt; // Bind the DataGridView to the DataTable

                // Set column headers
                dgViewAppointments.Columns["AppointID"].HeaderText = "AppID";
                // Set the width of the AppointID column
                dgViewAppointments.Columns["AppointID"].Width = 50;
                dgViewAppointments.Columns["Date"].HeaderText = "Appointment Date";
                dgViewAppointments.Columns["Treatment"].HeaderText = "Treatment Type";
                dgViewAppointments.Columns["Status"].HeaderText = "Status";
                // Set the width of the Status column
                dgViewAppointments.Columns["Status"].Width = 60;
                dgViewAppointments.Columns["Name"].HeaderText = "Client Name";
                dgViewAppointments.Columns["Surname"].HeaderText = "Client Surname";
                dgViewAppointments.Columns["CellNumber"].HeaderText = "Client Cell Number";
                // Set the width of the CellNumber column
                dgViewAppointments.Columns["Email"].HeaderText = "Client Email";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }

        private void dgViewAppointments_SelectionChanged(object sender, EventArgs e)
        {

            //retrieve the selected appointmentID from the DataGridView
            if (dgViewAppointments.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgViewAppointments.SelectedRows[0];
                appointID = Convert.ToInt32(selectedRow.Cells["AppointID"].Value);

                //with appointID retrieve the appointment details from the database
                SqlCommand cmd = new SqlCommand("SELECT * FROM AppointmentDetails WHERE AppointID = @AppointID", conn);
                cmd.Parameters.AddWithValue("@AppointID", appointID);

                try
                {
                    conn.Close();
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        //Retrieve appointment details
                        clientID = Convert.ToInt32(reader["ClientID"]);
                        appointDate = Convert.ToDateTime(reader["Date"]);
                        appointTime = reader["Time"].ToString();
                        treatmentType = reader["Treatment"].ToString();
                        price = reader["Price"].ToString();
                        status = reader["Status"].ToString();
                        paid = reader["Paid"].ToString();
                        refferalDetails = reader["Refferal"].ToString();
                        //Retrieve client details linked to the appointment
                        clientID = Convert.ToInt32(reader["ClientID"]);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving appointment details: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
                // Now retrieve the client details using the clientID from ClientTable
                SqlCommand clientCmd = new SqlCommand("SELECT * FROM ClientTable WHERE ClientID = @ClientID", conn);
                clientCmd.Parameters.AddWithValue("@ClientID", clientID);

                try
                {
                    conn.Open();
                    SqlDataReader clientReader = clientCmd.ExecuteReader();
                    if (clientReader.Read())
                    {
                        //Retrieve client details
                        clientUserName = clientReader["UserName"].ToString();
                        clientName = clientReader["Name"].ToString();
                        clientSurname = clientReader["Surname"].ToString();
                        clientEmail = clientReader["Email"].ToString();
                        clientCellNumber = clientReader["CellNumber"].ToString();
                        clientAllerfies = clientReader["Allergies"].ToString();
                        clientEmergencyContact = clientReader["EmergencyContact"].ToString();
                        clientDOB = Convert.ToDateTime(clientReader["DOB"]).ToShortDateString(); // Convert to short date string
                    }
                    clientReader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving client details: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }

                // Display the appointment and client details in the respective text boxes or labels
                dateTimePick.Value = appointDate;
                txtName.Text = clientName;
                txtSurname.Text = clientSurname;
                txtCell.Text = clientCellNumber;
                txtEmail.Text = clientEmail;
                txtTreatment.Text = treatmentType;
                txtTotal.Text = price;
                txtStatus.Text = status;
                txtPaid.Text = paid;
                txtReferal.Text = refferalDetails;
                txtAllergies.Text = clientAllerfies;
                txtEmergengyContact.Text = clientEmergencyContact;
                txtDate.Text = appointDate.ToShortDateString();

                //select matching time in the combobox cmTime with if-else statements

                if (appointTime == "08:00") cmTime.SelectedIndex = 0;
                else if (appointTime == "09:00") cmTime.SelectedIndex = 1;
                else if (appointTime == "10:00") cmTime.SelectedIndex = 2;
                else if (appointTime == "11:00") cmTime.SelectedIndex = 3;
                else if (appointTime == "12:00") cmTime.SelectedIndex = 4;
                else if (appointTime == "14:00") cmTime.SelectedIndex = 5;
                else if (appointTime == "15:00") cmTime.SelectedIndex = 6;
                else if (appointTime == "16:00") cmTime.SelectedIndex = 7;


                //if the appointment is completed disable cancel and complete buttons and enable invoice button
                if (status == "Completed")
                {
                    btnCancelApp.Enabled = false;
                    btnComplete.Enabled = false;
                    btnInvoice.Enabled = true;
                }
                else
                {
                    btnCancelApp.Enabled = true;
                    btnComplete.Enabled = true;
                    btnInvoice.Enabled = false;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the form when the Cancel button is clicked
        }

        private void btnCancelApp_Click(object sender, EventArgs e)
        {
            // Remove appointment from AppointmenDetails table

            if (appointID > 0) // Check if an appointment is selected
            {
                try
                {
                    conn.Close();
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("DELETE FROM AppointmentDetails WHERE AppointID = '" + appointID + "'", conn);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Appointment cancelled successfully.");

                    // Reload the appointments after cancellation
                    SqlCommand loadCmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                                        "FROM AppointmentDetails a " +
                                                        "JOIN ClientTable c ON a.ClientID = c.ClientID", conn);
                    LoadAppointments(loadCmd);


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cancelling appointment: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select an appointment to cancel.");
            }



        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            //update the appointment status to "Completed" in AppointmentDetails table
            if (appointID > 0) // Check if an appointment is selected
            {
                try
                {
                    conn.Close();
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE AppointmentDetails SET Status = 'Completed' WHERE AppointID = @AppointID", conn);
                    cmd.Parameters.AddWithValue("@AppointID", appointID);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Appointment marked as completed successfully.");
                    // Reload the appointments after completion
                    SqlCommand loadCmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                                        "FROM AppointmentDetails a " +
                                                        "JOIN ClientTable c ON a.ClientID = c.ClientID", conn);
                    LoadAppointments(loadCmd);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error completing appointment: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select an appointment to mark as completed.");
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            // Update the appointment status to "Paid" in AppointmentDetails table
            if (appointID > 0)
            {
                try
                {
                    conn.Close();
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE AppointmentDetails SET Paid = 'Yes' WHERE AppointID = @AppointID", conn);

                    cmd.Parameters.AddWithValue("@AppointID", appointID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Appointment marked as paid successfully.");
                    // Reload the appointments after payment
                    SqlCommand loadCmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                                        "FROM AppointmentDetails a " +
                                                        "JOIN ClientTable c ON a.ClientID = c.ClientID", conn);
                    LoadAppointments(loadCmd);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error marking appointment as paid: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select an appointment to mark as paid.");
            }

        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            // Remove appointment from AppointmentDetails table and add it to Invoicetable{InvoiceID, AppointmentID,ClientID,Date,Price,Treatment,Username,Balance}
            if (appointID > 0)
            {
                try
                {
                    conn.Close();
                    conn.Open();
                    // Insert into InvoiceTable
                    SqlCommand cmdInsert = new SqlCommand("INSERT INTO InvoiceTable (AppointmentID, ClientID, Date, Price, Treatment, Username, Balance) " +
                                                          "VALUES (@AppointmentID, @ClientID, @Date, @Price, @Treatment, @Username, @Balance)", conn);

                    cmdInsert.Parameters.AddWithValue("@AppointmentID", appointID);
                    cmdInsert.Parameters.AddWithValue("@ClientID", clientID);
                    cmdInsert.Parameters.AddWithValue("@Date", appointDate);
                    cmdInsert.Parameters.AddWithValue("@Price", price);
                    cmdInsert.Parameters.AddWithValue("@Treatment", treatmentType);
                    cmdInsert.Parameters.AddWithValue("@Username", clientUserName);
                    cmdInsert.Parameters.AddWithValue("@Balance", price); // Assuming balance is the same as price for the invoice
                    cmdInsert.ExecuteNonQuery();

                    // Now delete the appointment from AppointmentDetails
                    SqlCommand cmdDelete = new SqlCommand("DELETE FROM AppointmentDetails WHERE AppointID = @AppointID", conn);
                    cmdDelete.Parameters.AddWithValue("@AppointID", appointID);
                    cmdDelete.ExecuteNonQuery();

                    MessageBox.Show("Invoice created and appointment cancelled successfully.");

                    // Reload the appointments after invoicing
                    SqlCommand loadCmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                                        "FROM AppointmentDetails a " +
                                                        "JOIN ClientTable c ON a.ClientID = c.ClientID", conn);
                    LoadAppointments(loadCmd);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating invoice: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select an appointment to create an invoice.");
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            //Check fields from dateTimePick, cmTime, txtTreatment, txtReferal
            if (dateTimePick.Value == null || cmTime.SelectedIndex < 0 || string.IsNullOrWhiteSpace(txtTreatment.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            if (txtTreatment.Text == "Sports massage") // Sports massage
            {
                price = "R800";
            }
            else if (txtTreatment.Text == "Conditioning session") // Conditioning session
            {
                price = "R500";
            }
            else if (txtTreatment.Text == "Initial consultation") // Initial consultation
            {
                price = "R700";
            }
            else if (txtTreatment.Text == "Injury rehabilitation") // Injury rehabilitation
            {
                price = "R1500";
            }
            else//message box if treatment type is not valid showing the valid treatment types
            {
                MessageBox.Show("Please select a valid treatment type.\nValid types are:\n- Sports massage\n- Conditioning session\n- Initial consultation\n- Injury rehabilitation");
                return;
            }

            // Update the appointment details in AppointmentDetails table
            try
            {
                conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE AppointmentDetails SET Date = @Date, Time = @Time, Treatment = @Treatment, Price = @Price, Refferal = @Refferal WHERE AppointID = @AppointID", conn);

                cmd.Parameters.AddWithValue("@Date", dateTimePick.Value);
                cmd.Parameters.AddWithValue("@Time", cmTime.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Treatment", txtTreatment.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Refferal", txtReferal.Text);
                cmd.Parameters.AddWithValue("@AppointID", appointID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Appointment updated successfully.");

                // Reload the appointments after update
                SqlCommand loadCmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                                    "FROM AppointmentDetails a " +
                                                    "JOIN ClientTable c ON a.ClientID = c.ClientID", conn);
                LoadAppointments(loadCmd);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating appointment: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void txtClientFil_TextChanged(object sender, EventArgs e)
        {
            //filter appointments based on client name or surname in textbox txtClientFil
            string filterText = txtClientFil.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filterText))
            {
                // If the filter text is empty, reload all appointments
                SqlCommand cmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                                "FROM AppointmentDetails a " +
                                                "JOIN ClientTable c ON a.ClientID = c.ClientID", conn);
                LoadAppointments(cmd);
            }
            else
            {
                // Filter appointments based on client name or surname
                SqlCommand cmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                                "FROM AppointmentDetails a " +
                                                "JOIN ClientTable c ON a.ClientID = c.ClientID " +
                                                "WHERE LOWER(c.Name) LIKE @Filter OR LOWER(c.Surname) LIKE @Filter", conn);
                cmd.Parameters.AddWithValue("@Filter", "%" + filterText + "%");
                LoadAppointments(cmd);
            }
        }

        private void checkComplete_CheckedChanged(object sender, EventArgs e)
        {
            FilterAppointments();
        }

        private void checkPaid_CheckedChanged(object sender, EventArgs e)
        {
            FilterAppointments();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            FilterAppointments();

        }

        private void cbTreatment_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterAppointments();

        }

        private void FilterAppointments()
        {
            /////SORT THIS OUT LATER///////



            string treatementTypefilter = string.Empty;

            if (cbTreatment.SelectedIndex == 0) // Sports massage
            {
                treatementTypefilter = "Sports massage";
            }
            else if (cbTreatment.SelectedIndex == 1) // Conditioning session
            {
                treatementTypefilter = "Conditioning session";
            }
            else if (cbTreatment.SelectedIndex == 2) // Initial consultation
            {
                treatementTypefilter = "Initial consultation";

            }
            else if (cbTreatment.SelectedIndex == 3) // Injury rehabilitation
            {
                treatementTypefilter = "Injury rehabilitation";
            }
            //get checkboxes values
            bool isCompleteChecked = checkComplete.Checked;//in database it is Yes or No
            bool isPaidChecked = checkPaid.Checked;//in database it is Yes or No

            //convert isCompleteChecked and isPaidChecked to Yes or No strings
            string isComplete = isCompleteChecked ? "Yes" : "No";
            string isPaid = isPaidChecked ? "Yes" : "No";

            //get the filter text from the textbox
            string filterText = txtClientFil.Text.Trim().ToLower();

            //get date from calFlilter MonthCalendar 
            DateTime selectedDate = calFilter.SelectionRange.Start; // Get the selected date from the calendar



            //filter appointments based on treatementTypefilter, filterText, isComplete, isPaid and selectedDate
            SqlCommand cmd = new SqlCommand("SELECT a.AppointID, a.Date, a.Treatment, a.Status, c.Name, c.Surname, c.CellNumber, c.Email " +
                                            "FROM AppointmentDetails a " +
                                            "JOIN ClientTable c ON a.ClientID = c.ClientID " +
                                            "WHERE (a.Treatment = @TreatmentType OR @TreatmentType IS NULL) " +
                                            "AND (LOWER(c.Name) LIKE @Filter OR LOWER(c.Surname) LIKE @Filter) " +
                                            "AND (a.Status = @Status OR @Status IS NULL) " +
                                            "AND (a.Paid = @Paid OR @Paid IS NULL) " +
                                            "AND (CAST(a.Date AS DATE) = @SelectedDate OR @SelectedDate IS NULL)", conn);

            cmd.Parameters.AddWithValue("@TreatmentType", string.IsNullOrEmpty(treatementTypefilter) ? (object)DBNull.Value : treatementTypefilter);
            cmd.Parameters.AddWithValue("@Filter", "%" + filterText + "%");

            cmd.Parameters.AddWithValue("@Status", isComplete == "Yes" ? "Completed" : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Paid", isPaid == "Yes" ? "Yes" : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SelectedDate", selectedDate == DateTime.MinValue ? (object)DBNull.Value : selectedDate.Date);

            LoadAppointments(cmd);
        }
    }
}

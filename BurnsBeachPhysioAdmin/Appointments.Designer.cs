namespace BurnsBeachPhysioAdmin
{
    partial class frmAppointments
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.calFilter = new System.Windows.Forms.MonthCalendar();
            this.dgViewAppointments = new System.Windows.Forms.DataGridView();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblDetailsl = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.lblTreatment = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblFilterClient = new System.Windows.Forms.Label();
            this.pnlAppointment = new System.Windows.Forms.Panel();
            this.cmTime = new System.Windows.Forms.ComboBox();
            this.dateTimePick = new System.Windows.Forms.DateTimePicker();
            this.txtReferal = new System.Windows.Forms.TextBox();
            this.txtEmergengyContact = new System.Windows.Forms.TextBox();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTreatment = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtPaid = new System.Windows.Forms.TextBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.txtCell = new System.Windows.Forms.TextBox();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblReferal = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.checkPaid = new System.Windows.Forms.CheckBox();
            this.checkComplete = new System.Windows.Forms.CheckBox();
            this.cbTreatment = new System.Windows.Forms.ComboBox();
            this.txtClientFil = new System.Windows.Forms.TextBox();
            this.lblFilPaid = new System.Windows.Forms.Label();
            this.lblFilComplete = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblAppoint = new System.Windows.Forms.Label();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.btnInvoice = new System.Windows.Forms.Button();
            this.btnCancelApp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewAppointments)).BeginInit();
            this.pnlAppointment.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // calFilter
            // 
            this.calFilter.BackColor = System.Drawing.Color.Lime;
            this.calFilter.Location = new System.Drawing.Point(449, 9);
            this.calFilter.Name = "calFilter";
            this.calFilter.TabIndex = 0;
            // 
            // dgViewAppointments
            // 
            this.dgViewAppointments.BackgroundColor = System.Drawing.Color.FloralWhite;
            this.dgViewAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgViewAppointments.Location = new System.Drawing.Point(12, 450);
            this.dgViewAppointments.Name = "dgViewAppointments";
            this.dgViewAppointments.RowHeadersWidth = 51;
            this.dgViewAppointments.RowTemplate.Height = 24;
            this.dgViewAppointments.Size = new System.Drawing.Size(1041, 411);
            this.dgViewAppointments.TabIndex = 1;
            this.dgViewAppointments.SelectionChanged += new System.EventHandler(this.dgViewAppointments_SelectionChanged);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.SandyBrown;
            this.btnUpdate.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(1643, 791);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(135, 70);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkCyan;
            this.btnCancel.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCancel.Location = new System.Drawing.Point(1631, 12);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(147, 70);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblDetails
            // 
            this.lblDetails.AutoSize = true;
            this.lblDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblDetails.Font = new System.Drawing.Font("Bahnschrift", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetails.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.lblDetails.Location = new System.Drawing.Point(106, 4);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(489, 60);
            this.lblDetails.TabIndex = 4;
            this.lblDetails.Text = "Appointment Details:";
            // 
            // lblDetailsl
            // 
            this.lblDetailsl.AutoSize = true;
            this.lblDetailsl.BackColor = System.Drawing.Color.Transparent;
            this.lblDetailsl.Font = new System.Drawing.Font("Bahnschrift Condensed", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailsl.Location = new System.Drawing.Point(16, 100);
            this.lblDetailsl.Name = "lblDetailsl";
            this.lblDetailsl.Size = new System.Drawing.Size(174, 41);
            this.lblDetailsl.TabIndex = 4;
            this.lblDetailsl.Text = "Client Details:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(418, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 36);
            this.label2.TabIndex = 4;
            this.label2.Text = "Date:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(17, 153);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(75, 36);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(418, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 36);
            this.label4.TabIndex = 4;
            this.label4.Text = "Time:";
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.BackColor = System.Drawing.Color.Transparent;
            this.lblSurname.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurname.Location = new System.Drawing.Point(17, 193);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(109, 36);
            this.lblSurname.TabIndex = 4;
            this.lblSurname.Text = "Surname:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(17, 367);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 36);
            this.label6.TabIndex = 4;
            this.label6.Text = "Allergies:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(17, 407);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(209, 36);
            this.label7.TabIndex = 4;
            this.label7.Text = "Emergency contact:";
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter.Font = new System.Drawing.Font("Bahnschrift Condensed", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilter.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.lblFilter.Location = new System.Drawing.Point(8, 9);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(120, 60);
            this.lblFilter.TabIndex = 4;
            this.lblFilter.Text = "Filter:";
            // 
            // lblTreatment
            // 
            this.lblTreatment.AutoSize = true;
            this.lblTreatment.BackColor = System.Drawing.Color.Transparent;
            this.lblTreatment.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTreatment.Location = new System.Drawing.Point(10, 78);
            this.lblTreatment.Name = "lblTreatment";
            this.lblTreatment.Size = new System.Drawing.Size(122, 36);
            this.lblTreatment.TabIndex = 4;
            this.lblTreatment.Text = "Treatment:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(17, 233);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 36);
            this.label10.TabIndex = 4;
            this.label10.Text = "Cell:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(17, 277);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(75, 36);
            this.label11.TabIndex = 4;
            this.label11.Text = "Email:";
            // 
            // lblFilterClient
            // 
            this.lblFilterClient.AutoSize = true;
            this.lblFilterClient.BackColor = System.Drawing.Color.Transparent;
            this.lblFilterClient.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterClient.Location = new System.Drawing.Point(10, 129);
            this.lblFilterClient.Name = "lblFilterClient";
            this.lblFilterClient.Size = new System.Drawing.Size(79, 36);
            this.lblFilterClient.TabIndex = 4;
            this.lblFilterClient.Text = "Client:";
            // 
            // pnlAppointment
            // 
            this.pnlAppointment.BackColor = System.Drawing.Color.Transparent;
            this.pnlAppointment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlAppointment.Controls.Add(this.cmTime);
            this.pnlAppointment.Controls.Add(this.dateTimePick);
            this.pnlAppointment.Controls.Add(this.txtReferal);
            this.pnlAppointment.Controls.Add(this.txtEmergengyContact);
            this.pnlAppointment.Controls.Add(this.txtAllergies);
            this.pnlAppointment.Controls.Add(this.txtEmail);
            this.pnlAppointment.Controls.Add(this.txtTreatment);
            this.pnlAppointment.Controls.Add(this.txtTotal);
            this.pnlAppointment.Controls.Add(this.txtPaid);
            this.pnlAppointment.Controls.Add(this.txtStatus);
            this.pnlAppointment.Controls.Add(this.txtDate);
            this.pnlAppointment.Controls.Add(this.txtTime);
            this.pnlAppointment.Controls.Add(this.txtCell);
            this.pnlAppointment.Controls.Add(this.txtSurname);
            this.pnlAppointment.Controls.Add(this.txtName);
            this.pnlAppointment.Controls.Add(this.lblTotal);
            this.pnlAppointment.Controls.Add(this.label2);
            this.pnlAppointment.Controls.Add(this.label16);
            this.pnlAppointment.Controls.Add(this.label15);
            this.pnlAppointment.Controls.Add(this.lblReferal);
            this.pnlAppointment.Controls.Add(this.label7);
            this.pnlAppointment.Controls.Add(this.label6);
            this.pnlAppointment.Controls.Add(this.label13);
            this.pnlAppointment.Controls.Add(this.label4);
            this.pnlAppointment.Controls.Add(this.label11);
            this.pnlAppointment.Controls.Add(this.lblSurname);
            this.pnlAppointment.Controls.Add(this.label10);
            this.pnlAppointment.Controls.Add(this.lblName);
            this.pnlAppointment.Controls.Add(this.lblDetailsl);
            this.pnlAppointment.Controls.Add(this.lblDetails);
            this.pnlAppointment.Location = new System.Drawing.Point(1070, 212);
            this.pnlAppointment.Name = "pnlAppointment";
            this.pnlAppointment.Size = new System.Drawing.Size(708, 573);
            this.pnlAppointment.TabIndex = 5;
            // 
            // cmTime
            // 
            this.cmTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmTime.FormattingEnabled = true;
            this.cmTime.Items.AddRange(new object[] {
            "8:00",
            "9:00",
            "10:00",
            "11:00",
            "12:00",
            "14:00",
            "15:00",
            "16:00"});
            this.cmTime.Location = new System.Drawing.Point(532, 196);
            this.cmTime.Name = "cmTime";
            this.cmTime.Size = new System.Drawing.Size(153, 37);
            this.cmTime.TabIndex = 8;
            // 
            // dateTimePick
            // 
            this.dateTimePick.Location = new System.Drawing.Point(424, 120);
            this.dateTimePick.Name = "dateTimePick";
            this.dateTimePick.Size = new System.Drawing.Size(261, 22);
            this.dateTimePick.TabIndex = 7;
            // 
            // txtReferal
            // 
            this.txtReferal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReferal.Location = new System.Drawing.Point(116, 458);
            this.txtReferal.Name = "txtReferal";
            this.txtReferal.Size = new System.Drawing.Size(570, 34);
            this.txtReferal.TabIndex = 6;
            // 
            // txtEmergengyContact
            // 
            this.txtEmergengyContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmergengyContact.Location = new System.Drawing.Point(232, 408);
            this.txtEmergengyContact.Name = "txtEmergengyContact";
            this.txtEmergengyContact.ReadOnly = true;
            this.txtEmergengyContact.Size = new System.Drawing.Size(454, 34);
            this.txtEmergengyContact.TabIndex = 6;
            // 
            // txtAllergies
            // 
            this.txtAllergies.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAllergies.Location = new System.Drawing.Point(135, 368);
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.ReadOnly = true;
            this.txtAllergies.Size = new System.Drawing.Size(551, 34);
            this.txtAllergies.TabIndex = 6;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(135, 277);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(277, 34);
            this.txtEmail.TabIndex = 6;
            // 
            // txtTreatment
            // 
            this.txtTreatment.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTreatment.Location = new System.Drawing.Point(424, 277);
            this.txtTreatment.Name = "txtTreatment";
            this.txtTreatment.Size = new System.Drawing.Size(262, 34);
            this.txtTreatment.TabIndex = 6;
            // 
            // txtTotal
            // 
            this.txtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(335, 517);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(125, 34);
            this.txtTotal.TabIndex = 6;
            // 
            // txtPaid
            // 
            this.txtPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaid.Location = new System.Drawing.Point(561, 518);
            this.txtPaid.Name = "txtPaid";
            this.txtPaid.ReadOnly = true;
            this.txtPaid.Size = new System.Drawing.Size(125, 34);
            this.txtPaid.TabIndex = 6;
            // 
            // txtStatus
            // 
            this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStatus.Location = new System.Drawing.Point(116, 518);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(110, 34);
            this.txtStatus.TabIndex = 6;
            // 
            // txtDate
            // 
            this.txtDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDate.Location = new System.Drawing.Point(532, 157);
            this.txtDate.Name = "txtDate";
            this.txtDate.ReadOnly = true;
            this.txtDate.Size = new System.Drawing.Size(154, 34);
            this.txtDate.TabIndex = 6;
            // 
            // txtTime
            // 
            this.txtTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTime.Location = new System.Drawing.Point(532, 197);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(154, 34);
            this.txtTime.TabIndex = 6;
            // 
            // txtCell
            // 
            this.txtCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCell.Location = new System.Drawing.Point(203, 237);
            this.txtCell.Name = "txtCell";
            this.txtCell.ReadOnly = true;
            this.txtCell.Size = new System.Drawing.Size(209, 34);
            this.txtCell.TabIndex = 6;
            // 
            // txtSurname
            // 
            this.txtSurname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSurname.Location = new System.Drawing.Point(135, 197);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.ReadOnly = true;
            this.txtSurname.Size = new System.Drawing.Size(277, 34);
            this.txtSurname.TabIndex = 6;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(135, 157);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(277, 34);
            this.txtName.TabIndex = 6;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(252, 516);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(66, 36);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "Total:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(478, 517);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(62, 36);
            this.label16.TabIndex = 4;
            this.label16.Text = "Paid:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(17, 517);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(84, 36);
            this.label15.TabIndex = 4;
            this.label15.Text = "Status:";
            // 
            // lblReferal
            // 
            this.lblReferal.AutoSize = true;
            this.lblReferal.BackColor = System.Drawing.Color.Transparent;
            this.lblReferal.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReferal.Location = new System.Drawing.Point(17, 457);
            this.lblReferal.Name = "lblReferal";
            this.lblReferal.Size = new System.Drawing.Size(93, 36);
            this.lblReferal.TabIndex = 4;
            this.lblReferal.Text = "Referal:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(418, 238);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(122, 36);
            this.label13.TabIndex = 4;
            this.label13.Text = "Treatment:";
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BackColor = System.Drawing.Color.DarkCyan;
            this.btnClearFilter.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearFilter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClearFilter.Location = new System.Drawing.Point(313, 9);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(86, 49);
            this.btnClearFilter.TabIndex = 3;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.UseVisualStyleBackColor = false;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.checkPaid);
            this.panel1.Controls.Add(this.checkComplete);
            this.panel1.Controls.Add(this.cbTreatment);
            this.panel1.Controls.Add(this.txtClientFil);
            this.panel1.Controls.Add(this.lblTreatment);
            this.panel1.Controls.Add(this.lblFilPaid);
            this.panel1.Controls.Add(this.lblFilComplete);
            this.panel1.Controls.Add(this.lblFilterClient);
            this.panel1.Controls.Add(this.lblFilter);
            this.panel1.Controls.Add(this.btnClearFilter);
            this.panel1.Controls.Add(this.calFilter);
            this.panel1.Location = new System.Drawing.Point(12, 212);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(757, 222);
            this.panel1.TabIndex = 7;
            // 
            // checkPaid
            // 
            this.checkPaid.AutoSize = true;
            this.checkPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkPaid.Location = new System.Drawing.Point(381, 193);
            this.checkPaid.Name = "checkPaid";
            this.checkPaid.Size = new System.Drawing.Size(18, 17);
            this.checkPaid.TabIndex = 7;
            this.checkPaid.UseVisualStyleBackColor = true;
            this.checkPaid.CheckedChanged += new System.EventHandler(this.checkPaid_CheckedChanged);
            // 
            // checkComplete
            // 
            this.checkComplete.AutoSize = true;
            this.checkComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkComplete.Location = new System.Drawing.Point(144, 193);
            this.checkComplete.Name = "checkComplete";
            this.checkComplete.Size = new System.Drawing.Size(18, 17);
            this.checkComplete.TabIndex = 7;
            this.checkComplete.UseVisualStyleBackColor = true;
            this.checkComplete.CheckedChanged += new System.EventHandler(this.checkComplete_CheckedChanged);
            // 
            // cbTreatment
            // 
            this.cbTreatment.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTreatment.FormattingEnabled = true;
            this.cbTreatment.Items.AddRange(new object[] {
            "Sports massage – R800 ",
            "Conditioning session – R500 ",
            "Initial consultation – R700 ",
            "Injury rehabilitation – R1500"});
            this.cbTreatment.Location = new System.Drawing.Point(138, 77);
            this.cbTreatment.Name = "cbTreatment";
            this.cbTreatment.Size = new System.Drawing.Size(261, 37);
            this.cbTreatment.TabIndex = 6;
            this.cbTreatment.SelectedIndexChanged += new System.EventHandler(this.cbTreatment_SelectedIndexChanged);
            // 
            // txtClientFil
            // 
            this.txtClientFil.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClientFil.Location = new System.Drawing.Point(138, 129);
            this.txtClientFil.Name = "txtClientFil";
            this.txtClientFil.Size = new System.Drawing.Size(261, 36);
            this.txtClientFil.TabIndex = 5;
            this.txtClientFil.TextChanged += new System.EventHandler(this.txtClientFil_TextChanged);
            // 
            // lblFilPaid
            // 
            this.lblFilPaid.AutoSize = true;
            this.lblFilPaid.BackColor = System.Drawing.Color.Transparent;
            this.lblFilPaid.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilPaid.Location = new System.Drawing.Point(307, 180);
            this.lblFilPaid.Name = "lblFilPaid";
            this.lblFilPaid.Size = new System.Drawing.Size(62, 36);
            this.lblFilPaid.TabIndex = 4;
            this.lblFilPaid.Text = "Paid:";
            // 
            // lblFilComplete
            // 
            this.lblFilComplete.AutoSize = true;
            this.lblFilComplete.BackColor = System.Drawing.Color.Transparent;
            this.lblFilComplete.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilComplete.Location = new System.Drawing.Point(12, 180);
            this.lblFilComplete.Name = "lblFilComplete";
            this.lblFilComplete.Size = new System.Drawing.Size(126, 36);
            this.lblFilComplete.TabIndex = 4;
            this.lblFilComplete.Text = "Completed:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::BurnsBeachPhysioAdmin.Properties.Resources.Logo_Transperent;
            this.pictureBox1.Location = new System.Drawing.Point(0, -37);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1799, 303);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // lblAppoint
            // 
            this.lblAppoint.AutoSize = true;
            this.lblAppoint.BackColor = System.Drawing.Color.Transparent;
            this.lblAppoint.Font = new System.Drawing.Font("Bahnschrift", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppoint.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.lblAppoint.Location = new System.Drawing.Point(2, 9);
            this.lblAppoint.Name = "lblAppoint";
            this.lblAppoint.Size = new System.Drawing.Size(346, 60);
            this.lblAppoint.TabIndex = 9;
            this.lblAppoint.Text = "Appointments:";
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.SandyBrown;
            this.btnPay.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPay.Location = new System.Drawing.Point(1502, 791);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(135, 70);
            this.btnPay.TabIndex = 3;
            this.btnPay.Text = "Receive Payment";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.BackColor = System.Drawing.Color.SandyBrown;
            this.btnComplete.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComplete.Location = new System.Drawing.Point(1361, 791);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(135, 70);
            this.btnComplete.TabIndex = 3;
            this.btnComplete.Text = "Complete Appointment";
            this.btnComplete.UseVisualStyleBackColor = false;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // btnInvoice
            // 
            this.btnInvoice.BackColor = System.Drawing.Color.SandyBrown;
            this.btnInvoice.Enabled = false;
            this.btnInvoice.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInvoice.Location = new System.Drawing.Point(1216, 791);
            this.btnInvoice.Name = "btnInvoice";
            this.btnInvoice.Size = new System.Drawing.Size(135, 70);
            this.btnInvoice.TabIndex = 3;
            this.btnInvoice.Text = "Invoice";
            this.btnInvoice.UseVisualStyleBackColor = false;
            this.btnInvoice.Click += new System.EventHandler(this.btnInvoice_Click);
            // 
            // btnCancelApp
            // 
            this.btnCancelApp.BackColor = System.Drawing.Color.SandyBrown;
            this.btnCancelApp.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelApp.Location = new System.Drawing.Point(1075, 791);
            this.btnCancelApp.Name = "btnCancelApp";
            this.btnCancelApp.Size = new System.Drawing.Size(135, 70);
            this.btnCancelApp.TabIndex = 3;
            this.btnCancelApp.Text = "Cancel Appointment";
            this.btnCancelApp.UseVisualStyleBackColor = false;
            this.btnCancelApp.Click += new System.EventHandler(this.btnCancelApp_Click);
            // 
            // frmAppointments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Azure;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1790, 873);
            this.Controls.Add(this.lblAppoint);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlAppointment);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCancelApp);
            this.Controls.Add(this.btnComplete);
            this.Controls.Add(this.btnInvoice);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.dgViewAppointments);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.Name = "frmAppointments";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Appointments";
            this.Load += new System.EventHandler(this.frmAppointments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgViewAppointments)).EndInit();
            this.pnlAppointment.ResumeLayout(false);
            this.pnlAppointment.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MonthCalendar calFilter;
        private System.Windows.Forms.DataGridView dgViewAppointments;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblDetailsl;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblTreatment;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblFilterClient;
        private System.Windows.Forms.Panel pnlAppointment;
        private System.Windows.Forms.Label lblReferal;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtEmergengyContact;
        private System.Windows.Forms.TextBox txtAllergies;
        private System.Windows.Forms.TextBox txtCell;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cbTreatment;
        private System.Windows.Forms.TextBox txtClientFil;
        private System.Windows.Forms.TextBox txtTreatment;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.TextBox txtReferal;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppoint;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.TextBox txtPaid;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ComboBox cmTime;
        private System.Windows.Forms.DateTimePicker dateTimePick;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.CheckBox checkPaid;
        private System.Windows.Forms.CheckBox checkComplete;
        private System.Windows.Forms.Label lblFilPaid;
        private System.Windows.Forms.Label lblFilComplete;
        private System.Windows.Forms.Button btnInvoice;
        private System.Windows.Forms.Button btnCancelApp;
    }
}
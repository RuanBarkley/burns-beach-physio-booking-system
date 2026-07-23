namespace BurnsBeachPhysioAdmin
{
    partial class frmNewAppointment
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
            this.calSelectDate = new System.Windows.Forms.MonthCalendar();
            this.cmbTimeSlot = new System.Windows.Forms.ComboBox();
            this.dgViewClients = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblNewApp = new System.Windows.Forms.Label();
            this.lblDetailsl = new System.Windows.Forms.Label();
            this.txtDocName = new System.Windows.Forms.TextBox();
            this.lblCient = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblTreat = new System.Windows.Forms.Label();
            this.cmbTreatment = new System.Windows.Forms.ComboBox();
            this.pnlTreatDetails = new System.Windows.Forms.Panel();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlReferral = new System.Windows.Forms.Panel();
            this.lblDocPrcNum = new System.Windows.Forms.Label();
            this.lblDoc = new System.Windows.Forms.Label();
            this.txtDocPracNr = new System.Windows.Forms.TextBox();
            this.cbRefDoc = new System.Windows.Forms.CheckBox();
            this.lblRefDocCheck = new System.Windows.Forms.Label();
            this.txtClientSur = new System.Windows.Forms.TextBox();
            this.txtClientName = new System.Windows.Forms.TextBox();
            this.lblSurname = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDisClUserName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDisplaySlot = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlTreatDetails.SuspendLayout();
            this.pnlReferral.SuspendLayout();
            this.SuspendLayout();
            // 
            // calSelectDate
            // 
            this.calSelectDate.Location = new System.Drawing.Point(352, 533);
            this.calSelectDate.Name = "calSelectDate";
            this.calSelectDate.TabIndex = 0;
            this.calSelectDate.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.calSelectDate_DateChanged);
            // 
            // cmbTimeSlot
            // 
            this.cmbTimeSlot.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTimeSlot.FormattingEnabled = true;
            this.cmbTimeSlot.Items.AddRange(new object[] {
            "8:00",
            "9:00",
            "10:00",
            "11:00",
            "12:00",
            "14:00",
            "15:00",
            "16:00"});
            this.cmbTimeSlot.Location = new System.Drawing.Point(19, 629);
            this.cmbTimeSlot.Name = "cmbTimeSlot";
            this.cmbTimeSlot.Size = new System.Drawing.Size(140, 36);
            this.cmbTimeSlot.TabIndex = 1;
            this.cmbTimeSlot.SelectedIndexChanged += new System.EventHandler(this.cmbTimeSlot_SelectedIndexChanged);
            // 
            // dgViewClients
            // 
            this.dgViewClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgViewClients.Location = new System.Drawing.Point(19, 303);
            this.dgViewClients.Name = "dgViewClients";
            this.dgViewClients.RowHeadersWidth = 51;
            this.dgViewClients.RowTemplate.Height = 24;
            this.dgViewClients.Size = new System.Drawing.Size(645, 222);
            this.dgViewClients.TabIndex = 2;
            this.dgViewClients.SelectionChanged += new System.EventHandler(this.dgViewClients_SelectionChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::BurnsBeachPhysioAdmin.Properties.Resources.Logo_Transperent;
            this.pictureBox1.Location = new System.Drawing.Point(-2, -22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1244, 250);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // lblNewApp
            // 
            this.lblNewApp.AutoSize = true;
            this.lblNewApp.BackColor = System.Drawing.Color.Transparent;
            this.lblNewApp.Font = new System.Drawing.Font("Bahnschrift", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewApp.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.lblNewApp.Location = new System.Drawing.Point(2, 181);
            this.lblNewApp.Name = "lblNewApp";
            this.lblNewApp.Size = new System.Drawing.Size(433, 60);
            this.lblNewApp.TabIndex = 11;
            this.lblNewApp.Text = "New Appointment:";
            // 
            // lblDetailsl
            // 
            this.lblDetailsl.AutoSize = true;
            this.lblDetailsl.BackColor = System.Drawing.Color.Transparent;
            this.lblDetailsl.Font = new System.Drawing.Font("Bahnschrift Condensed", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailsl.Location = new System.Drawing.Point(12, 256);
            this.lblDetailsl.Name = "lblDetailsl";
            this.lblDetailsl.Size = new System.Drawing.Size(176, 41);
            this.lblDetailsl.TabIndex = 14;
            this.lblDetailsl.Text = "Client Search:";
            // 
            // txtDocName
            // 
            this.txtDocName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocName.Location = new System.Drawing.Point(229, 11);
            this.txtDocName.Name = "txtDocName";
            this.txtDocName.Size = new System.Drawing.Size(276, 34);
            this.txtDocName.TabIndex = 12;
            // 
            // lblCient
            // 
            this.lblCient.AutoSize = true;
            this.lblCient.BackColor = System.Drawing.Color.Transparent;
            this.lblCient.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCient.Location = new System.Drawing.Point(17, 14);
            this.lblCient.Name = "lblCient";
            this.lblCient.Size = new System.Drawing.Size(79, 36);
            this.lblCient.TabIndex = 13;
            this.lblCient.Text = "Client:";
            // 
            // txtFilter
            // 
            this.txtFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilter.Location = new System.Drawing.Point(329, 263);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(335, 34);
            this.txtFilter.TabIndex = 12;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.Location = new System.Drawing.Point(13, 590);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(112, 36);
            this.lblTime.TabIndex = 13;
            this.lblTime.Text = "Time Slot:";
            // 
            // lblTreat
            // 
            this.lblTreat.AutoSize = true;
            this.lblTreat.BackColor = System.Drawing.Color.Transparent;
            this.lblTreat.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTreat.Location = new System.Drawing.Point(17, 136);
            this.lblTreat.Name = "lblTreat";
            this.lblTreat.Size = new System.Drawing.Size(122, 36);
            this.lblTreat.TabIndex = 13;
            this.lblTreat.Text = "Treatment:";
            // 
            // cmbTreatment
            // 
            this.cmbTreatment.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTreatment.FormattingEnabled = true;
            this.cmbTreatment.Items.AddRange(new object[] {
            "Sports massage – R800 ",
            "Conditioning session – R500 ",
            "Initial consultation – R700 ",
            "Injury rehabilitation – R1500"});
            this.cmbTreatment.Location = new System.Drawing.Point(150, 136);
            this.cmbTreatment.Name = "cmbTreatment";
            this.cmbTreatment.Size = new System.Drawing.Size(378, 36);
            this.cmbTreatment.TabIndex = 1;
            this.cmbTreatment.SelectedIndexChanged += new System.EventHandler(this.cmbTreatment_SelectedIndexChanged);
            // 
            // pnlTreatDetails
            // 
            this.pnlTreatDetails.Controls.Add(this.btnCreate);
            this.pnlTreatDetails.Controls.Add(this.btnCancel);
            this.pnlTreatDetails.Controls.Add(this.pnlReferral);
            this.pnlTreatDetails.Controls.Add(this.cbRefDoc);
            this.pnlTreatDetails.Controls.Add(this.lblRefDocCheck);
            this.pnlTreatDetails.Controls.Add(this.txtClientSur);
            this.pnlTreatDetails.Controls.Add(this.txtClientName);
            this.pnlTreatDetails.Controls.Add(this.lblSurname);
            this.pnlTreatDetails.Controls.Add(this.lblTreat);
            this.pnlTreatDetails.Controls.Add(this.lblName);
            this.pnlTreatDetails.Controls.Add(this.lblDisClUserName);
            this.pnlTreatDetails.Controls.Add(this.lblCient);
            this.pnlTreatDetails.Controls.Add(this.cmbTreatment);
            this.pnlTreatDetails.Location = new System.Drawing.Point(676, 256);
            this.pnlTreatDetails.Name = "pnlTreatDetails";
            this.pnlTreatDetails.Size = new System.Drawing.Size(566, 484);
            this.pnlTreatDetails.TabIndex = 15;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.SandyBrown;
            this.btnCreate.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.Location = new System.Drawing.Point(418, 401);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(135, 70);
            this.btnCreate.TabIndex = 17;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkCyan;
            this.btnCancel.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCancel.Location = new System.Drawing.Point(23, 401);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(147, 70);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pnlReferral
            // 
            this.pnlReferral.Controls.Add(this.lblDocPrcNum);
            this.pnlReferral.Controls.Add(this.lblDoc);
            this.pnlReferral.Controls.Add(this.txtDocPracNr);
            this.pnlReferral.Controls.Add(this.txtDocName);
            this.pnlReferral.Location = new System.Drawing.Point(23, 236);
            this.pnlReferral.Name = "pnlReferral";
            this.pnlReferral.Size = new System.Drawing.Size(521, 100);
            this.pnlReferral.TabIndex = 15;
            // 
            // lblDocPrcNum
            // 
            this.lblDocPrcNum.AutoSize = true;
            this.lblDocPrcNum.BackColor = System.Drawing.Color.Transparent;
            this.lblDocPrcNum.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDocPrcNum.Location = new System.Drawing.Point(17, 54);
            this.lblDocPrcNum.Name = "lblDocPrcNum";
            this.lblDocPrcNum.Size = new System.Drawing.Size(182, 36);
            this.lblDocPrcNum.TabIndex = 13;
            this.lblDocPrcNum.Text = "Practice Number:";
            // 
            // lblDoc
            // 
            this.lblDoc.AutoSize = true;
            this.lblDoc.BackColor = System.Drawing.Color.Transparent;
            this.lblDoc.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoc.Location = new System.Drawing.Point(17, 7);
            this.lblDoc.Name = "lblDoc";
            this.lblDoc.Size = new System.Drawing.Size(178, 36);
            this.lblDoc.TabIndex = 13;
            this.lblDoc.Text = "Doctor Surname:";
            // 
            // txtDocPracNr
            // 
            this.txtDocPracNr.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocPracNr.Location = new System.Drawing.Point(229, 56);
            this.txtDocPracNr.MaxLength = 10;
            this.txtDocPracNr.Name = "txtDocPracNr";
            this.txtDocPracNr.Size = new System.Drawing.Size(276, 34);
            this.txtDocPracNr.TabIndex = 12;
            // 
            // cbRefDoc
            // 
            this.cbRefDoc.AutoSize = true;
            this.cbRefDoc.Location = new System.Drawing.Point(510, 208);
            this.cbRefDoc.Name = "cbRefDoc";
            this.cbRefDoc.Size = new System.Drawing.Size(18, 17);
            this.cbRefDoc.TabIndex = 14;
            this.cbRefDoc.UseVisualStyleBackColor = true;
            this.cbRefDoc.CheckedChanged += new System.EventHandler(this.cbRefDoc_CheckedChanged);
            // 
            // lblRefDocCheck
            // 
            this.lblRefDocCheck.AutoSize = true;
            this.lblRefDocCheck.BackColor = System.Drawing.Color.Transparent;
            this.lblRefDocCheck.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRefDocCheck.Location = new System.Drawing.Point(246, 192);
            this.lblRefDocCheck.Name = "lblRefDocCheck";
            this.lblRefDocCheck.Size = new System.Drawing.Size(179, 36);
            this.lblRefDocCheck.TabIndex = 13;
            this.lblRefDocCheck.Text = "Reffering doctor:";
            // 
            // txtClientSur
            // 
            this.txtClientSur.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClientSur.Location = new System.Drawing.Point(150, 96);
            this.txtClientSur.Name = "txtClientSur";
            this.txtClientSur.ReadOnly = true;
            this.txtClientSur.Size = new System.Drawing.Size(378, 34);
            this.txtClientSur.TabIndex = 12;
            // 
            // txtClientName
            // 
            this.txtClientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClientName.Location = new System.Drawing.Point(150, 55);
            this.txtClientName.Name = "txtClientName";
            this.txtClientName.ReadOnly = true;
            this.txtClientName.Size = new System.Drawing.Size(378, 34);
            this.txtClientName.TabIndex = 12;
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.BackColor = System.Drawing.Color.Transparent;
            this.lblSurname.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurname.Location = new System.Drawing.Point(17, 92);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(109, 36);
            this.lblSurname.TabIndex = 13;
            this.lblSurname.Text = "Surname:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(17, 51);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(75, 36);
            this.lblName.TabIndex = 13;
            this.lblName.Text = "Name:";
            // 
            // lblDisClUserName
            // 
            this.lblDisClUserName.AutoSize = true;
            this.lblDisClUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblDisClUserName.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisClUserName.Location = new System.Drawing.Point(279, 14);
            this.lblDisClUserName.Name = "lblDisClUserName";
            this.lblDisClUserName.Size = new System.Drawing.Size(74, 36);
            this.lblDisClUserName.TabIndex = 13;
            this.lblDisClUserName.Text = "Client";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 541);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 36);
            this.label1.TabIndex = 13;
            this.label1.Text = "Appointment Date and Time:";
            // 
            // lblDisplaySlot
            // 
            this.lblDisplaySlot.AutoSize = true;
            this.lblDisplaySlot.BackColor = System.Drawing.Color.Transparent;
            this.lblDisplaySlot.Font = new System.Drawing.Font("Bahnschrift Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplaySlot.Location = new System.Drawing.Point(21, 674);
            this.lblDisplaySlot.Name = "lblDisplaySlot";
            this.lblDisplaySlot.Size = new System.Drawing.Size(0, 29);
            this.lblDisplaySlot.TabIndex = 13;
            // 
            // frmNewAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(1256, 754);
            this.Controls.Add(this.pnlTreatDetails);
            this.Controls.Add(this.lblNewApp);
            this.Controls.Add(this.lblDetailsl);
            this.Controls.Add(this.cmbTimeSlot);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.lblDisplaySlot);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.calSelectDate);
            this.Controls.Add(this.dgViewClients);
            this.Controls.Add(this.pictureBox1);
            this.Name = "frmNewAppointment";
            this.Text = "frmNewAppointment";
            this.Load += new System.EventHandler(this.frmNewAppointment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgViewClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlTreatDetails.ResumeLayout(false);
            this.pnlTreatDetails.PerformLayout();
            this.pnlReferral.ResumeLayout(false);
            this.pnlReferral.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MonthCalendar calSelectDate;
        private System.Windows.Forms.ComboBox cmbTimeSlot;
        private System.Windows.Forms.DataGridView dgViewClients;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblNewApp;
        private System.Windows.Forms.Label lblDetailsl;
        private System.Windows.Forms.TextBox txtDocName;
        private System.Windows.Forms.Label lblCient;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblTreat;
        private System.Windows.Forms.ComboBox cmbTreatment;
        private System.Windows.Forms.Panel pnlTreatDetails;
        private System.Windows.Forms.CheckBox cbRefDoc;
        private System.Windows.Forms.Label lblRefDocCheck;
        private System.Windows.Forms.Label lblDoc;
        private System.Windows.Forms.Label lblDocPrcNum;
        private System.Windows.Forms.TextBox txtDocPracNr;
        private System.Windows.Forms.Panel pnlReferral;
        private System.Windows.Forms.Label lblDisClUserName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtClientSur;
        private System.Windows.Forms.TextBox txtClientName;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDisplaySlot;
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BurnsBeachPhysioAdmin
{
    public partial class frmDashBoard : Form
    {
        public frmDashBoard()
        {
            InitializeComponent();
        }

        private void registerNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //only allow one instance of frmRegisterClient to be open at a time
            foreach (Form form in this.MdiChildren)
            {
                if (form is frmRegisterClient)
                {
                    form.BringToFront();
                    return; // Exit if the form is already open
                }
            }

            frmRegisterClient registerClient = new frmRegisterClient();
            registerClient.MdiParent = this;
            registerClient.Show();
        }

        private void viewAppointmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //only allow one instance of frmAppointments to be open at a time
            foreach (Form form in this.MdiChildren)
            {
                if (form is frmAppointments)
                {
                    form.BringToFront();
                    return; // Exit if the form is already open
                }
            }

            frmAppointments appointments = new frmAppointments();
            appointments.MdiParent = this;
            appointments.Show();
        }

        private void createNewAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //only allow one instance of frmNewAppointment to be open at a time

            foreach (Form form in this.MdiChildren)
            {
                if (form is frmNewAppointment)
                {
                    form.BringToFront();
                    return; // Exit if the form is already open
                }
            }

            frmNewAppointment newAppointment = new frmNewAppointment();
            newAppointment.MdiParent = this;
            newAppointment.Show();


        }
    }
}

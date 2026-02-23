using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_Faculty
{
    public partial class Form_ManageAttendance : Form
    {
        public Form_ManageAttendance()
        {
            InitializeComponent();
        }

        private void label_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_ManageAttendance_Load(object sender, EventArgs e)
        {
            this.BringToFront();
        }

        private void label_close_MouseEnter( object sender, EventArgs e )
        {
            labelClose.Visible = true;
        }

        private void label_close_MouseLeave( object sender, EventArgs e )
        {
            labelClose.Visible = false;
        }
    }
}

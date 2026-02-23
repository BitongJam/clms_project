using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_Faculty_System.MyClasses;

namespace clms_Faculty_System
{
	public partial class Form_studentlist : Form
	{
		public Form_studentlist()
		{
			InitializeComponent();
		}

		private void button_AddStudent_Click(object sender, EventArgs e)
		{
			/*Form_CustomMessageBoxAddStudent msg = new Form_CustomMessageBoxAddStudent();
			msg.Show();
			this.Enabled = false;*/

			//new form_main().Hide();
			//new form_main().

			new Form_AddStudents().Show();
			new form_main().MainForm_Enable(false);

		}

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

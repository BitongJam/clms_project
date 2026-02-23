using clms_Faculty.MyClasses;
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
	public partial class Form_ClassAttendance : Form
	{
		
		public Form_ClassAttendance()
		{
			InitializeComponent();
		}

		private void button_Close_Click(object sender, EventArgs e)
		{
			this.Close();
		}


        private void label_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_ClassAttendance_Load(object sender, EventArgs e)
        {
			timer_refresh.Start();
			//Load Student Attendance
			string courseCode = Form_main.subjectCode;
			dataGridView_studentAttendance.DataSource = new MyClasses.dbclass_faculty().displayStudentAttendance(courseCode);
        }

        private void button_manageAttendace_Click(object sender, EventArgs e)
        {
			new formbackground().background(new Form_ManageAttendance());
		}

        private void timer_refresh_Tick(object sender, EventArgs e)
        {
			if(textBox_search.Lines.Length == 0)
            {
				//Load Student Attendance
				string courseCode = Form_main.subjectCode;
				dataGridView_studentAttendance.DataSource = new MyClasses.dbclass_faculty().displayStudentAttendance(courseCode);
			}
			
		}

        private void labelCloseMouseEnter( object sender, EventArgs e )
        {
			labelBack.Visible = true;
        }

        private void labelCloseMouseLeave( object sender, EventArgs e )
        {
			labelBack.Visible = false;
        }
    }
}


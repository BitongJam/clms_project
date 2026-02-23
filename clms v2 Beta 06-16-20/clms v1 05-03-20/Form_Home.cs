using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20
{
	public partial class Form_Home : Form
	{
		public Form_Home()
		{
			InitializeComponent();
		}

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    this.Hide();
        //}

        private void Form_Home_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData() {
            string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
            //Load Display Current Schedules              
            dataGridView_schedules.DataSource = new MyClass.dbClass_admin().displayCurrentClassSchedules();


            //Load Display Todays Attendance Logs
            //dataGridView_attendance.DataSource = new MyClass.dbClass_admin().displayTodaysAttendanceLogs(currentDate);


            //Count Total No of Active Schedules
            label_totalNoSchedule.Text = new MyClass.dbClass_admin().returnCountCurrentActiveSchedules();

            //Start ticktimer for clock and date
            timer_clockAndDate.Start();

            //Load Number of Students
            label_totalNumberFaculty.Text = new MyClass.dbClass_admin().returnCountFaculty();

        }

        private void timer_clockAndDate_Tick(object sender, EventArgs e)
        {
            //Running clock and Date
            string strClock = DateTime.Now.ToString("hh:mm:ss tt");
            string strDate = DateTime.Today.ToString("dddd, MMMM dd, yyyy");

            label_time.Text = strClock;
            label_date.Text = strDate;


            //Load Data
            LoadData();
        }
    }
}

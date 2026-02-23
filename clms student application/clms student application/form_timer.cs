using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_student_application
{
	public partial class form_timer : Form
	{
		string module = form_screenlock.module; //Module Mode if it is a class or meeting
		string courseCode = form_screenlock.CourseC;
		string IdNumber = form_screenlock.idNumber;
		string name = form_screenlock.studentName;

		public form_timer()
		{
			InitializeComponent();
		}
		private void form_timer_Load(object sender, EventArgs e)
		{

			//Timer
			timer1.Start();

			//id 
			label_idNumber.Text = IdNumber;
			
		}
		private void button_logout_Click(object sender, EventArgs e)
		{
			form_screenlock screenlock = new form_screenlock();
			
			if(MessageBox.Show("Do you want to logout?","Message",MessageBoxButtons.YesNo)==DialogResult.Yes)
			{
				//log the logout
				if (IdNumber == null) { IdNumber = ""; }
				string workstationName = form_screenlock.workstation;
				string computerLabName = form_screenlock.computerLab;
				string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
				string currentTime = DateTime.Now.ToString("HH:mm:ss");
				new dbclass_student().logWorkstation(workstationName,computerLabName,currentDate,currentTime,courseCode,IdNumber,name,"logout");

				//Show form screenlock
				screenlock.Show();
				this.Dispose();
			}
		}

		private void button_Hide_Click(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Minimized;
		}
        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (module == "class"){
                string timeB = new dbclass_student().returnEndTimeOfThisCourse(courseCode).ToString("HH:mm:ss");
                string timeA = DateTime.Now.ToString("HH:mm:ss");
                //	TimeSpan leftTime = DateTime.Parse(timeB).Subtract(DateTime.Parse(timeA));
                Console.WriteLine("time B=" + timeB + " timeA=" + timeA);
                //if (leftTime.TotalSeconds < 0)
                //{
                //	label_timer.Text = "00:00:00";
                //	Refresh();
                //	timer1.Stop();
                //}
                //else { 

                //}
                TimeSpan duration = DateTime.Parse(timeB).Subtract(DateTime.Parse(timeA));
                TimeSpan dur = DateTime.Parse("00:00:20").Subtract(DateTime.Parse("00:00:30"));
                TimeSpan countDown = TimeSpan.FromSeconds(10);
                countDown = duration.Subtract(TimeSpan.FromSeconds(1));

                label_timer.Text = countDown.ToString(@"hh\:mm\:ss");

                if (label_timer.Text == "00:00:00"){
                    timer1.Enabled = false;
                    MessageBox.Show("Timer Stop","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    
                    this.Hide();
                    new form_screenlock().Show();
                }else if (label_timer.Text == "00:15:00"){
                    MessageBox.Show("15 mins Left. save your work", "Time", MessageBoxButtons.OK, MessageBoxIcon.Warning);                   
                }else if (label_timer.Text == "00:05:00"){
                    MessageBox.Show("5 mins Left. save your work", "Time", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }else if (label_timer.Text == "00:00:30"){
                    MessageBox.Show("30 sec Left. save your work", "Time", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                
            }
            else if (module == "meeting"){
                label_timer.Text = "Meeting";
            }

            string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
         
            //this will check if the professor is logout already
            bool logout = new dbclass_student().checkIfTheProfessorLogout(courseCode, currentDate, "logout");
            if (logout == true)
            {

                //timer stop
                timer1.Stop();

                //log the logout
                if (IdNumber == null) { IdNumber = ""; }
                string workstationName = form_screenlock.workstation;
                string computerLabName = form_screenlock.computerLab;
                currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string currentTime = DateTime.Now.ToString("HH:mm:ss");
                new dbclass_student().logWorkstation(workstationName, computerLabName, currentDate, currentTime, courseCode, IdNumber, name, "logout");


                MessageBox.Show("Professor Already Logout", "Logout");
                this.Dispose();
                new form_screenlock().Show();


            }
            
        }


        private void form_timer_FormClosing(object sender, FormClosingEventArgs e)
        {

            form_screenlock screenlock = new form_screenlock();

            if (MessageBox.Show("Do you want to logout?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                //log the logout
                if (IdNumber == null) { IdNumber = ""; }
                string workstationName = form_screenlock.workstation;
                string computerLabName = form_screenlock.computerLab;
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string currentTime = DateTime.Now.ToString("HH:mm:ss");
                new dbclass_student().logWorkstation(workstationName, computerLabName, currentDate, currentTime, courseCode, IdNumber, name, "logout");

                //Show form screenlock
                screenlock.Show();
                this.Dispose();
            }
            else {
                e.Cancel=true;
            }
        }
    }
}

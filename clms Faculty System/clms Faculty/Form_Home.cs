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
	public partial class Form_Home : Form
	{
        
        
		public Form_Home()
		{
			InitializeComponent();
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_Home_Load(object sender, EventArgs e)
        {
            string courseCode = Form_Screenlock.subjectCode;
            Console.WriteLine(courseCode);
            //Total Number of students based on Course Code
            label_totalNumberOfStudents.Text = new MyClasses.dbclass_faculty().returnTotalNumberOfStudents(courseCode).ToString();
            Console.WriteLine(label_totalNumberOfStudents.Text);
            //start tick timer_clock for current date and running clock
            timer_clock.Start();
        }

        private void timer_clock_Tick(object sender, EventArgs e)
        {
            string strClock = DateTime.Now.ToString("hh:mm:ss tt");
            string strDate = DateTime.Today.ToString("dddd, MMMM dd, yyyy");

            label_clock.Text = strClock;
            label_date.Text = strDate;
        }
    }
}

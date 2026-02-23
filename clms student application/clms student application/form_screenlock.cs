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
    public partial class form_screenlock : Form
    {
        //Dummy MAc Address
        string dummyMacAddress = Program.macAddress;
        public static string idNumber;
        public static string CourseC;
        public static string module;
        public static string workstation;
        public static string computerLab;
        public static string studentName;
        public form_screenlock()
        {
            InitializeComponent();
            //screenlock();
        }
       
        #region screenlock dangerous method
        private void screenlock()
        {
            this.BringToFront();
            this.TopMost = true;
            this.WindowState = FormWindowState.Maximized;
            this.FormClosing += new FormClosingEventHandler(closingWindow);
        }

        private void closingWindow(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }
        #endregion

        private void form_screenlock_Load(object sender, EventArgs e)
        {
            workstation = new dbclass_student().returnUnitPcName(dummyMacAddress);
            computerLab = new dbclass_student().returnUnitLabName(dummyMacAddress);
            label_compLabNumber.Text = computerLab;
            label_pcNumber.Text = "PC-" + workstation;

            timerCheckSLStatus.Start();

        }

        private void button_login_Click(object sender, EventArgs e)
        {
            //string idnumber = textBox_idnumber.Text;

            //if(idnumber == "398443")
            //{
            //	form_timer studenttimer = new form_timer();
            //	studenttimer.Show();
            //	this.Hide();
            //}else
            //{
            //	MessageBox.Show("Student not existed or not enrolled in this class");
            //}



            //TEST METHOD
            string idnum = textBox_idnumber.Text;
            string pcNumber = new dbclass_student().returnUnitPcName(dummyMacAddress);
            studentName = new dbclass_student().returnStudentName(idnum);
            string labNumber = label_compLabNumber.Text;
            string currentTime = DateTime.Now.ToString("HH:mm:ss");
            string currentDate = DateTime.Now.ToString("yyyy-MM-dd");

            //check if exist then return courseCode
            string courseCode = new dbclass_student().checkScheduledAndReturnCourseCode(idnum, labNumber, currentTime, currentDate);
            bool studentLogin = false;

            if (courseCode != string.Empty)
            {
                //On TEST: check if the professor already login
                bool facultyLogin = new dbclass_student().checkIfTheProfessorAlreadyLogin(courseCode, "login");

                if (facultyLogin == true)
                {
                    //Login                
                    studentLogin = true;
                    idNumber = idnum;
                    CourseC = courseCode;

                    //
                    //Workstation Logs
                    if (studentLogin == true)
                    {
                        //workstation will be log
                        module = "class";
                        new dbclass_student().logWorkstation(pcNumber, labNumber, currentDate, currentTime, courseCode, idnum, studentName, "login");
                        new form_timer().Show();
                        this.Hide();
                    }
                    //
                }
                else
                {
                    //Cant Login
                    MessageBox.Show("Professor Not Already Login");
                }
                //
            }
            else
            {
                MessageBox.Show("Student not existed or not enrolled in this class");
            }
        }

        private void button_meetingLogin_Click(object sender, EventArgs e)
        {
            //Login For Meeting
            string pcNumber = new dbclass_student().returnUnitPcName(dummyMacAddress);
            string labNumber = label_compLabNumber.Text;
            string nameMeeting = textBox_meetingName.Text;
            string codeMeeting = textBox_meetingUnqCode.Text;
            string strCurrentTime = DateTime.Now.ToString("HH:mm:ss");
            string strCurrentDate = DateTime.Today.ToString("yyyy-MM-dd");

            Console.WriteLine(labNumber);
            //check to the database if this meeting exist code,date, and time
            bool exist = new dbclass_student().checkScheduleMeetingClass(codeMeeting, strCurrentDate, strCurrentTime, labNumber);
            Console.WriteLine(codeMeeting);
            Console.WriteLine(strCurrentDate);
            Console.WriteLine(strCurrentTime);
            Console.WriteLine(labNumber);
            if (exist == true)
            {
                //Check Meeting Professor already login
                bool already = new dbclass_student().checkIfTheProfessorAlreadyLogin(codeMeeting, "login");
                if (already == true)
                {
                    //Meeting Login No time 
                    CourseC = codeMeeting;
                    module = "meeting";
                    studentName = nameMeeting;

                    new form_timer().Show();
                    //Meeting login log
                    new dbclass_student().logWorkstation(pcNumber, labNumber, strCurrentDate, strCurrentTime, codeMeeting, "", nameMeeting, "login");
                    this.Hide();
                }
                else
                {
                    //Professor not already login
                    MessageBox.Show("Professor not already login", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                //No Class schedules
                MessageBox.Show("No Class schedules", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void label_module_Click(object sender, EventArgs e)
        {
            if (label_module.Text == "Switch Meeting Schedule")
            {
                label_module.Text = "Switch Class Schedule";
                panel_studentLogin.Visible = false;
                panel_meetingLogin.Visible = true;
            }
            else
            {
                label_module.Text = "Switch Meeting Schedule";
                panel_studentLogin.Visible = true;
                panel_meetingLogin.Visible = false;
            }



        }

        private void form_screenlock_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            

        }

        private void form_screenlock_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.Shift && e.KeyCode == Keys.PageUp)
            {

                //this.KeyPreview = false;
                if (button_ovveride.Visible == true)
                {
                    button_ovveride.Visible = false;
                }
                else {
                    button_ovveride.Visible = true;
                }
        
            }
            
        }

        private void button_ovveride_Click(object sender, EventArgs e)
        {


            //string mess = InputSecreteDialog();


            //if (new dbclass_student().checkOverrideCode("C0d3") == true)
            //{


            //this.TopMost = false;
            //}
            //else
            //{
            //    Console.WriteLine("Code Error");
            //new Form_ForceDisable(this).Show();
            if (new dbclass_student().checkOverrideCodeNull() == true)
            {
                MessageBox.Show("There's no code saved in the database","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);           
                this.Hide();
            }
            else {
                new Form_ForceDisable(this).Show();
            }
            

            
           
            //}
        }

        private void timerCheckSLStatus_Tick(object sender, EventArgs e)
        {
            if (new dbclass_student().checkCLScreenLockStatus(computerLab) == false)
            {
                this.Hide();
            }
            else
            {
                try
                {
                    this.Show();

                    ////Panel Show
                    //if (label_module.Text == "Class Schedule")
                    //{
                    //    panel_studentLogin.Visible = true;
                    //    panel_meetingLogin.Visible = false;
                    //}
                    //else
                    //{
                    //    panel_studentLogin.Visible = false;
                    //    panel_meetingLogin.Visible = true;
                    //}

                }
                catch (Exception x)
                {
                    MessageBox.Show("Error", x.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        void checkPreLog()
        {
            //It will check the pre log table in the database. if the student already scan his/her id.

        }
    }
}

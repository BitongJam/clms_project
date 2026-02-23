using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_Faculty.MyClasses;
using Microsoft.Win32;

namespace clms_Faculty
{
   

    public partial class Form_Screenlock : Form
	{
        public static string name = string.Empty;
        public static string id = string.Empty;
        public static string position = string.Empty;
        public static string subjectName = string.Empty;
        public static string subjectCode = string.Empty;
        public static string comLab = string.Empty;

        public static string workstationName = string.Empty;
        public static string module = string.Empty;

        public static string timeIn;
       
        public Form_Screenlock()
		{
			InitializeComponent();

            //screenlock();
        }

        private void Form_Screenlock_Load(object sender, EventArgs e)
        {

            label_compLabNumber.Text = new MyClasses.dbclass_faculty().returnUnitLabName(new MyClasses.ReturnMacAddress().GetMACAddress());
            label_pcNumber.Text = new MyClasses.dbclass_faculty().returnUnitPCName(new MyClasses.ReturnMacAddress().GetMACAddress());
            timer_timerticker.Start();
            label_notification.Text = string.Empty;
        }

        //this method it makes screenlock module can't be exit and always bring to front
        #region screenLock dangerous method
        private void screenlock()
        {
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true; //Makes the window priority
            this.BringToFront();
            this.FormClosing += new FormClosingEventHandler(closingWindow); //Action exit wont work
            RegisterInStartup(true);

        }
        private void closingWindow(object sender, FormClosingEventArgs e) {          
            e.Cancel = true;
        }

        //It makes the app autorun
        private void RegisterInStartup(bool isChecked)
        {
            RegistryKey registryKey = Registry.CurrentUser.OpenSubKey
                    ("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            if (isChecked)
            {
                registryKey.SetValue("ApplicationName", Application.ExecutablePath);
            }
            else
            {
                registryKey.DeleteValue("ApplicationName");
            }
        }
        #endregion
        //       

        #region test inputDialog For login
        public static string InputDialog()
        {


            Form formDialog = new Form();
            Label nameLabel = new Label();
            Button bttnConfirm = new Button();
            TextBox message; ;

            formDialog.Width = 300;
            formDialog.Height = 400;
            formDialog.Text = "Login";

            nameLabel = new Label() { Left = 50, Top = 30, Text = name };
            message = new TextBox { Left = 50, Top = 60 };
            bttnConfirm = new Button { Left = 50, Top = 90, Text = "Confirm", Height = 50, Width = 80 };
            bttnConfirm.Click += (sender, e) => { formDialog.Close(); };

            formDialog.Controls.Add(bttnConfirm);
            formDialog.Controls.Add(nameLabel);
            formDialog.Controls.Add(message);
            formDialog.ShowDialog();

            return message.Text;
        }
        #endregion
      
        public void loginMethod() {

            //try
            //{
            //    MessageBox.Show("Tap Your ID");

            //    string rfid = new MyClasses.ArduinoRFID().Readdata_Ifitisexist();
            //    name = new MyClasses.dbclass_faculty().returnFacultyName(rfid);


            //    if (new MyClasses.dbclass_faculty().checkIfFacultySchedule(name) == true)
            //    {
            //        MessageBox.Show("Granted");
            //        this.Close();

            //        new Form_main().Show();


            //    }
            //    else
            //    {
            //        MessageBox.Show("Denied");
            //        this.Close();
            //    }
            //}
            //catch (Exception x)
            //{
            //    MessageBox.Show(x.Message);
            //    this.Close();
            //}
        }
        


        #region Actions
        private void button_taptologin_Click(object sender, EventArgs e)
        {
            try
            {
                /*Actual RFID*/
                button_taptologin.Text = "Scanning..";
                string rfid = new MyClasses.ArduinoRFID().Readdata_Ifitisexist(); //RFID
                button_taptologin.Text = "Tap To Login";
                string nameData = new MyClasses.dbclass_faculty().returnFacultyName(rfid);
                string idData = new MyClasses.dbclass_faculty().returnFacultyIdNumber(rfid);
                /*End Actual RFID*/



                if (identify_student(rfid) == true)
                {
                    //identified as a student
                    if(StudentSchedule(rfid) == true)
                    {
                        //Student has Schedule
                        if (CheckProfessorAlreadyLog(rfid))
                        {
                            //log it to the pre_log Table
                            
                        }
                    }
                    else
                    {
                        //Student has no schedule
                        label_notification.Text = "Student Id is not Scheduled today.";
                    }
                }

                if (identify_professor(rfid) == true)
                {
                    //identified as a professor
                    facultyCheckSchedule(rfid, nameData, idData);
                }

                label_notification.Text = "ID Not Registered";
            }
            catch(Exception x)
            {
                MessageBox.Show("Problem: "+x.Message, "Something went wrong.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           

        }
        private void button_meetingLogin_Click(object sender, EventArgs e)
        {
            try
            {
                //Meeting Schedule Login
                string idNum = textBox_id.Text;
                name = textBox_meetingName.Text;
                string code = textBox_meetingCode.Text;
                string strCurrentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string strCurrentTime = DateTime.Now.ToString("HH:mm:ss");
                workstationName = label_pcNumber.Text;
                comLab = label_compLabNumber.Text;

                bool exist = new MyClasses.dbclass_faculty().checkIfMeetingScheduleExist(code, name, strCurrentDate, strCurrentTime);
                Console.WriteLine(strCurrentTime);
                if (exist == true)
                {

                    module = "meeting";
                    subjectCode = code;
                    /*logs*/
                    //new MyClasses.dbclass_faculty().logWorkstation(workstationName, comLab, strCurrentDate, strCurrentTime, code, idNum, name, "login");
                    meeting_login(label_pcNumber.Text, comLab, code, idNum, name);
                    /*End logs*/
                    new Form_main().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Code Meeting Class does not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }

        }
        private void button_ovveride_Click(object sender, EventArgs e)
        {
            if (new MyClasses.dbclass_faculty().checkOverrideCodeNull() == true)
            {
                MessageBox.Show("There's no code saved in the database", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }
            else
            {
                new Form_forceDisabled(this).Show();
            }

        }

        private void timer_timerticker_Tick(object sender, EventArgs e)
        {
            //------time tick
            /*
            i--;
            if(i>=0)
            {
                label_timer.Text = i.ToString() + "s";
            }else
            {
                timer_timerticker.Stop();

                label_timer.Text = "Tap your ID";
                //MessageBox.Show("Tap your ID");
                
            }
            */

            try
            {
                if (new MyClasses.dbclass_faculty().checkCLScreenLockStatus(label_compLabNumber.Text) == false)
                {

                    this.Hide();
                }
                else if (new MyClasses.dbclass_faculty().checkCLScreenLockStatus(label_compLabNumber.Text) == true)
                {
                    this.Show();
                }
            }
            catch(MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show(x.Message,"MySQL Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }catch(Exception x)
            {
                MessageBox.Show( x.Message, "Program Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }
        private void label_scheduleType_Click(object sender, EventArgs e)
        {
            if (label_scheduleType.Text == "Switch Meeting Schedule")
            {
                label_scheduleType.Text = "Switch Class Schedule";
                panel_meetingFaculty.Show();
                panel_classFaculty.Hide();
            }
            else if (label_scheduleType.Text == "Switch Class Schedule")
            {
                label_scheduleType.Text = "Switch Meeting Schedule";
                panel_meetingFaculty.Hide();
                panel_classFaculty.Show();
            }


        }

        private void Form_Screenlock_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }
        private void Form_Screenlock_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Control && e.Shift && e.KeyCode == Keys.PageUp)
            {

                //this.KeyPreview = false;
                if (button_ovveride.Visible == true)
                {
                    button_ovveride.Visible = false;
                }
                else
                {
                    button_ovveride.Visible = true;
                }

            }
        }

      
        #endregion
        /*On Test*/
        private void class_loggingIn(string pcNumber, string comLabNum, string courseCode, string facultyid,string facultyName)
        {

            //DateTime dateIn = DateTime.Parse(new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum,"tbl_classschedule","dateFrom","courseCode"));
            DateTime dateIn = DateTime.Now;
            timeIn = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum, "tbl_classschedule", "timeIn", "courseCode");
            new MyClasses.dbclass_faculty().logWorkstation(pcNumber,comLabNum, dateIn.ToString("yyyy-MM-dd"), timeIn, courseCode, facultyid, facultyName, "login");
        }
        private void meeting_login(string pcNumber, string comLabNum, string courseCode, string facultyid, string facultyName)
        {

            //DateTime dateIn =DateTime.Parse(new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum, "tbl_meetingschedule", "dateFrom","unqCode"));
            DateTime dateIn = DateTime.Now;
            string timeIn = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum, "tbl_meetingschedule", "timeIn", "unqCode");
            new MyClasses.dbclass_faculty().logWorkstation(pcNumber, comLabNum, dateIn.ToString("yyyy-MM-dd"), timeIn, courseCode, facultyid, facultyName, "Login");
        }
        /*End On Test*/

        /* Process of Checking the Schedule of Faculty*/
        private void facultyCheckSchedule(string rfid,string nameData,string idData)
        {
            //Test Login
            module = "class";
            try
            {
                //string rfid = InputDialog(); //RFID Test

                // bool exist = new MyClasses.dbclass_faculty().checkIfFacultySchedule(idData);

                var currentDate = DateTime.Today.ToString("yyyy-MM-dd");
                var currentTime = DateTime.Now.ToString("HH:mm");


                var labNumber = label_compLabNumber.Text;
                //bool exist = new MyClasses.dbclass_faculty().checkfacultySched(currentDate, idData,currentTime);//testing on current date and faculty

                string courseCode = new MyClasses.dbclass_faculty().checkfacultySched(currentDate, idData, currentTime, labNumber);
                //MessageBox.Show("date: " + currentDate + "\ntime" + currentTime);

                if (courseCode != string.Empty)
                {

                    //Test

                    DateTime dt = DateTime.Today;
                    //MessageBox.Show(dt.DayOfWeek.ToString());

                    string day = new MyClasses.dbclass_faculty().returnDaySchedule(courseCode); //get 

                    //string []d = {"m","w","f"};
                    string[] d = day.Split(' ').Select(str => str.Trim()).ToArray();

                    int c = d.Count();
                    // MessageBox.Show("Array: " + d.ToString() + " count=" + c);
                    for (int i = 0; i <= c - 1; i++)
                    {
                        string dayValue = string.Empty;
                        switch (d[i])
                        {
                            case "mon":
                                dayValue = "Monday";
                                break;
                            case "tue":
                                dayValue = "Tuesday";
                                break;
                            case "wed":
                                dayValue = "Wednesday";
                                break;
                            case "thu":
                                dayValue = "Thursday";
                                break;
                            case "fri":
                                dayValue = "Friday";
                                break;
                            case "sat":
                                dayValue = "Saturday";
                                break;

                            case "sun":
                                dayValue = "Sunday";
                                break;

                        }

                        if (dt.DayOfWeek.ToString() == dayValue)
                        {
                            name = nameData;
                            id = idData;
                            workstationName = label_pcNumber.Text;
                            subjectCode = courseCode;
                            subjectName = new MyClasses.dbclass_faculty().returnSubjectName(courseCode);
                            comLab = new MyClasses.dbclass_faculty().returnComputerlab(courseCode);
                            string pcNumber = label_pcNumber.Text;
                            //string InOtOut = "login";
                            MessageBox.Show("Access Granted");
                            /*log WorkStation*/
                            //new MyClasses.dbclass_faculty().logWorkstation(pcNumber,label_compLabNumber.Text,currentDate,currentTime,courseCode,idData,name, InOtOut);
                            class_loggingIn(pcNumber, label_compLabNumber.Text, subjectCode, id, name);
                            /*End Log Workstation*/
                            new Form_main().Show();
                            this.Hide();
                            break;

                        }
                        else
                        {
                            //MessageBox.Show(dayValue);
                            if (i == c - 1)
                            {
                                MessageBox.Show(dayValue + " its Not today");
                            }

                        }
                    }

                    //


                }
                else
                {

                    /*Method On Test*/
                    if (new MyClasses.dbclass_faculty().checkAdminRFID(rfid) == true)
                    {
                        /*Allow Substitute Professor Login*/
                        MessageBox.Show("Substitute Allowed", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        /**/
                        new Form_substituteLogin(this).Show();
                    }
                    else
                    {
                        /*End Method On Test*/
                        MessageBox.Show("Access Denied");
                    }

                }



            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
                this.Close();
            }
        }
        /* End  Process of Checking the Schedule of Faculty*/

        #region New Version for tapping id both faculty and student

        private Boolean identify_student(string rfidCode)
        {
            bool result = false;
            bool sqlClass = new MyClasses.dbclass_faculty().checkRegisterdedStudent(rfidCode);
            if(sqlClass == true)
            {
                result = true;
            }
            return result;
        }

        private Boolean identify_professor(string rfidCode)
        {
            bool result = false;
            bool sqlClass = new MyClasses.dbclass_faculty().checkRegistedProfessor(rfidCode);
            if (sqlClass == true)
            {
                result = true;
            }
            return result;
        }

        private Boolean StudentSchedule(string rfid)
        {
            bool result = false;
            string id = new MyClasses.dbclass_faculty().returnStudentID(rfid);
            string laboratory = label_compLabNumber.Text;
            var currentDate = DateTime.Today.ToString("yyyy-MM-dd");
            var currentTime = DateTime.Now.ToString("HH:mm");

            bool isScheduled = new MyClasses.dbclass_faculty().checkStudentSchedule(id,laboratory,currentTime,currentDate);
            if(isScheduled == true)
            {
                //Student is Scheduled to this Computer Laboratory
                result = true;
            }

            return result;
        }

        private Boolean CheckProfessorAlreadyLog(string rfid)
        {
            bool result = false;
            string id = new MyClasses.dbclass_faculty().returnStudentID(rfid);
            string laboratory = label_compLabNumber.Text;
            var currentDate = DateTime.Today.ToString("yyyy-MM-dd");
            var currentTime = DateTime.Now.ToString("HH:mm");

            string courseCode = new MyClasses.dbclass_faculty().returnCourseCode(id, laboratory, currentDate, currentTime);
            bool check = new MyClasses.dbclass_faculty().checkTheProffesorLog(courseCode, "login");

            if(check == true)
            {
                result = true;
            }
            return result;
        }

        private void preLogStudent(string rfidCode)
        {
            //Pre logging in for the student
            string id = new MyClasses.dbclass_faculty().returnStudentID(rfidCode);
            string laboratory = label_compLabNumber.Text;
            var currentDate = DateTime.Today.ToString("yyyy-MM-dd");
            var currentTime = DateTime.Now.ToString("HH:mm");

            new MyClasses.dbclass_faculty().registerDataPreLog(id,"SAMPLE UNIT",laboratory,currentTime,currentDate);

        }
        #endregion
    }
}

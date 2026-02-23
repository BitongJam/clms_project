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
    public partial class Form_substituteLogin : Form
    {
        private readonly Form_Screenlock form;
        public Form_substituteLogin(Form_Screenlock frm)
        {
            InitializeComponent();
            form = frm;
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            var currentDate = DateTime.Today.ToString("yyyy-MM-dd");
            var currentTime = DateTime.Now.ToString("HH:mm");

            var LabNumber = new MyClasses.dbclass_faculty().returnUnitLabName(new MyClasses.ReturnMacAddress().GetMACAddress());


            //string courseCode = new MyClasses.dbclass_faculty().checkClassSchedSubstitute(currentDate, currentTime, LabNumber);
            string courseCode = textBox_courseCode.Text;
            if (new MyClasses.dbclass_faculty().checkClassSchedSubstitute(currentDate, currentTime, LabNumber, courseCode) == true)
            {
                /*Check first schedule then if true it can access*/
                if (courseCode != string.Empty)
                {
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
                            Form_Screenlock.name = textBox_name.Text;
                            Form_Screenlock.id = textBox_id.Text;
                            Form_Screenlock.workstationName = new MyClasses.dbclass_faculty().returnUnitPCName(new MyClasses.ReturnMacAddress().GetMACAddress());
                            Form_Screenlock.subjectCode = courseCode;
                            Form_Screenlock.subjectName = new MyClasses.dbclass_faculty().returnSubjectName(courseCode);
                            Form_Screenlock.comLab = new MyClasses.dbclass_faculty().returnComputerlab(courseCode);
                            string pcNumber = Form_Screenlock.workstationName;
                            string InOtOut = "login";
                            MessageBox.Show("Access Granted");
                            /*log WorkStation*/
                            //new MyClasses.dbclass_faculty().logWorkstation(pcNumber, Form_Screenlock.comLab, currentDate, currentTime, courseCode, Form_Screenlock.id, Form_Screenlock.name, InOtOut);
                            class_loggingIn(pcNumber,Form_Screenlock.comLab,courseCode,Form_Screenlock.id,Form_Screenlock.name);
                            /*End log WorkStation*/
                            new Form_main().Show();
                            this.Close();
                            form.Hide();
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
                    MessageBox.Show("Access Denied");
                }
            }
            else {
                MessageBox.Show("Course Code you Enter is not Scheduled","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }


        }

        /*On Test*/
        private void class_loggingIn(string pcNumber, string comLabNum, string courseCode, string facultyid, string facultyName)
        {

            string dateIn = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum,"tbl_classschedule", "dateFrom","courseCode");
            string timeIn = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum, "tbl_classschedule", "timeIn", "courseCode");
            new MyClasses.dbclass_faculty().logWorkstation(pcNumber, comLabNum, dateIn, timeIn, courseCode, facultyid, facultyName, "Login");
        }

        private void meeting_login(string pcNumber, string comLabNum, string courseCode, string facultyid, string facultyName)
        {

            string dateIn = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum, "tbl_meetingschedule", "dateFrom","unqCode");
            string timeIn = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comLabNum, "tbl_meetingschedule", "timeIn", "unqCode");
            new MyClasses.dbclass_faculty().logWorkstation(pcNumber, comLabNum, dateIn, timeIn, courseCode, facultyid, facultyName, "Login");
        }
        /*End On Test*/
    }

}

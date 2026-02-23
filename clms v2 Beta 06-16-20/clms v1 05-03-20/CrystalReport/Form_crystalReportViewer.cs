using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MySql.Data.MySqlClient;

namespace clms_v1_05_03_20.CrystalReport
{
    public partial class Form_crystalReportViewer : Form
    {
        //MySqlConnection con = new MySqlConnection("server=localhost;port=3306;username=root;password=;database=db_capsv2");
        MySqlConnection con = new MySqlConnection(Program.defconstr);
        public static double t_hours;
        public Form_crystalReportViewer()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

            //reportAttendance("1111");
            //reportWorkstationMonitoring("1111","1","Mang Canor");
            string reportType = Form_ComputerLaboratoryReports.computerLabReport;
            string courseCodeBased = Form_ComputerLaboratoryReports.courseCode;
            string technician = Form_ComputerLaboratoryReports.technician;
            string dateRangeFrom = Form_ComputerLaboratoryReports.dateRangeFrom;
            string dateRangeTo = Form_ComputerLaboratoryReports.dateRangeTo;
            string strWeekNo = Form_ComputerLaboratoryReports.weekNo.ToString();

            if (reportType == "workstation")
            {
                reportWorkstationMonitoring(courseCodeBased, strWeekNo, technician);
                this.Text = "Workstation Report";
            }
            else if (reportType == "attendance")
            {
                reportAttendance(courseCodeBased);
                this.Text = "Attendance Report";
            }
            else if (reportType == "weekly")
            {
                //weeklyreport("1111", "2021-02-20", "2021-02-22", "1");
                weeklyreport(courseCodeBased, dateRangeFrom, dateRangeTo, strWeekNo);
                this.Text = "Weekly Report";
            }
            else
            {
                MessageBox.Show("Report Type Does not exist!", "Problem Generating Reporty", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        //public string getFacultyName() {
        //    string valueGet=null;
        //    string query = "SELECT * FROM tbl_classschedule WHERE courseCode='0978'";
        //    using (MySqlCommand cmd = con.CreateCommand())
        //    {
        //        con.Open();
        //        cmd.CommandText = query;
        //        MySqlDataReader reader = cmd.ExecuteReader();
        //        while (reader.Read()) {
        //            valueGet = reader.GetString("facultyidnum");
        //        }
        //        con.Close();

        //    }
        //    return valueGet;
        //}

        void reportAttendance(string course)
        {

            //string query = "SELECT datelog,courseCode,computerLabName,name,timeLog,action " +
            //        "FROM tbl_workstationLog WHERE courseCode=@courseCode AND (action='login' OR action='logout') AND stationName !='Faculty PC'";

            string query = "SELECT datelog,courseCode,computerLabName,name,timeLog,action " +
                    "FROM tbl_workstationLog WHERE courseCode=@courseCode AND (action='login' OR action='logout') GROUP BY dateLog,name,action";

            //ReportDocument report = new ReportDocument();
            AttendanceReport report = new AttendanceReport();
            DataSet ds = new DataSet();
            //report.Load(@"C:\Users\james michael ortiz\source\repos\Capstone System\clms v2 Beta 06-16-20\clms v1 05-03-20\CrystalReport\AttendanceReport.rpt");
            //report.Load(@"C:\Users\User\Desktop\CAPS 2\CAPSTONE SYSTEM backup(2021-02-17)\CAPSTONE SYSTEM\clms v2 Beta 06-16-20\clms v1 05-03-20\CrystalReport\AttendanceReport.rpt");
            using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
            {
                con.Open();
                da.SelectCommand.Parameters.AddWithValue("@courseCode", course);
                da.Fill(ds, "tbl_workstationLog");
                con.Close();
            }
            
            report.SetDataSource(ds);
            crystalReportViewer1.ReportSource = report;



            //Set faculty Name
            TextObject txtObject;
            txtObject = report.ReportDefinition.ReportObjects["Text10"] as TextObject;
            query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
            using (MySqlCommand cmd = con.CreateCommand())
            {
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", course);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    txtObject.Text = reader.GetString("facultyidnum");
                }
                con.Close();

            }

            //Set Date Covered
            query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
            txtObject = report.ReportDefinition.ReportObjects["Text11"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", course);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    txtObject.Text = reader.GetDateTime("dateFrom").ToString("yyyy/MM/dd") + " until " + reader.GetDateTime("dateTo").ToString("yyyy/MM/dd");
                }
                con.Close();

            }

            //Set Time Covered
            query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
            txtObject = report.ReportDefinition.ReportObjects["Text19"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", course);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    txtObject.Text = reader.GetTimeSpan("timeIn").ToString() + " - " + reader.GetTimeSpan("timeOut").ToString();
                }
                con.Close();

            }
        }

        void reportWorkstationMonitoring(string courseCode, string weekNo, string TechnicianName)
        {
            /*Set Detail*/
            string query = "SELECT * FROM tbl_workstationLog WHERE courseCode=@courseCode GROUP BY name";
            workstationMonitoring report = new workstationMonitoring();
            DataSet ds = new DataSet();
            using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
            {
                con.Open();
                da.SelectCommand.Parameters.AddWithValue("@courseCode", courseCode);
                da.Fill(ds, "tbl_workstationLog");
                con.Close();
            }
            report.SetDataSource(ds);
            crystalReportViewer1.ReportSource = report;





            /*Set Time Range*/
            TextObject txtObject;
            txtObject = report.ReportDefinition.ReportObjects["Text7"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {
                query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", courseCode);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    txtObject.Text = reader.GetTimeSpan("timeIn") + " - " + reader.GetTimeSpan("timeOut");
                }
                con.Close();
                if (string.IsNullOrEmpty(txtObject.Text) || string.IsNullOrWhiteSpace(txtObject.Text))
                {
                    query = "SELECT * FROM tbl_meetingschedule WHERE unqCode=@unqCode";
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@unqCode", courseCode);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        txtObject.Text = reader.GetTimeSpan("timeIn") + " - " + reader.GetTimeSpan("timeOut");
                    }
                    con.Close();
                }
            }

            //Set course code
            txtObject = report.ReportDefinition.ReportObjects["Text11"] as TextObject;
            txtObject.Text = courseCode;

            //Set Laboratory Name
            txtObject = report.ReportDefinition.ReportObjects["Text17"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {
                query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", courseCode);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    txtObject.Text = reader.GetString("computerLab");
                }
                con.Close();
                Console.WriteLine(txtObject.Text);


            }
            using (MySqlCommand cmd = con.CreateCommand())
            {
                if (string.IsNullOrWhiteSpace(txtObject.Text) || string.IsNullOrEmpty(txtObject.Text))
                {
                    query = "SELECT * FROM tbl_meetingschedule WHERE unqCode=@unqCode";
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@unqCode", courseCode);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        txtObject.Text = reader.GetString("computerLab");
                    }
                    con.Close();
                }
            }

            //Set Subject Name
            txtObject = report.ReportDefinition.ReportObjects["Text9"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {
                query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", courseCode);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    txtObject.Text = reader.GetString("subjectTitle");
                }
                con.Close();



            }

            //Set Faculty Name
            txtObject = report.ReportDefinition.ReportObjects["Text15"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {
                query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", courseCode);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    txtObject.Text = reader.GetString("facultyidnum");
                }
                con.Close();

                if (string.IsNullOrWhiteSpace(txtObject.Text) || string.IsNullOrEmpty(txtObject.Text))
                {
                    query = "SELECT * FROM tbl_meetingschedule WHERE unqCode=@unqCode";
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@unqCode", courseCode);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        txtObject.Text = reader.GetString("name");
                    }
                    con.Close();
                }

            }

            //Set week No.
            txtObject = report.ReportDefinition.ReportObjects["Text5"] as TextObject;
            txtObject.Text = weekNo;

            //Set technician Name
            txtObject = report.ReportDefinition.ReportObjects["Text13"] as TextObject;
            txtObject.Text = TechnicianName;
        }

        void weeklyreport(string courseCode, string strDateFrom, string strDateTo, string weekNo)
        {
            string query = "";
            query = "SELECT * FROM tbl_totalHours WHERE courseCOde=@courseCode AND (date BETWEEN @dateFrom AND @dateTo) GROUP BY date";
            //query = "SELECT SUM(totalHours) WHERE courseCOde=@courseCode AND (date BETWEEN @dateFrom AND @dateTo) FROM tbl_totalhours GROUP BY date";
            weeklyLaboratoryUtilizationReport report = new weeklyLaboratoryUtilizationReport();
            DataSet ds = new DataSet();

            using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
            {
                con.Open();
                da.SelectCommand.Parameters.AddWithValue("@courseCode", courseCode);
                da.SelectCommand.Parameters.AddWithValue("@dateFrom", strDateFrom);
                da.SelectCommand.Parameters.AddWithValue("@dateTo", strDateTo);
                da.Fill(ds, "tbl_totalHours");
                con.Close();
            }
            report.SetDataSource(ds);
            crystalReportViewer1.ReportSource = report;


            TextObject txtObject;


            //Get the laboratory number
            query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
            txtObject = report.ReportDefinition.ReportObjects["Text13"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {
                string comlab = string.Empty;
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", courseCode);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comlab = reader.GetString("computerLab");
                }
                txtObject.Text = "Laboratory: " + comlab;
                con.Close();

            }

            //Get the overall Hours
            txtObject = report.ReportDefinition.ReportObjects["obj_total"] as TextObject;
            using (MySqlCommand cmd = con.CreateCommand())
            {

                con.Open();
                query = "SELECT SUM(totalHours) FROM tbl_totalHours WHERE courseCode=@courseCode GROUP BY date";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", courseCode);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    t_hours = reader.GetDouble("SUM(totalHours)");
                }
                txtObject.Text = t_hours.ToString();
                con.Close();
            }

            //Get course(subjectTitle),code
            txtObject = report.ReportDefinition.ReportObjects["obj_course"] as TextObject;
            query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
            using (MySqlCommand cmd = con.CreateCommand())
            {
                string strSubjectTitle = string.Empty, strCode = string.Empty, strLaboratory = string.Empty;
                con.Open();
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@courseCode", courseCode);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    strSubjectTitle = reader.GetString("subjectTitle");
                    strCode = reader.GetString("courseCode");
                    strLaboratory = reader.GetString("computerLab");
                }
                con.Close();
                txtObject.Text = "Course: " + strSubjectTitle;
                txtObject = report.ReportDefinition.ReportObjects["obj_code"] as TextObject;
                txtObject.Text = "Code: " + strCode;
            }

            //Week No report
            txtObject = report.ReportDefinition.ReportObjects["obj_weekno"] as TextObject;
            txtObject.Text = "Week No: " + weekNo;

        }
    }
}

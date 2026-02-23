using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace clms_v1_05_03_20
{
    public partial class Form_ComputerLaboratoryReports : Form
    {
        public static string computerLabReport = string.Empty;
        public static string courseCode = string.Empty;
        public static string technician = string.Empty;
        public static string dateRangeFrom = string.Empty;
        public static string dateRangeTo = string.Empty;
        public static int weekNo;

        public static string reportType = string.Empty;
        public Form_ComputerLaboratoryReports()
        {
            InitializeComponent();
        }
        private void Form_ComputerLaboratoryReports_Load(object sender, EventArgs e)
        {
            /*Combobox Filter*/
            comboBox_filter.Items.Add("Attendance");
            comboBox_filter.Items.Add("Workstation");
            comboBox_filter.SelectedIndex = 0;



        }


        #region Created Function
        void searchBasedOnFilter(string searchCourseCode, string searchDate, string searchTime, string filter)
        {
            // dataGridView_repors.DataSource = new MyClass.dbClass_admin().searchReportsAttendanceAndWorkstation(searchCourseCode, searchDate,searchTime, filter);
            if (filter == "Attendance")
            {
                dataGridView_repors.DataSource = new MyClass.dbClass_admin().reportAttendance(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text);

            }
            else if (filter == "Workstation")
            {
                dataGridView_repors.DataSource = new MyClass.dbClass_admin().reportWorkstation(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text);
            }
        }
        #endregion

        private void button_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_generate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox_weekNo.Text) && !string.IsNullOrWhiteSpace(textBox_weekNo.Text) &&
                !string.IsNullOrEmpty(textBox_courseCode.Text) && !string.IsNullOrWhiteSpace(textBox_courseCode.Text) &&
                    !string.IsNullOrEmpty(textBox_technicianName.Text) && !string.IsNullOrWhiteSpace(textBox_technicianName.Text))
            {
                try
                {
                    courseCode = textBox_courseCode.Text;
                    technician = textBox_technicianName.Text;
                    dateRangeFrom = dateTimePicker_from.Value.ToString("yyyy-MM-dd");
                    dateRangeTo = dateTimePicker_to.Value.ToString("yyyy-MM-dd");
                    weekNo = Int32.Parse(textBox_weekNo.Text);

                    //Check If courseCode is a reservation or class
                    string schedtype = new MyClass.dbClass_admin().checkIfCourseCodeIsAReservationOrClassSchedule(courseCode);

                    if (courseCode == string.Empty)
                    {
                        MessageBox.Show("courseCode Empty", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        if (schedtype == "class")
                        {
                            computerLabReport = "workstation";
                            new CrystalReport.Form_crystalReportViewer().Show();
                            computerLabReport = "attendance";
                            new CrystalReport.Form_crystalReportViewer().Show();
                            computerLabReport = "weekly";
                            new CrystalReport.Form_crystalReportViewer().Show();
                        }
                        else if (schedtype == "meeting")
                        {
                            computerLabReport = "workstation";
                            new CrystalReport.Form_crystalReportViewer().Show();
                            computerLabReport = "attendance";
                            new CrystalReport.Form_crystalReportViewer().Show();
                        }
                        else
                        {
                            MessageBox.Show("Schedule Type is Null");
                        }


                    }
                }
                catch (Exception x)
                {
                    MessageBox.Show(x.Message);
                }
            }
            else
            {
                MessageBox.Show("All fields must be filled.", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void label_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void button_resGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                courseCode = textBox_courseCode.Text;
                technician = textBox_technicianName.Text;
                dateRangeFrom = dateTimePicker_from.Value.ToString("yyyy-MM-dd");
                dateRangeTo = dateTimePicker_to.Value.ToString("yyyy-MM-dd");
                weekNo = Int32.Parse(textBox_weekNo.Text);

                if (courseCode == string.Empty)
                {
                    MessageBox.Show("courseCode Empty", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {


                    computerLabReport = "workstation";
                    new CrystalReport.Form_crystalReportViewer().Show();
                    computerLabReport = "attendance";
                    new CrystalReport.Form_crystalReportViewer().Show();
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            //Search Reports For Contained reports based on CourseCode
            searchBasedOnFilter(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text, comboBox_filter.Text);
        }

        private void textBox_weekNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBox_weekNo.MaxLength = 2;
            char pressed = e.KeyChar;
            if (!char.IsNumber(pressed) && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }

        }

        private void textBox_courseCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsNumber(pressed) && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox_technicianName_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsLetter(pressed) && pressed != (char)Keys.Back && pressed != (char)Keys.Space)
            {
                e.Handled = true;
            }
        }


        private void comboBox_filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                searchBasedOnFilter(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text, comboBox_filter.Text);
            }
            catch (MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show("MySQL Error: " + x.Message);
            }
            catch (Exception x)
            {
                MessageBox.Show("Program: " + x.Message);
            }
        }

        private void button_csv_Click(object sender, EventArgs e)
        {
            #region Export Into CSV
            ////Build the CSV file data as a Comma separated string.
            //string csv = string.Empty;

            ////Add the Header row for CSV file.
            //foreach (DataGridViewColumn column in dataGridView_repors.Columns)
            //{
            //    csv += column.HeaderText + ',';
            //}

            ////Add new line.
            //csv += "\r\n";

            ////Adding the Rows
            //foreach (DataGridViewRow row in dataGridView_repors.Rows)
            //{
            //    foreach (DataGridViewCell cell in row.Cells)
            //    {
            //        //Add the Data rows.
            //        csv += cell.Value.ToString().Replace(",", ";") + ',';
            //    }

            //    //Add new line.
            //    csv += "\r\n";
            //}

            ////Exporting to CSV.


            //if (folderBrowserDialog1.ShowDialog() != DialogResult.Cancel)
            //{
            //    string folderPath = folderBrowserDialog1.SelectedPath.ToString();
            //    string fp = folderPath + "/";
            //    string dateTimeStr = DateTime.Now.ToString("yyyyMMddhhmmtt");
            //    File.WriteAllText(fp + comboBox_filter.Text + dateTimeStr + ".csv", csv);
            //    MessageBox.Show("Successfully Exported", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}

            #endregion

            /*On Test*/

            DataTable dtAttendance, dtWorkstation;
            dtAttendance = new MyClass.dbClass_admin().reportAttendance(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text);
            dtWorkstation = new MyClass.dbClass_admin().reportWorkstation(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text);
            StringBuilder sb = new StringBuilder();
            string csv = string.Empty;

            string strWeek = "Week:";
            string strSubj = "Subject:";
            string strTechDuty = "Technician on Duty:";
            string strTime = "Time: ";
            string strCode = "Code: ";
            string strInst = "Instructor: ";
            string strLab = "Laboraotry";
            string[] prop = { strWeek, strSubj, strTechDuty, strTime, strCode, strInst, strLab, "Bandthwidth: " };


            try
            {
                /*On Test Attendance*/
                #region Attendance
                if (folderBrowserDialog1.ShowDialog() != DialogResult.Cancel)
                {
                    string folderPath = folderBrowserDialog1.SelectedPath.ToString();
                    DataTableExtensions.WriteToCsvFile(dtAttendance, folderPath + "/attendance2.csv", prop);

                    #endregion

                    /* On test Workstation*/
                    #region workstation

                    DataTableExtensions.WriteToCsvFile(dtWorkstation, folderPath + "/workstation2.csv", prop);
                };
                #endregion




            }
            catch (MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show("MySQL: " + x.Message);
            }



        }

        private void textBox_searchDate_TextChanged(object sender, EventArgs e)
        {
            searchBasedOnFilter(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text, comboBox_filter.Text);
        }

        private void textBox_searchTime_TextChanged(object sender, EventArgs e)
        {
            searchBasedOnFilter(textBox_searchCodeTitle.Text, textBox_searchDate.Text, textBox_searchTime.Text, comboBox_filter.Text);

        }

        private void button_genCSV_Click(object sender, EventArgs e)
        {
            /*On Test*/

            DataTable dtAttendance, dtWorkstation;

            string courseCode = textBox_courseCode.Text;
            string dateFrom = dateTimePicker_from.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_to.Value.ToString("yyyy-MM-dd");
            string technicianName = textBox_technicianName.Text;
            string weekNo = textBox_weekNo.Text;

            
            StringBuilder sb = new StringBuilder();
            string csv = string.Empty;

            string strWeek = "Week: "+weekNo;
            string strSubj = "Subject: ";
            string strTechDuty = "Technician on Duty: "+technicianName;
            string strTime = "Time: ";
            string strCode = "Code: "+courseCode;
            string strInst = "Instructor: ";
            string strLab = "Laboraotry: ";
            string[] prop = { strWeek, strSubj, strTechDuty, strTime, strCode, strInst, strLab };



            try
            {
                /*On Test Attendance*/
                #region Attendance
                if (folderBrowserDialog1.ShowDialog() != DialogResult.Cancel)
                {
                    dtAttendance = new MyClass.dbClass_admin().GenReportAttendance(courseCode, dateFrom, dateTo);
                    string folderPath = folderBrowserDialog1.SelectedPath.ToString();
                    DataTableExtensions.WriteToCsvFile(dtAttendance, folderPath + "/" + courseCode + "_" + DateTime.Now.ToString("yyyy.MM.dd_HH.mm.ss") + "attendance.csv", prop);

                    #endregion

                    /* On test Workstation*/
                    #region workstation
                    dtWorkstation = new MyClass.dbClass_admin().GenReportWorkstation(courseCode, dateFrom, dateTo);
                    DataTableExtensions.WriteToCsvFile(dtWorkstation, folderPath + "/" + courseCode + "_"+DateTime.Now.ToString("yyyy.MM.dd_HH.mm.ss")+"workstation.csv", prop);
                };
                #endregion
            }
            catch (MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show("MySQL: " + x.Message);
            }
            catch (Exception x) {
                MessageBox.Show("Problem: "+x.Message);
            }
        }
    }
}

public static class DataTableExtensions
{
    public static void WriteToCsvFile(this DataTable dataTable, string filePath, string[] properties)
    {
        StringBuilder fileContent = new StringBuilder();

        //fileContent.Append("week1"+","+"ProfessorSample");
        //fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);


        for (int i = 0; i <= properties.Count() - 1; i++)
        {
            //Console.WriteLine(properties[i]);
            fileContent.Append(properties[i] + ",");


            //fileContent.Replace(",", System.Environment.NewLine., fileContent.Length - 1, 1);
            //fileContent.AppendLine();
        }
        fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);



        foreach (var col in dataTable.Columns)
        {
            fileContent.Append(col.ToString() + ",");
        }

        fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);

        foreach (DataRow dr in dataTable.Rows)
        {
            foreach (var column in dr.ItemArray)
            {
                fileContent.Append("\"" + column.ToString() + "\",");
            }

            fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);
        }



        System.IO.File.WriteAllText(filePath, fileContent.ToString());
        MessageBox.Show("Attendance.csv and Workstation.csv has been Downloaded", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

   
}



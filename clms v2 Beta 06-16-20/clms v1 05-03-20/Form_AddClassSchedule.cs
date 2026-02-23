using clms_v1_05_03_20.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20
{
    public partial class Form_AddClassSchedule : Form
    {
        private readonly form_classSchedule form = new form_classSchedule();
        public Form_AddClassSchedule(form_classSchedule frm)
        {
            InitializeComponent();
            form = frm;

        }
        private void loadCombobox()
        {
            //Display faculty name in combobox faculty
            comboBox_facultyName.DisplayMember = "Name";
            comboBox_facultyName.ValueMember = "ID Number";
            comboBox_facultyName.DataSource = new MyClass.dbClass_admin().displayAllFacultyAccount();

            //Display lab number in combobox com lab
            comboBox_computerLab.DisplayMember = "name";
            comboBox_computerLab.ValueMember = "number";
            comboBox_computerLab.DataSource = new MyClass.dbClass_admin().displayLabName();


        }

        private void emptyFields()
        {
            comboBox_facultyName.Text = string.Empty;
            comboBox_facultyName.Text = string.Empty;
            textBox_subjectTitle.Text = string.Empty;
            textBox_subjectCode.Text = string.Empty;

            comboBox_sem.Text = string.Empty;
            comboBox_term.Text = string.Empty;
            comboBox_computerLab.Text = string.Empty;

            checkBox_mon.Checked = false;
            checkBox_tue.Checked = false;
            checkBox_wed.Checked = false;
            checkBox_thu.Checked = false;
            checkBox_fri.Checked = false;
            checkBox_sat.Checked = false;
            checkBox_sun.Checked = false;
        }
        private void Form_AddClassSchedule_Load(object sender, EventArgs e)
        {
            loadCombobox();

            dateTimePicker_timeIn.Format = DateTimePickerFormat.Custom;
            dateTimePicker_timeIn.CustomFormat = "hh:mm tt";
            dateTimePicker_timeIn.ShowUpDown = true;

            dateTimePicker_timeOut.Format = DateTimePickerFormat.Custom;
            dateTimePicker_timeOut.CustomFormat = "hh:mm tt";
            dateTimePicker_timeOut.ShowUpDown = true;

            dateTimePicker_dateFrom.Format = DateTimePickerFormat.Custom;
            dateTimePicker_dateFrom.CustomFormat = "MMM dd yyyy";


            dateTimePicker_dateTo.Format = DateTimePickerFormat.Custom;
            dateTimePicker_dateTo.CustomFormat = "MMM dd yyyy";


        }
        #region created methods

        private bool DayScheduleAvailability(string listDayFroDb, string listDaySelected)
        {
            bool available = false;
            char[] separator = { ',', ' ' };

            string[] strListFromDb = listDayFroDb.Split(separator);
            string[] strList = listDaySelected.Split(separator);

            string daysNotAvailable;
            foreach (string s in strListFromDb)
            {
                foreach (string s2 in strList)
                {
                    if (s == s2)
                    {
                        Console.WriteLine("not available: " + s2);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("available" + s2);
                        break;
                    }
                }

            }

            return available;
        }

        private bool ScheduleAvailability(string dateFrom, string dateTo, string timeIn, string timeOut,string laboratory, string[] day)
        {
            bool available = false;
            bool checkDateFrom, checkDateTo, checktimeInAndDateFrom, checkTimeInAndDateTo, checkTimeOutAndDateFrom, checkTimeOutAndDateto;
            //Checking The Date if available
            //checkDateFrom = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableDate(dateFrom);
            //checkDateTo = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableDate(dateTo);
            ////Checking timeIn with both dateFrom and dateTo if available
            //checktimeInAndDateFrom = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(timeIn, dateFrom);
            //checkTimeInAndDateTo = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(timeIn, dateTo);
            ////Checking timeOut with both dateFrom and dateTo if availble
            //checkTimeOutAndDateFrom = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(timeOut,dateFrom);
            //checkTimeOutAndDateto = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(timeOut, dateTo);

            //bool checkClaasScheduleAvailability = new MyClass.dbClass_admin().checkClassScheduleOnlyTimeAndDate(timeIn, dateFrom, timeOut, dateTo);
            bool checkClaasScheduleAvailability = new MyClass.dbClass_admin().checkClassScheduleOnlyTimeDateDay(timeIn, dateFrom, timeOut, dateTo, day, laboratory);
            #region firstMethod for checking
            //if (checkDateFrom != true && checkDateTo != true)
            //{
            //    available = true;
            //    //Both dateFrom and DateTo is available
            //    if (checkTimeInAndDateTo != true && checktimeInAndDateFrom != true)
            //    {
            //        available = true;
            //        //Both TimeIn in DateTo and DateFrom is available
            //        if (checkTimeOutAndDateFrom == false && checkTimeOutAndDateto == false)
            //        {
            //            //Both TimeOut in DateTo and DateFrom is available
            //            available = true;
            //        }
            //        else
            //        {
            //            //both or either in TimeOut and TimeOut is not available
            //            available = false;
            //        }
            //    }
            //    else
            //    {
            //        //both or either in TimeIn and TimeOut is not available
            //        available = false;
            //    }
            //}
            //else
            //{
            //    //both or either one of the dates are not available
            //    available = false;
            //}
            #endregion

            #region seconMethod for checking
            if (checkClaasScheduleAvailability == true)
            {
                available = true;
            }
            else
            {
                available = false;
            }
            #endregion

            return available;
        }

        //private bool redundant(string facultyName, string subjectTitle, string subjectCode, string computerLab, string dayschedule, DateTime timeIn, DateTime timeOut, DateTime dateFrom, DateTime dateTo)
        //{

        //    bool returnVal = false;

        //    int rowCount = dataGridView_addclassesSchedule.RowCount;

        //    for (int i = 0; i <= rowCount - 1; i++)
        //    {
        //        string tb_facultyName = dataGridView_addclassesSchedule.Rows[i].Cells[1].Value.ToString();
        //        string tb_subjectTitle = dataGridView_addclassesSchedule.Rows[i].Cells[2].Value.ToString();
        //        string tb_subjectCode = dataGridView_addclassesSchedule.Rows[i].Cells[3].Value.ToString();
        //        string tb_computerLab = dataGridView_addclassesSchedule.Rows[i].Cells[4].Value.ToString();
        //        string tb_dayschedule = dataGridView_addclassesSchedule.Rows[i].Cells[5].Value.ToString();
        //        string tb_timeIn = dataGridView_addclassesSchedule.Rows[i].Cells[6].Value.ToString();
        //        string tb_timeOut = dataGridView_addclassesSchedule.Rows[i].Cells[7].Value.ToString();
        //        string tb_dateFrom = dataGridView_addclassesSchedule.Rows[i].Cells[8].Value.ToString();
        //        string tb_dateTo = dataGridView_addclassesSchedule.Rows[i].Cells[9].Value.ToString();


        //        string strDateFrom = dateFrom.ToString("yyyy-MM-dd");
        //        string strDateTo = dateTo.ToString("yyyy-MM-dd");
        //        string strTimeIn = timeIn.ToString("hh:mm tt");
        //        string strTimeOut = timeOut.ToString("hh:mm tt");

        //        if (facultyName.Equals(tb_facultyName) && subjectTitle.Equals(tb_subjectTitle) &&
        //            subjectCode.Equals(tb_subjectCode) && computerLab.Equals(tb_computerLab) &&
        //            dayschedule.Equals(tb_dayschedule) && strTimeIn.Equals(tb_timeIn) &&
        //            strTimeOut.Equals(tb_timeOut) && strDateFrom.Equals(tb_dateFrom) &&
        //            strDateTo.Equals(tb_dateTo))
        //        {
        //            returnVal = true;

        //        }
        //        else
        //        {
        //            returnVal = false;
        //        }

        //        MessageBox.Show(tb_facultyName + "=" + facultyName + " \n" + tb_computerLab + "=" + computerLab + "\n " + tb_subjectTitle + "=" + subjectTitle + "\n" +
        //            tb_subjectCode + "=" + subjectCode + "\n"
        //            + tb_dateFrom + "=" + strDateFrom + "\n" + tb_dateTo + "=" + strDateTo + "\n" + tb_timeIn + "=" + strTimeIn + "\n" + tb_timeOut + "=" + strTimeOut);
        //    }
        //    return returnVal;
        //}

        //private void addSchedule(string id, string facultyname, string subjectTitle, string courseCode, string computerLab,string sem,string term, string sched, DateTime timeIn, DateTime timeOut, DateTime dateFrom, DateTime dateTo)
        //{
        //    //MessageBox.Show("Faculty Name: "+facultyname+" Subject Title: "+subjectTitle+
        //    //    "\nSuvject Code: "+subjectCode+" Computer Laboratory: "+computerLab+
        //    //    "\nSem: "+sem+" Term: "+term+ " From: "+from+ " To: "+to
        //    //    +" Schedule: "+sched);            

        //    //var dateFrom = from.ToString("MM dd yyyy");
        //    //var dateTo = to.ToString("MM dd yyyy");

        //    var InTime = timeIn.ToString("hh:mm tt");
        //    var outTime = timeOut.ToString("hh:mm tt");

        //    var fromDate = dateFrom.ToString("yyyy-MM-dd");
        //    var toDate = dateTo.ToString("yyyy-MM-dd");



        //    string[] row = { id, facultyname, subjectTitle, courseCode, computerLab,sem,term, sched, InTime, outTime, fromDate, toDate };
        //    dataGridView_addclassesSchedule.Rows.Add(row);



        //    /*-- On Progress checking Availabilty of the Schedule--*/
        //    //bool availabilitySched = ScheduleAvailability(fromDate, toDate, InTime, outTime);
        //    //if (availabilitySched == true)
        //    //{
        //    //    string[] row = { id, facultyname, subjectTitle, courseCode, computerLab, sched, InTime, outTime, fromDate, toDate };
        //    //    dataGridView_addclassesSchedule.Rows.Add(row);
        //    //}
        //    //else {
        //    //    MessageBox.Show(this,"Schedule Is Not Available","Already Available",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
        //    //}        
        //}

        #endregion


        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_addToTable_Click(object sender, EventArgs e)
        {
            try
            {
                string daySched = string.Empty;
                /*--CheckBox day Schedule Selection-->*/
                if (checkBox_mon.Checked == true)
                {
                    daySched += "mon" + " ";
                }
                if (checkBox_tue.Checked == true)
                {
                    daySched += "tue" + " ";
                }
                if (checkBox_wed.Checked == true)
                {
                    daySched += "wed" + " ";
                }
                if (checkBox_thu.Checked == true)
                {
                    daySched += "thu" + " ";
                }
                if (checkBox_fri.Checked == true)
                {
                    daySched += "fri" + " ";
                }
                if (checkBox_sat.Checked == true)
                {
                    daySched += "sat" + " ";
                }
                if (checkBox_sun.Checked == true)
                {
                    daySched += "sun" + " ";
                }

                /*--End-->*/

                // Test to divide sched textbox into char
                //String val = String.Empty;
                //String schedDay = textBox_sched.Text;
                bool error = false;
                char[] separator = { ',', ' ' };

                //String[] strList = schedDay.Split(separator);

                //foreach (String s in strList)
                //{
                //    // val += s+" "; 
                //    //val = s.ToLower();
                //    string v = s.ToLower();
                //    string day = string.Empty;
                //    if (v == "m" || v == "t" || v == "w" || v == "th" || v == "f" || v == "s" || v == "su")
                //    {
                //        //val += s + " ";
                //        val += v + " ";
                //    }
                //    else
                //    {
                //        val = "Follow proper format ex. m,t,w,th,f,s,su";
                //        error = true;
                //        break;
                //    }
                //}

                string id = comboBox_facultyName.SelectedValue.ToString();
                string facultyname = comboBox_facultyName.Text;
                string subjectTitle = textBox_subjectTitle.Text;
                string subjectCode = textBox_subjectCode.Text;
                string computerLab = comboBox_computerLab.Text;
                string sem = comboBox_sem.Text;
                string term = comboBox_term.Text;



                DateTime timeIn = dateTimePicker_timeIn.Value;
                DateTime timeOut = dateTimePicker_timeOut.Value;
                DateTime dateFrom = dateTimePicker_dateFrom.Value;
                DateTime dateTo = dateTimePicker_dateTo.Value;



                string sched = daySched;

                if (String.IsNullOrEmpty(facultyname) || String.IsNullOrWhiteSpace(facultyname)
                    || String.IsNullOrEmpty(subjectTitle) || String.IsNullOrWhiteSpace(subjectTitle)
                    || String.IsNullOrEmpty(subjectCode) || String.IsNullOrWhiteSpace(subjectCode)
                    || String.IsNullOrEmpty(computerLab) || String.IsNullOrWhiteSpace(computerLab)
                    || String.IsNullOrEmpty(comboBox_sem.Text) || String.IsNullOrWhiteSpace(comboBox_sem.Text)
                    || String.IsNullOrEmpty(comboBox_term.Text) || String.IsNullOrWhiteSpace(comboBox_term.Text)
                    || String.IsNullOrEmpty(sched) || String.IsNullOrWhiteSpace(sched))
                {
                    MessageBox.Show("All fields must be filled.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {


                    //Check redundant
                    //bool alreadyAdded = redundant(facultyname, subjectTitle, subjectCode, computerLab, sched, timeIn, timeOut, dateFrom, dateTo);



                    if (error == true)
                    {
                        MessageBox.Show(this, daySched, "Somethings Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string[] daysArray = sched.Split(' ').Select(str => str.Trim()).ToArray();

                        /*Add to Table*/
                        if (ScheduleAvailability(dateFrom.ToString("yyyy-MM-dd"), dateTo.ToString("yyyy-MM-dd"),
                            timeIn.ToString("HH:mm"), timeOut.ToString("HH:mm"), computerLab, daysArray) == true)
                        {



                            //addSchedule(id, facultyname, subjectTitle, subjectCode, computerLab,sem,term, sched, timeIn, timeOut, dateFrom, dateTo);
                            ///*Refresh Fields*/
                            ////comboBox_facultyName.Text = string.Empty;
                            ////comboBox_facultyName.Text = string.Empty;
                            ////textBox_subjectTitle.Text = string.Empty;
                            ////textBox_subjectCode.Text = string.Empty;
                            ////comboBox_computerLab.Text = string.Empty;
                            //emptyFields();

                            DialogResult rsult = MessageBox.Show("Are you sure to continue?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (rsult == DialogResult.Yes)
                            {
                                new MyClass.dbClass_admin().registerClassSchedule(id, subjectTitle, subjectCode, computerLab, sem, term, sched, timeIn.ToString("HH:mm"), timeOut.ToString("HH:mm"), dateFrom.ToString("yyyy-MM-dd"), dateTo.ToString("yyyy-MM-dd"));
                                form.refreshView();
                                this.Close();
                            }

                        }
                        else
                        {
                            /*Check Day Schedule by Day and Course code*/


                            /*End*/
                            MessageBox.Show("Schedule is not available", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }


            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //private void button_cofirm_addClassSchedule_Click(object sender, EventArgs e)
        //{
        //    //int countRow = dataGridView_addclassesSchedule.Rows.Count;
        //    string facultyID, subjectTitle, subjectCode=string.Empty, computerLab, sched = string.Empty, datefrom, dateto,sem,term;
        //    try
        //    {


        //        DateTime timeIn, timeOut;

        //        if (countRow <= 0)
        //        {
        //            MessageBox.Show("Table does not have data.");
        //        }
        //        else
        //        {
        //            for (int r = 0; r <= countRow - 1; r++)
        //            {
        //                facultyID = dataGridView_addclassesSchedule.Rows[r].Cells[0].Value.ToString();
        //                subjectTitle = dataGridView_addclassesSchedule.Rows[r].Cells[2].Value.ToString();
        //                subjectCode = dataGridView_addclassesSchedule.Rows[r].Cells[3].Value.ToString();
        //                computerLab = dataGridView_addclassesSchedule.Rows[r].Cells[4].Value.ToString();
        //                sem = dataGridView_addclassesSchedule.Rows[r].Cells[5].Value.ToString();
        //                term = dataGridView_addclassesSchedule.Rows[r].Cells[6].Value.ToString();
        //                sched = dataGridView_addclassesSchedule.Rows[r].Cells[7].Value.ToString();                        
        //                timeIn = DateTime.Parse(dataGridView_addclassesSchedule.Rows[r].Cells[8].Value.ToString());
        //                timeOut = DateTime.Parse(dataGridView_addclassesSchedule.Rows[r].Cells[9].Value.ToString());
        //                datefrom = dataGridView_addclassesSchedule.Rows[r].Cells[10].Value.ToString();
        //                dateto = dataGridView_addclassesSchedule.Rows[r].Cells[11].Value.ToString();



        //                new MyClass.dbClass_admin().registerClassSchedule(facultyID, subjectTitle, subjectCode, computerLab,sem,term, sched, timeIn, timeOut, datefrom, dateto);
        //            }
        //            MessageBox.Show("Successfully Added");
        //            /*--Refresh table of form_classsched--*/
        //            form.refreshView();
        //            this.Close();
        //        }
        //    }
        //    catch (Exception x)
        //    {
        //        MessageBox.Show(x.Message);
        //    }


        //    /*Separate the Day Schedule and Insert it to the db by day and courseCode*/
        //    //char[] separator = { ',', ' ' };

        //    //string[] strList = sched.Split(separator);
        //    //int noOfList = strList.Length;
        //    //Console.WriteLine(strList.Length);
        //    //int countLoop = 0;
        //    //foreach (string s in strList) { 

        //    //    countLoop++;
        //    //    if (countLoop != noOfList - 1)
        //    //    {

        //    //    }
        //    //    else {
        //    //        break;
        //    //    }
        //    //}
        //    //foreach (String s in strList)
        //    //{
        //    //    // val += s+" "; 
        //    //    //val = s.ToLower();
        //    //    string v = s.ToLower();
        //    //    string day = string.Empty;
        //    //    if (v == "m" || v == "t" || v == "w" || v == "th" || v == "f" || v == "s" || v == "su")
        //    //    {
        //    //        //val += s + " ";
        //    //        val += v + " ";
        //    //    }
        //    //    else
        //    //    {
        //    //        val = "Follow proper format ex. m,t,w,th,f,s,su";
        //    //        error = true;
        //    //        break;
        //    //    }
        //    //}
        //    /*End*/



        //}

        //private void button_remove_Click(object sender, EventArgs e)
        //{
        //    //Remove schedule from the table
        //    try
        //    {
        //        int selectedRowIndex = dataGridView_addclassesSchedule.CurrentRow.Index;
        //        dataGridView_addclassesSchedule.Rows.RemoveAt(selectedRowIndex);

        //        button_remove.Enabled = false;
        //        if (button_remove.Enabled == false)
        //        {
        //            buttonRemoveDefaultAppearance();
        //        }
        //        Console.WriteLine(selectedRowIndex.ToString());
        //    }
        //    catch (Exception x)
        //    {
        //        MessageBox.Show(x.Message);
        //    }


        //}

        //private void dataGridView_addclassesSchedule_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    //When cell is click button remove will be enabled
        //    //MessageBox.Show(dataGridView_addclassesSchedule.Rows.Count.ToString());
        //    if (dataGridView_addclassesSchedule.Rows.Count == 0)
        //    {

        //    }
        //    else
        //    {
        //        button_remove.Enabled = true;
        //        if (button_remove.Enabled == true)
        //        {
        //            buttonRemoveEnabledAppearance();
        //        }
        //    }

        //}

        private void dateTimePicker_timeIn_ValueChanged(object sender, EventArgs e)
        {

        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void textBox_subjectCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsNumber(pressed) && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }


        #region Button Appearance
        private void button_addToTable_MouseEnter(object sender, EventArgs e)
        {
            this.button_addToTable.ForeColor = Color.White;
            this.button_addToTable.BackColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            button_addToTable.Image = Resources.addWhite;

        }

        private void button_addToTable_MouseLeave(object sender, EventArgs e)
        {
            this.button_addToTable.ForeColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            //this.button_addToTable.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            this.button_addToTable.BackColor = Color.White;
            button_addToTable.Image = Resources.addRed;
        }

        private void buttonRemoveDefaultAppearance()
        {
            this.button_remove.BackColor = Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.button_remove.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.button_remove.ForeColor = Color.White;
        }
        private void buttonRemoveEnabledAppearance()
        {
            this.button_remove.ForeColor = Color.White;
            this.button_remove.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_remove.BackColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));

        }
        #endregion

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void panel2_Paint( object sender, PaintEventArgs e )
        {

        }

        private void labelClose_Click( object sender, EventArgs e )
        {

        }

        private void label7_Click( object sender, EventArgs e )
        {

        }

        private void panel1_Paint( object sender, PaintEventArgs e )
        {

        }

        private void comboBox_term_SelectedIndexChanged( object sender, EventArgs e )
        {

        }

        private void label16_Click( object sender, EventArgs e )
        {

        }

        private void comboBox_sem_SelectedIndexChanged( object sender, EventArgs e )
        {

        }

        private void label14_Click( object sender, EventArgs e )
        {

        }

        private void checkBox_sun_CheckedChanged( object sender, EventArgs e )
        {

        }

        private void checkBox_sat_CheckedChanged( object sender, EventArgs e )
        {

        }

        private void checkBox_fri_CheckedChanged( object sender, EventArgs e )
        {

        }

        private void checkBox_thu_CheckedChanged( object sender, EventArgs e )
        {

        }

        private void checkBox_wed_CheckedChanged( object sender, EventArgs e )
        {

        }

        private void checkBox_tue_CheckedChanged( object sender, EventArgs e )
        {

        }

        private void checkBox_mon_CheckedChanged( object sender, EventArgs e )
        {

        }

        private void panel7_Paint( object sender, PaintEventArgs e )
        {

        }

        private void panel4_Paint( object sender, PaintEventArgs e )
        {

        }

        private void label15_Click( object sender, EventArgs e )
        {

        }

        private void label5_Click( object sender, EventArgs e )
        {

        }

        private void label6_Click( object sender, EventArgs e )
        {

        }

        private void label9_Click( object sender, EventArgs e )
        {

        }

        private void button_remove_Click( object sender, EventArgs e )
        {

        }

        private void label12_Click( object sender, EventArgs e )
        {

        }

        private void textBox_subjectTitle_TextChanged( object sender, EventArgs e )
        {

        }

        private void label13_Click( object sender, EventArgs e )
        {

        }

        private void comboBox_computerLab_SelectedIndexChanged( object sender, EventArgs e )
        {

        }

        private void label11_Click( object sender, EventArgs e )
        {

        }

        private void label10_Click( object sender, EventArgs e )
        {

        }

        private void label8_Click( object sender, EventArgs e )
        {

        }

        private void dateTimePicker_dateTo_ValueChanged( object sender, EventArgs e )
        {

        }

        private void panel6_Paint( object sender, PaintEventArgs e )
        {

        }

        private void dateTimePicker_dateFrom_ValueChanged( object sender, EventArgs e )
        {

        }

        private void button_cofirm_addClassSchedule_Click( object sender, EventArgs e )
        {

        }

        private void dateTimePicker_timeOut_ValueChanged( object sender, EventArgs e )
        {

        }

        private void label3_Click( object sender, EventArgs e )
        {

        }

        private void label2_Click( object sender, EventArgs e )
        {

        }

        private void label4_Click( object sender, EventArgs e )
        {

        }

        private void textBox_subjectCode_TextChanged( object sender, EventArgs e )
        {

        }

        private void comboBox_facultyName_SelectedIndexChanged( object sender, EventArgs e )
        {

        }

        private void label1_Click( object sender, EventArgs e )
        {

        }

        private void comboBox_facultyName_KeyPress(object sender, KeyPressEventArgs e)
        {
         
        }
    }
}

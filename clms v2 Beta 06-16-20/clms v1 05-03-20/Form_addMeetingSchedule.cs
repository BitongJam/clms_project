using clms_v1_05_03_20.Properties;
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
    public partial class Form_addMeetingSchedule : Form
    {
        private readonly form_meetingSchedule formMeet;
        public Form_addMeetingSchedule(form_meetingSchedule frm)
        {
            InitializeComponent();
            formMeet = frm;
        }
        #region Created Methods
        bool checkDateTimePicker(DateTimePicker datepicker)
        {
            bool possible = true;
            if (datepicker.Value < DateTime.Now.AddDays(3))
            {
                MessageBox.Show("Date You Pick Does not allowed it must be 3 days before the current Date.", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                possible = false;
            }
            return possible;
        }

        void Schedule(string facultyName, DateTime dateFrom, DateTime dateTo, DateTime timeIn, DateTime timeOut, string course, string colDpt, string laboratory, string purpose)
        {

            string strDateFrom = dateFrom.ToString("yyyy-MM-dd");
            string strDateTo = dateTo.ToString("yyyy-MM-dd");
            string strTimeIn = timeIn.ToString("HH:mm:ss");
            string strTimeOut = timeOut.ToString("HH:mm:ss");
            string[] row = { facultyName, strDateFrom, strDateTo, strTimeIn, strTimeOut, course, colDpt, laboratory, purpose };
            // dataGridView_addMeetingSchedule.Rows.Add(row);
        }

        bool checkScheduleIfAvailable(DateTime dateFrom, DateTime dateTo, DateTime timeIn, DateTime timeOut, string laboratory)
        {
            bool available = false;
            bool checkClassSched = new MyClass.dbClass_admin().checkClassScheduleOnlyTimeAndDate(dateFrom.ToString("yyyy-MM-dd"), dateTo.ToString("yyyy-MM-dd"), timeIn.ToString("HH:mm"), timeOut.ToString("HH:mm"),laboratory);
            bool checkMeetingSched = new MyClass.dbClass_admin().checkMeetingScheduleOnlyTimeAndDate(dateFrom.ToString("yyyy-MM-dd"), dateTo.ToString("yyyy-MM-dd"), timeIn.ToString("HH:mm"), timeOut.ToString("HH:mm"), laboratory);

            if (checkClassSched == true && checkMeetingSched == true)
            {
                /*Schedule is Available*/
                available = true;
            }
            else
            {


                /*Not Available*/
                available = false;

                /*It will allow to override this schedule if you click 'Yes'*/
                if (checkClassSched == false || checkMeetingSched == false)
                {
                    DialogResult res = MessageBox.Show("Do you want to ovverride this schedule?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (res == DialogResult.Yes)
                    {
                        available = true;
                    }
                }
            }
            return available;
        }


        #endregion
        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_add_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(comboBox_facultyName.Text) && !string.IsNullOrWhiteSpace(comboBox_facultyName.Text) &&
                !string.IsNullOrEmpty(comboBox_computerLab.Text) && !string.IsNullOrWhiteSpace(comboBox_computerLab.Text) &&
                !string.IsNullOrEmpty(textBox_subectTitle.Text) && !string.IsNullOrWhiteSpace(textBox_subectTitle.Text) &&
                !string.IsNullOrEmpty(textBox_coldpt.Text) && !string.IsNullOrWhiteSpace(textBox_coldpt.Text))
            {

                if (checkDateTimePicker(dateTimePicker_dateFrom) == true)
                {
                    if (checkDateTimePicker(dateTimePicker_dateTo) == true)
                    {
                        //method that check if it is available date and time
                        string facultyName, sbjTitle, colDpt, laboratory, purpose;
                        DateTime dateFrom, dateTo, timeIn, timeOut;
                        try
                        {
                            facultyName = comboBox_facultyName.Text;
                            dateFrom = dateTimePicker_dateFrom.Value;
                            dateTo = dateTimePicker_dateTo.Value;
                            timeIn = dateTimePicker_timeIn.Value;
                            timeOut = dateTimePicker_timeOut.Value;
                            sbjTitle = textBox_subectTitle.Text;
                            colDpt = textBox_coldpt.Text;
                            laboratory = comboBox_computerLab.Text;
                            purpose = textBox_purpose.Text;

                            //scheduleCheckinIfAvailable();
                            bool available = checkScheduleIfAvailable(dateFrom, dateTo, timeIn, timeOut, laboratory);
                            Console.WriteLine("Schedule Available: " + available);

                            if (available == true)
                            {
                                new MyClass.dbClass_admin().registerMeetingSchedule(facultyName, dateFrom.ToString("yyyy-MM-dd"), dateTo.ToString("yyyy-MM-dd")
                                    , timeIn.ToString("HH:mm"), timeOut.ToString("HH:mm"), sbjTitle, colDpt, laboratory, purpose);

                                /* Refresh the table of Form meeting Schedule after adding a data in the database*/
                                formMeet.refreshTable();

                                DialogResult result = MessageBox.Show("Do you want to add another Meeting Schedule?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                if (result == DialogResult.Yes)
                                {
                                    new Form_addMeetingSchedule(formMeet).Show();
                                    this.Close();
                                }
                                else
                                {
                                    this.Close();
                                }
                            }
                            else
                            {

                                MessageBox.Show("Computer Laboratory has already had a schedule Date and Time you choose", "Already had a schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }


                        }
                        catch (Exception x)
                        {
                            MessageBox.Show(x.Message);
                        }
                    }
                    else
                    {
                        MessageBox.Show("DateTimePicker To must be after 3days or more in Current Day", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("DateTimePicker From must be after 3days or more in Current Day", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("All fields must be filled completely.", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }


        private void Form_addMeetingSchedule_Load(object sender, EventArgs e)
        {
            //Load Combobox Laboratory
            comboBox_computerLab.DisplayMember = "name";
            comboBox_computerLab.DataSource = new MyClass.dbClass_admin().displayAllLaboratory();

            //Date Time Purpose          
            dateTimePicker_timeIn.Format = DateTimePickerFormat.Custom;
            dateTimePicker_timeIn.CustomFormat = "hh:mm tt";
            dateTimePicker_timeIn.ShowUpDown = true;
            dateTimePicker_timeOut.Format = DateTimePickerFormat.Custom;
            dateTimePicker_timeOut.CustomFormat = "hh:mm tt";
            dateTimePicker_timeOut.ShowUpDown = true;
            dateTimePicker_dateFrom.MinDate = DateTime.Now;
            dateTimePicker_dateFrom.Value = DateTime.Now;
            dateTimePicker_dateTo.MinDate = DateTime.Now;
            dateTimePicker_dateTo.Value = DateTime.Now;

            //Load Combobox faculty
            comboBox_facultyName.DisplayMember = "name";
            comboBox_facultyName.DataSource = new MyClass.dbClass_admin().displayAllFacultyAccount();
        }

        //private void scheduleCheckinIfAvailable()
        //{
        //    //Add fields to the Row Datagridview
        //    string facultyName = comboBox_facultyName.Text;
        //    string subjectTitle = textBox_subectTitle.Text;
        //    string comLab = comboBox_computerLab.Text;
        //    string coldpt = textBox_coldpt.Text;
        //    DateTime dateFrom = dateTimePicker_dateFrom.Value;
        //    DateTime dateTo = dateTimePicker_dateTo.Value;
        //    DateTime timeIn = dateTimePicker_timeIn.Value;
        //    DateTime timeOut = dateTimePicker_timeOut.Value;
        //    string purpose = textBox_purpose.Text;

        //    if (facultyName == string.Empty || subjectTitle == string.Empty || comLab == string.Empty || coldpt == string.Empty)
        //    {
        //        //Can't add 
        //        MessageBox.Show("All fields must be filled.");
        //    }
        //    else
        //    {


        //        bool alreadyadded = rendundant(facultyName, dateFrom, dateTo, timeIn, timeOut, subjectTitle, coldpt, comLab);
        //        if (alreadyadded == true)
        //        {
        //            MessageBox.Show("Already Added!");
        //        }
        //        else
        //        {
        //            /* Current Main Function--*/
        //            //bool classAvailable = false;
        //            //bool meetingAvailable = false;

        //            //bool datefromAvailability = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableDate(dateTimePicker_dateFrom.Value.ToString("yyyy-MM-dd"));
        //            //bool dateToAvailability = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableDate(dateTimePicker_dateTo.Value.ToString("yyyy-MM-dd"));

        //            //bool timeInAvailability1 = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeIn.Value.ToString("HH:mm"), dateTimePicker_dateFrom.Value.ToString("yyyy-MM-dd"));
        //            //bool timeInAvailability2 = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeIn.Value.ToString("HH:mm"), dateTimePicker_dateTo.Value.ToString("yyyy-MM-dd"));
        //            /* End Current Main Function--*/

        //            /*-- On Test--*/

        //            /*--End On Test--*/

        //            //bool timeOutAvailability1 = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeOut.Value.ToString("HH:mm"), dateTimePicker_dateFrom.Value.ToString("yyyy-MM-dd"));
        //            //bool timeOutAvailability2 = new MyClass.dbClass_admin().checkIfClassScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeOut.Value.ToString("HH:mm"), dateTimePicker_dateTo.Value.ToString("yyyy-MM-dd"));
        //            ////Class Schedule check
        //            #region check in class

        //            //if (datefromAvailability == false && dateToAvailability == false)
        //            //{
        //            //    //Available
        //            //    classAvailable = true;
        //            //}
        //            //else
        //            //{
        //            //    //Not Available
        //            //    classAvailable = false;
        //            //    //check if time is available
        //            //    if (timeInAvailability1 == false && timeInAvailability2 == false && timeOutAvailability1 == false && timeOutAvailability2 == false)
        //            //    {
        //            //        //
        //            //        classAvailable = true;
        //            //    }
        //            //    else
        //            //    {
        //            //        //Not Available
        //            //        classAvailable = false;
        //            //    }
        //            //}


        //            #endregion

        //            /*--Meeting Sched check--*/

        //            #region check in meeting
        //            //datefromAvailability = new MyClass.dbClass_admin().checkIfMeetingScheduleisAvailableDate(dateTimePicker_dateFrom.Value.ToString("yyyy-MM-dd"));
        //            //dateToAvailability = new MyClass.dbClass_admin().checkIfMeetingScheduleisAvailableDate(dateTimePicker_dateTo.Value.ToString("yyyy-MM-dd"));

        //            //timeInAvailability1 = new MyClass.dbClass_admin().checkIfMeetingScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeIn.Value.ToString("HH:mm"), dateTimePicker_dateFrom.Value.ToString("yyyy-MM-dd"));
        //            //timeInAvailability2 = new MyClass.dbClass_admin().checkIfMeetingScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeIn.Value.ToString("HH:mm"), dateTimePicker_dateTo.Value.ToString("yyyy-MM-dd"));


        //            //timeOutAvailability1 = new MyClass.dbClass_admin().checkIfMeetingScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeOut.Value.ToString("HH:mm"), dateTimePicker_dateFrom.Value.ToString("yyyy-MM-dd"));
        //            //timeOutAvailability2 = new MyClass.dbClass_admin().checkIfMeetingScheduleIsAvailableTimeInDateSelected(dateTimePicker_timeOut.Value.ToString("HH:mm"), dateTimePicker_dateTo.Value.ToString("yyyy-MM-dd"));

        //            //if (datefromAvailability == false && dateToAvailability == false)
        //            //{
        //            //    //Available
        //            //    meetingAvailable = true;
        //            //}
        //            //else
        //            //{
        //            //    //Not Available
        //            //    meetingAvailable = false;
        //            //    //check if time is available
        //            //    if (timeInAvailability1 == false && timeInAvailability2 == false && timeOutAvailability1 == false && timeOutAvailability2 == false)
        //            //    {
        //            //        //
        //            //        meetingAvailable = true;
        //            //    }
        //            //    else
        //            //    {
        //            //        //Not Available
        //            //        meetingAvailable = false;
        //            //    }
        //            //}


        //            #endregion

        //            //add to table if available -- true
        //            //if (classAvailable == true && meetingAvailable == true)
        //            if (checkClassSched == true && checkMeetingSched == true)
        //            {
        //                Schedule(facultyName, dateFrom, dateTo, timeIn, timeOut, subjectTitle, coldpt, comLab, purpose);
        //                //Empty fields if successfully added to the table
        //                comboBox_facultyName.Text = string.Empty;
        //                comboBox_computerLab.Text = string.Empty;
        //                textBox_coldpt.Text = string.Empty;
        //                textBox_subectTitle.Text = string.Empty;
        //                textBox_purpose.Text = string.Empty;

        //            }else
        //            {
        //                MessageBox.Show("Schedule is not Available","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
        //            }
        //        }

        //    }
        //}

        //private bool rendundant(string facultyName, DateTime dateFrom, DateTime dateTo, DateTime timeIn, DateTime timeOut, string course, string colDpt, string laboratory)
        //{
        //    bool exist = false;
        //    string strDateFrom = dateFrom.ToString("yyyy-MM-dd");
        //    string strDateTo = dateTo.ToString("yyyy-MM-dd"); ;
        //    string strTimeIn = timeIn.ToString("hh:mm tt");
        //    string strTimeOut = timeOut.ToString("hh:mm tt");

        //    //int rowCount = dataGridView_addMeetingSchedule.RowCount;
        //    for (int i = 0; i <= rowCount - 1; i++)
        //    {
        //        string tb_facultyName = dataGridView_addMeetingSchedule.Rows[i].Cells[0].Value.ToString();
        //        string tb_dateFrom = dataGridView_addMeetingSchedule.Rows[i].Cells[1].Value.ToString();
        //        string tb_dateTo = dataGridView_addMeetingSchedule.Rows[i].Cells[2].Value.ToString();
        //        string tb_timeIn = dataGridView_addMeetingSchedule.Rows[i].Cells[3].Value.ToString();
        //        string tb_timeOut = dataGridView_addMeetingSchedule.Rows[i].Cells[4].Value.ToString();
        //        string tb_course = dataGridView_addMeetingSchedule.Rows[i].Cells[5].Value.ToString();
        //        string tb_colDpt = dataGridView_addMeetingSchedule.Rows[i].Cells[6].Value.ToString();
        //        string tb_laboratory = dataGridView_addMeetingSchedule.Rows[i].Cells[7].Value.ToString();
        //        //string tb_purpose = dataGridView_addMeetingSchedule.Rows[i].Cells[8].Value.ToString();

        //        MessageBox.Show(tb_facultyName +"="+ facultyName+", "+tb_dateFrom +"="+strDateFrom+", "+
        //            tb_dateTo + "=" + strDateTo + ", " + tb_timeIn + "=" + strTimeIn + ", " +
        //            tb_timeOut + "=" + strTimeOut + ", " + tb_course + "=" + course + ", " +
        //            tb_colDpt + "=" + colDpt + ", " + tb_laboratory + "=" + laboratory + ", " +
        //            tb_colDpt + "=" + colDpt);

        //        if (tb_facultyName.Equals(facultyName) && tb_dateFrom.Equals(strDateFrom) && tb_dateTo.Equals(strDateTo) &&
        //            tb_timeIn.Equals(strTimeIn) && tb_timeOut.Equals(strTimeOut) && tb_course.Equals(course) &&
        //            tb_colDpt.Equals(colDpt) && tb_laboratory.Equals(laboratory))
        //        {
        //            exist = true;
        //            break;
        //        }
        //        else {
        //            exist = false;
        //        }
        //    }
        //    return exist;

        //}

        private void dataGridView_addMeetingSchedule_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //int count = dataGridView_addMeetingSchedule.Rows.Count;
            //if (count > 0)
            //{
            //    button_remove.Enabled = true;
            //    if ( button_remove.Enabled == true )
            //    {
            //        buttonRemoveEnabledAppearance();
            //    }
            //}
        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void textBox_coldpt_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsLetter(pressed) && pressed != (char)Keys.Space && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }

        }

        #region Button Appearance
        private void button_add_MouseEnter(object sender, EventArgs e)
        {
            this.button_add.ForeColor = Color.White;
            this.button_add.BackColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            button_add.Image = Resources.addWhite;
        }

        private void button_add_MouseLeave(object sender, EventArgs e)
        {
            this.button_add.ForeColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            //this.button_addToTable.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            this.button_add.BackColor = Color.White;
            button_add.Image = Resources.addRed;
        }

        //private void buttonRemoveDefaultAppearance()
        //{
        //    this.button_remove.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
        //    this.button_remove.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
        //    this.button_remove.ForeColor = Color.White;
        //}
        //private void buttonRemoveEnabledAppearance()
        //{
        //    this.button_remove.ForeColor = Color.White;
        //    this.button_remove.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
        //    this.button_remove.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
        //}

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

        private void dateTimePicker_dateFrom_CloseUp(object sender, EventArgs e)
        {
            checkDateTimePicker(dateTimePicker_dateFrom);
        }

        private void dateTimePicker_dateTo_CloseUp(object sender, EventArgs e)
        {
            checkDateTimePicker(dateTimePicker_dateTo);
        }
    }
}

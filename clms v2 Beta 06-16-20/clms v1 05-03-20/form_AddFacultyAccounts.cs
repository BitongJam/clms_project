using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using MySql.Data.Entity;
using clms_v1_05_03_20.MyClass;
using MySql.Data.MySqlClient;

namespace clms_v1_05_03_20
{
    public partial class form_AddFacultyAccounts : Form
    {
        private readonly form_facultyAccounts form = new form_facultyAccounts();
        public form_AddFacultyAccounts(form_facultyAccounts frm)
        {
            InitializeComponent();
            form = frm;
        }

        private void loadDepartmentName()
        {
            this.Refresh();
            comboBox_Department.DisplayMember = "name";
            comboBox_Department.DataSource = new MyClass.dbClass_admin().displayAllDepartmentName();

        }

        private void resetFields()
        {
            textBox_fullName.Text = string.Empty;
            textBox_IdNumber.Text = string.Empty;
            textBox_postion.Text = string.Empty;
            textBox_RfidCode.Text = string.Empty;
            comboBox_Department.Text = string.Empty;
        }

        private void Confirmation_AddingAccount(string type, string RfidCode, string Idnumber, string Fullname, string status, string department, string Position)
        {
            MessageBox.Show("RFID Code: " + RfidCode + "\n" + "ID Number: " + Idnumber + "\n" + "Name: " + Fullname + "\n" +
                "Type: " + type + "\n" + "Status: " + status + "\n" + "Department: " + department + "\n" + "Position: " + Position,
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            string name, idnumber, position, department, rfid;
            name = textBox_fullName.Text;
            idnumber = textBox_IdNumber.Text;
            position = textBox_postion.Text;
            department = comboBox_Department.Text;
            rfid = textBox_RfidCode.Text;
            //addFormFacultyToDatagrid();

            try
            {

                //Check Fields if null 
                if (!string.IsNullOrEmpty(name) && !string.IsNullOrWhiteSpace(name)
                    && !string.IsNullOrEmpty(idnumber) && !string.IsNullOrWhiteSpace(idnumber)
                    && !string.IsNullOrEmpty(position) && !string.IsNullOrWhiteSpace(position)
                    && !string.IsNullOrEmpty(department) && !string.IsNullOrWhiteSpace(department)
                    && !string.IsNullOrEmpty(rfid) && !string.IsNullOrWhiteSpace(rfid))
                {
                    DialogResult result = MessageBox.Show("Are you sure you want to add this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        new MyClass.dbClass_admin().registerFacultyAccount(name, idnumber, position, department, rfid);

                        result = MessageBox.Show("Would you like to add new record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.No)
                        {
                            form.viewFacultyAccount();
                            MessageBox.Show("New record has been successfully added", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();

                        }
                        else
                        {
                            resetFields();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("All fields must be filled.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show("Thrown Exceptions: "+x.Message,"ERROR",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_AddDepartment_Click(object sender, EventArgs e)
        {
                
            if (Application.OpenForms["Form_AddDepartment"] == null)
            {
                new Form_AddDepartment().Show();
                Console.WriteLine("not already Open");

            }
            else
            {
                Console.WriteLine("already Open");
            }

        }



        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            form.viewFacultyAccount();
            this.Close();
        }


        //-------------------------------------
        private void addFormFacultyToDatagrid()
        {

            string fullName = textBox_fullName.Text;

            //string fullname = lastname + ", " + firstname + " " + middlename;

            string idnum = textBox_IdNumber.Text;
            string position = textBox_postion.Text;
            string department = comboBox_Department.Text;
            string rfidtagcode = textBox_RfidCode.Text;

            if (String.Compare(fullName, "") == 0 || String.Compare(idnum, "") == 0 ||
                String.Compare(department, "") == 0 || String.Compare(rfidtagcode, "") == 0)
            {
                MessageBox.Show("Required to fill all fields");
            }
            else
            {
                String[] row = { idnum, fullName, position, department, rfidtagcode };
                //dataGridView_addfacultydisplay.Rows.Add(row);

                //Empty all Fields when successfully add to the table
                textBox_fullName.Text = string.Empty;
                textBox_IdNumber.Text = string.Empty;
                textBox_postion.Text = string.Empty;
                comboBox_Department.Text = string.Empty;
                textBox_RfidCode.Text = string.Empty;
            }


        }



        private void button_confirmaddfaculty_Click(object sender, EventArgs e)
        {
            //Do Something or Delete
        }

        private void button_RfidScan_Click(object sender, EventArgs e)
        {
            //Do Something or Delete
        }


        private void form_AddFacultyAccounts_Load(object sender, EventArgs e)
        {
            this.BringToFront();
            loadDepartmentName();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadDepartmentName();
        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }



        private void textBox_IdNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (e.KeyChar != (char)Keys.Back && !char.IsLetterOrDigit(pressed))
            {
                e.Handled = true;
            }
        }

        private void textBox_fullName_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsWhiteSpace(pressed) && !char.IsLetter(pressed) && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox_postion_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsWhiteSpace(pressed) && !char.IsLetter(pressed) && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void buttonRfidMouseEnter(object sender, EventArgs e)
        {
            labelRfidCode.Visible = true;
        }

        private void buttonRfidMouseLeave(object sender, EventArgs e)
        {
            labelRfidCode.Visible = false;
        }

        private void buttonAddDepartmentMouseEnter(object sender, EventArgs e)
        {
            labelAddDepartment.Visible = true;
        }

        private void buttonAddDepartmentMouseLeave(object sender, EventArgs e)
        {
            labelAddDepartment.Visible = false;
        }

        private void button1MouseEnter(object sender, EventArgs e)
        {
            labelRefresh.Visible = true;
        }

        private void button1MouseLeave(object sender, EventArgs e)
        {
            labelRefresh.Visible = false;
        }

        private void panel1_MouseMove( object sender, MouseEventArgs e )
        {
            if ( e.Button == MouseButtons.Left )
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;
        private void panel1_MouseDown( object sender, MouseEventArgs e )
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void pictureBoxRfid_Click(object sender, EventArgs e)
        {
            pictureBoxRfid.Image = Properties.Resources.rfid1x;
            string rfidtag = new ArduinoRFID().Readdata();
            pictureBoxRfid.Image = Properties.Resources.rfid1;
            textBox_RfidCode.Text = rfidtag;

        }
    }
}
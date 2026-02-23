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
    public partial class Form_StationRegistration : Form
    {
        public Form_StationRegistration()
        {
            InitializeComponent();
        }

        private void Form_StationRegistration_Load(object sender, EventArgs e)
        {
            //Load Combobox Computer Laboratory
            comboBox_comLabName.DisplayMember = "name";
            comboBox_comLabName.DataSource = new dbclass_student().displayComputerLaboratoryName();

            /*real mac*/
            textBox_macAddress.Text = Program.macAddress;

        }

        private void button_register_Click(object sender, EventArgs e)
        {
            string macAddress = textBox_macAddress.Text;
            string labNumber = comboBox_comLabName.Text;
            string pcname = textBox_pcName.Text;



            try
            {

                if (String.IsNullOrEmpty(macAddress) || String.IsNullOrEmpty(macAddress)
                    || String.IsNullOrEmpty(labNumber) || String.IsNullOrEmpty(labNumber)
                    || String.IsNullOrEmpty(pcname) || String.IsNullOrEmpty(pcname))
                {
                    MessageBox.Show("Make sure all fields are not null");
                }
                else
                {
                    if (new dbclass_student().checkRegisterUnit(labNumber, pcname) == true)
                    {
                        new dbclass_student().registerUnitStudent(macAddress, labNumber, pcname);
                        MessageBox.Show("Unit Registerd Successfully");
                        new form_screenlock().Show();
                        this.Hide();
                    }
                    else
                    {

                        MessageBox.Show("The PC Name Already Exist", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }

            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }




        }

        private void button_minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to exit?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                //MessageBox.Show("Good Bye", "Good bye");
                //this.Hide();
                //new Form_login().Show();
                Application.Exit();
            }
        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
    }
}

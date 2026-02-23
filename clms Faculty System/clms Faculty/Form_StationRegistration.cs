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
    public partial class Form_StationRegistration : Form
    {
        public Form_StationRegistration()
        {
            InitializeComponent();
        }

        private void Form_StationRegistration_Load(object sender, EventArgs e)
        {
            //Get Unit Mac Address
            textBox_macAddress.Text = Program.macAddress;

            //Load Items and Value in Computer Lab
            comboBox_labNumber.DisplayMember = "name";
            comboBox_labNumber.DataSource = new MyClasses.dbclass_faculty().displayAllLabName();
        }

        private void button_register_Click(object sender, EventArgs e)
        {
            string macAddress = textBox_macAddress.Text;
            string labNumber = comboBox_labNumber.Text;
            string pcName = textBox_pcName.Text;

            if (new MyClasses.dbclass_faculty().checkRegisterUnit(labNumber, pcName) == true)
            {
                //Register Faculty
                new MyClasses.dbclass_faculty().registerUnit(macAddress, labNumber, pcName);

                new Form_Screenlock().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("PC Name Already Exist", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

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

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

    }
}

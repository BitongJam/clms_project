using clms_v1_05_03_20.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20
{
    public partial class Form_login : Form
    {
        public static string Fname;
        public static string id;
        public static string usrnme;
        public Form_login()
        {
            InitializeComponent();
           
        }

        private static string EncryptPass(string password)
        {
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                UTF8Encoding utf8 = new UTF8Encoding();
                byte[] data = md5.ComputeHash(utf8.GetBytes(password));
                return Convert.ToBase64String(data);
            }
        }

        #region created Methods
        private void login()
        {

            string username = textBox_username.Text;
            string password = textBox_password.Text;
            bool ifExist = new MyClass.dbClass_admin().checkIfAdminAcctExist(username, EncryptPass(password));

            if (ifExist == true)
            {
                string name = new MyClass.dbClass_admin().returnAdminName(username, password);
                Fname = name;
                id = new MyClass.dbClass_admin().returnAdminID(username, password);
                usrnme = username;
                Form_main fm = new Form_main();
                fm.Show();
                this.Hide();
            }
            else
            {
                //Do Something
                MessageBox.Show("You have entered your password or account name incorrectly, Please try again.", "Account mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
           
        }
        #endregion


        private void btnClose_login_form_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void labelMinimize_login_form_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized; 
        }

        private void btnLogin_login_form_Click(object sender, EventArgs e)
        {
            login();
        }

       
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
            //this.Close();
        }

        private void Form_login_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult diaRes = MessageBox.Show("Are you sure you want to close this program?", "Closing the application", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            //switch (diaRes)
            //{
            //    case DialogResult.Yes:            
            //        break;

            //    case DialogResult.No:
            //        e.Cancel = true;
            //        break;

            //}
            if (diaRes == DialogResult.No) {
                e.Cancel = true;
            }
        }

        private void picBox_showPassword_MouseEnter(object sender, EventArgs e)
        {
            label_showPassword.Show();
        }

        private void picBox_showPassword_MouseLeave(object sender, EventArgs e)
        {
            label_showPassword.Hide();
        }

        private void picBox_showPassword_Click(object sender, EventArgs e)
        {
            if (textBox_password.PasswordChar == '*')
            {
                picBox_showPassword.Image = Resources.eye_20;
                textBox_password.PasswordChar = '\0';
                label_showPassword.Text = "hide password";

            }
            else if (textBox_password.PasswordChar == '\0')
            {
                picBox_showPassword.Image = Resources.eye_cancel_20;
                textBox_password.PasswordChar = '*';
                label_showPassword.Text = "show password";
            }
        }

        private void panel_login_form_inputDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel_login_form_formBorderStyle_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;
        private void panel_login_form_formBorderStyle_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void txtUsernameEnter(object sender, EventArgs e)
        {
            if (textBox_username.Text.Equals(@"Username"))
            {
                textBox_username.Text = "";
                textBox_username.ForeColor = Color.White;
                panel5.BackColor = Color.White;
            }
        }

        private void txtUsernameLeave(object sender, EventArgs e)
        {
            if (textBox_username.Text.Equals(""))
            {
                textBox_username.Text = @"Username";
                textBox_username.ForeColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
                panel5.BackColor= Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            }
        }

        private void txtPasswordEnter(object sender, EventArgs e)
        {
            if (textBox_password.Text.Equals(@"Password"))
            {
                textBox_password.Text = "";
                textBox_password.ForeColor = Color.White;
                panel6.BackColor = Color.White;
            }
        }

        private void txtPasswordLeave(object sender, EventArgs e)
        {
            if (textBox_password.Text.Equals(""))
            {
                textBox_password.Text = @"Password";
                textBox_password.ForeColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
                panel6.BackColor=BackColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void linkLabel_registerAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Form_StationRegistration().Show();
            this.Hide();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_v1_05_03_20.MyClass;
using clms_v1_05_03_20.Properties;

namespace clms_v1_05_03_20
{
    public partial class Form_AdminAccount : Form
    {
        public static string primaryAdminID;

        public static string name, id, password,username;
        
        public Form_AdminAccount()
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

        #region UI Design
        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        private void checkBox_edit_CheckedChanged(object sender, EventArgs e)

        {
            //    if (checkBox_edit.Checked == true)
            //    {


            //        textBox_username.Enabled = true;

            //        label7.Visible = true;
            //        textBox_oldPass.Visible = true;
            //        pictureBox_showoldPass.Visible = true;

            //        label5.Enabled = true;
            //        textBox_newPass.Enabled = true;
            //        textBox_confirPss.Enabled = true;
            //        button_personalInfo.Enabled = true;

            //        label6.Enabled = true;
            //        textBox_confirPss.Enabled = true;
            //        picBox_showConfirmPass.Enabled = true;
            //        picBox_showNewPass.Enabled = true;

            //    }
            //    else {

            //        textBox_username.Enabled = false;

            //        label7.Visible = false;
            //        textBox_oldPass.Visible = false;
            //        pictureBox_showoldPass.Visible = false;

            //        label5.Enabled = false;
            //        textBox_newPass.Enabled = false;
            //        textBox_confirPss.Enabled = false;
            //        button_personalInfo.Enabled = false;

            //        label6.Enabled = false;
            //        textBox_confirPss.Enabled = false;
            //        picBox_showConfirmPass.Enabled = false;
            //        picBox_showNewPass.Enabled = false;



            //    }
        }

        public void loadAdminAccount() {
         
            try
            {
                foreach (DataRow row in new dbClass_admin().returnAdminDetailss(Form_login.usrnme).Rows)
                {
                    

                    primaryAdminID = row["unqCode"].ToString();
                    name = row["name"].ToString();
                    id = row["id"].ToString();
                    password = row["password"].ToString();
                    username = row["cast(username as char)"].ToString();

                
                }
            }
            catch (MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show("MySql Query Promblem: " + x.Message);
            }
            catch (Exception x)
            {
                MessageBox.Show("Application Problem: " + x.Message);
            }

        }

        private void Form_AdminAccount_Load(object sender, EventArgs e)
        {
            loadAdminAccount();
        }

        private void button_updateAccnt_Click(object sender, EventArgs e)
        {
            //string name, id, username, newpassword,oldpass;
            //try
            //{
            //    DialogResult rslt = MessageBox.Show(this, "Are you sure you want to edit this?", "Manage Account", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            //    if (rslt == DialogResult.Yes)
            //    {
            //        name = textBox_name.Text;
            //        id = textBox_idNumber.Text;
            //        username = textBox_username.Text;
            //        newpassword = EncryptPass(textBox_newPass.Text);
            //        oldpass = EncryptPass(textBox_oldPass.Text);



            //        if (textBox_newPass.Text == textBox_confirPss.Text)
            //        {//Edit then logout
            //            bool updateSucc = new dbClass_admin().updateAdminAccount(name, id, newpassword,oldpass, username, primaryAdminID);
            //            //MessageBox.Show(this, "Application Will be Logout", "Log Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            if (updateSucc == true) {

            //                Application.Exit();
            //                //Process.Start(Application.ExecutablePath);
            //                this.Hide();
            //            }


            //        }
            //        else {
            //            MessageBox.Show(this, "Confirmation Password Does not match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }


            //    }
            //    else
            //    {
            //        //No Action
            //    }
            //}
            //catch (MySql.Data.MySqlClient.MySqlException x) {
            //    MessageBox.Show("MySql Query Promblem: "+x.Message);
            //}
            //catch (Exception x) {
            //    MessageBox.Show("Application Problem: "+x.Message);
            //}
            panel4.Controls.Clear();
            panel4.Controls.Add(new UserControl_AdminPerInfo(this));
            
           
            
        }

        private void picBox_showPassword_Click( object sender, EventArgs e )
        {
            //if ( textBox_newPass.PasswordChar == '*' )
            //{
            //    picBox_showNewPass.Image = Resources.eye_20;
            //    textBox_newPass.PasswordChar = '\0';
            //}
            //else if ( textBox_newPass.PasswordChar == '\0' )
            //{
            //    picBox_showNewPass.Image = Resources.eye_cancel_20;
            //    textBox_newPass.PasswordChar = '*';
            //}
          
        }

        private void picBox_showConfirmPassword_Click( object sender, EventArgs e )
        {
            //if ( textBox_confirPss.PasswordChar == '*' )
            //{
            //    picBox_showConfirmPass.Image = Resources.eye_20;
            //    textBox_confirPss.PasswordChar = '\0';
            //}
            //else if ( textBox_confirPss.PasswordChar == '\0' )
            //{
            //    picBox_showConfirmPass.Image = Resources.eye_cancel_20;
            //    textBox_confirPss.PasswordChar = '*';
            //}
           
        }

        private void button_changePass_Click(object sender, EventArgs e)
        {
            panel4.Controls.Clear();
            panel4.Controls.Add(new UserControl_AdminMngPwd());
        }

        private void textBox_idNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsNumber(pressed) && pressed != (char)Keys.Back) {
                e.Handled = true;
            }
        }

        private void textBox_name_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;

            if (!char.IsLetter(pressed) && pressed != (char)Keys.Back && pressed != (char)Keys.Space) {
                e.Handled = true;
            }
        }

        private void pictureBox_showoldPass_Click(object sender, EventArgs e)
        {
            //    if (textBox_oldPass.PasswordChar == '*')
            //    {
            //        pictureBox_showoldPass.Image = Resources.eye_20;
            //        textBox_oldPass.PasswordChar = '\0';
            //    }
            //    else if (textBox_oldPass.PasswordChar == '\0')
            //    {
            //        pictureBox_showoldPass.Image = Resources.eye_cancel_20;
            //        textBox_oldPass.PasswordChar = '*';
            //    }
        }
    }
}

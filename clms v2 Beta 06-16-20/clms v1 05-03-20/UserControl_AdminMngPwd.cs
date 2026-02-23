using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_v1_05_03_20.Properties;

namespace clms_v1_05_03_20
{
    public partial class UserControl_AdminMngPwd : UserControl
    {
        public UserControl_AdminMngPwd()
        {
            InitializeComponent();
        }

        private void button_back_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            this.Controls.Add(new Form_AdminAccount().panel4);
        }

        private void button_Update_Click(object sender, EventArgs e)
        {
            string primaryid, username, EncryptedNewPass, EncyptedCurPass;


            primaryid = Form_AdminAccount.primaryAdminID;
            username =  Form_AdminAccount.username;
            EncryptedNewPass = MyClass.EncryptData.Encypted(textBox_newPwd.Text);
            EncyptedCurPass = MyClass.EncryptData.Encypted(textBox_currentPwd.Text);

            if (!string.IsNullOrEmpty(textBox_currentPwd.Text) && !string.IsNullOrWhiteSpace(textBox_currentPwd.Text)
                && !string.IsNullOrWhiteSpace(textBox_newPwd.Text) && !string.IsNullOrEmpty(textBox_newPwd.Text)
                && !string.IsNullOrWhiteSpace(textBox_reTypPwd.Text) && !string.IsNullOrEmpty(textBox_reTypPwd.Text))
            {
                if (textBox_newPwd.Text == textBox_reTypPwd.Text)
                {
                    DialogResult rsult = MessageBox.Show("Are you sure you want to change your Password?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    try
                    {
                        if (rsult == DialogResult.Yes)
                        {
                            bool success = new MyClass.dbClass_admin().updateAdminPassword(primaryid, username, EncryptedNewPass, EncyptedCurPass);
                            if (success == true)
                            {
                                MessageBox.Show("Update Password Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Application.Exit();
                                this.Controls.Clear();
                                this.Controls.Add(new Form_AdminAccount().panel4);

                            }
                        }
                        else
                        {

                        }
                    }
                    catch (MySql.Data.MySqlClient.MySqlException x)
                    {
                        Console.WriteLine("MySQL: " + x.Message);
                        MessageBox.Show("MySQL: " + x.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("New Password and Re-type Password Does not match", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else {
                MessageBox.Show("All Fields must be filled.","Problem",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }



        }

        private void picBox_showCurrentPassword_Click(object sender, EventArgs e)
        {
            if (textBox_currentPwd.PasswordChar == '*')
            {
                picBox_showCurrentPassword.Image = Resources.eye_20;
                textBox_currentPwd.PasswordChar = '\0';
            }
            else if (textBox_currentPwd.PasswordChar == '\0')
            {
                picBox_showCurrentPassword.Image = Resources.eye_cancel_20;
                textBox_currentPwd.PasswordChar = '*';
            }
        }

        private void picBox_showNewPassword_Click(object sender, EventArgs e)
        {
            if (textBox_newPwd.PasswordChar == '*')
            {
                picBox_showNewPassword.Image = Resources.eye_20;
                textBox_newPwd.PasswordChar = '\0';
            }
            else if (textBox_newPwd.PasswordChar == '\0')
            {
                picBox_showNewPassword.Image = Resources.eye_cancel_20;
                textBox_newPwd.PasswordChar = '*';
            }
        }

        private void picBox_showReTypePassword_Click(object sender, EventArgs e)
        {
            if (textBox_reTypPwd.PasswordChar == '*')
            {
                picBox_showReTypePassword.Image = Resources.eye_20;
                textBox_reTypPwd.PasswordChar = '\0';
            }
            else if (textBox_reTypPwd.PasswordChar == '\0')
            {
                picBox_showReTypePassword.Image = Resources.eye_cancel_20;
                textBox_reTypPwd.PasswordChar = '*';
            }
        }
    }
}

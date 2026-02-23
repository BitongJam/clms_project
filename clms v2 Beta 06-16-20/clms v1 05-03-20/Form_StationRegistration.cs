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
    public partial class Form_StationRegistration : Form
    {
        MyClass.dbClass_admin db = new MyClass.dbClass_admin();
        public Form_StationRegistration()
        {
            InitializeComponent();
            //unShowPassword();
        }

        private static string EncryptPass(string password) {
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider()) {
                UTF8Encoding utf8 = new UTF8Encoding();
                byte[] data = md5.ComputeHash(utf8.GetBytes(password));
                return Convert.ToBase64String(data);
            } 
        }

        private void button_register_Click(object sender, EventArgs e)
        {
            string name = textBox_name.Text;
            string id = textBox_idNumber.Text;
            string username = textBox_username.Text;
            string password = textBox_password.Text;

            if (name == "Full Name") { name = null; };
            if (id == "ID Number") { id = null; };
            if (username == "Username") { username = null; };
            if (password == "Password") { password = null; };

            try
            {
                if (String.IsNullOrEmpty(name) || String.IsNullOrWhiteSpace(name)
                || String.IsNullOrEmpty(id) || String.IsNullOrWhiteSpace(id)
                || String.IsNullOrEmpty(username) || String.IsNullOrWhiteSpace(username)
                || String.IsNullOrEmpty(password) || String.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Make sure fields are not empty or blank space only", "Empty Field or Fields Not Allowed"
                        , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {



                    if (textBox_password.Text == textBox_confirmPassword.Text)
                    {
                        DialogResult result = MessageBox.Show("Continue?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            MessageBox.Show("Account has been successfully created", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            db.registerAdmin(username, EncryptPass(password), name, id);
                            new Form_login().Show();
                            this.Hide();
                        }
                        else
                        {
                            // Do something  
                        }
                    }
                    else
                    {
                        MessageBox.Show("Password does not match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }


                }
            }
            catch (MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show("MySQL ERROR: " + x.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception x)
            {
                MessageBox.Show("ERROR: " + x.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }






        }

        private void button_login_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form_login().Show();
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picBox_showPassword1_Click(object sender, EventArgs e)
        {
            if (textBox_password.PasswordChar == '*')
            {
                this.picBox_showPassword1.Image = Resources.eye_20;
                textBox_password.PasswordChar = '\0';
                label_showPassword1.Text = "hide password";
            }
            else if (textBox_password.PasswordChar == '\0')
            {
                this.picBox_showPassword1.Image = Resources.eye_cancel_20;
                textBox_password.PasswordChar = '*';
                label_showPassword1.Text = "show password";
            }
        }

        private void picBox_showPassword2_Click(object sender, EventArgs e)
        {
            if (textBox_confirmPassword.PasswordChar == '*')
            {
                this.picBox_showPassword2.Image = Resources.eye_20;
                textBox_confirmPassword.PasswordChar = '\0';
                label_showPassword2.Text = "hide password";
            }
            else if (textBox_confirmPassword.PasswordChar == '\0')
            {
                this.picBox_showPassword2.Image = Resources.eye_cancel_20;
                textBox_confirmPassword.PasswordChar = '*';
                label_showPassword2.Text = "show password";
            }
        }

        private void picBox_showPassword1_MouseEnter(object sender, EventArgs e)
        {
            label_showPassword1.Show();
        }

        private void picBox_showPassword1_MouseLeave(object sender, EventArgs e)
        {
            label_showPassword1.Hide();
        }

        private void picBox_showPassword2_MouseEnter(object sender, EventArgs e)
        {
            label_showPassword2.Show();
        }

        private void picBox_showPassword2_MouseLeave(object sender, EventArgs e)
        {
            label_showPassword2.Hide();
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

        private void button_minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        #region Textbox Control
        private void txtNameEnter(object sender, EventArgs e)
        {
            if (textBox_name.Text.Equals(@"Full Name"))
            {
                textBox_name.Text = "";
                textBox_name.ForeColor = Color.White;
                panel6.BackColor = Color.White;
            }
        }

        private void txtNameLeave(object sender, EventArgs e)
        {
            if (textBox_name.Text.Equals(""))
            {
                textBox_name.Text = @"Full Name";
                textBox_name.ForeColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
                panel6.BackColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            }
        }

        private void txtIDNumberEnter(object sender, EventArgs e)
        {
            if (textBox_idNumber.Text.Equals(@"ID Number"))
            {
                textBox_idNumber.Text = "";
                textBox_idNumber.ForeColor = Color.White;
                panel3.BackColor = Color.White;
            }
        }

        private void txtIDNumberLeave(object sender, EventArgs e)
        {
            if (textBox_idNumber.Text.Equals(""))
            {
                textBox_idNumber.Text = @"ID Number";
                textBox_idNumber.ForeColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
                panel3.BackColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            }
        }

        private void txtUsernameEnter(object sender, EventArgs e)
        {
            if (textBox_username.Text.Equals(@"Username"))
            {
                textBox_username.Text = "";
                textBox_username.ForeColor = Color.White;
                panel4.BackColor = Color.White;
            }
        }

        private void txtUsernameLeave(object sender, EventArgs e)
        {
            if (textBox_username.Text.Equals(""))
            {
                textBox_username.Text = @"Username";
                textBox_username.ForeColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
                panel4.BackColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            }
        }

        private void txtPasswordEnter(object sender, EventArgs e)
        {
            if (textBox_password.Text.Equals(@"Password"))
            {
                textBox_password.Text = "";
                //textBox_password.PasswordChar = '*';
                textBox_password.ForeColor = Color.White;
                panel5.BackColor = Color.White;
            }
        }

        private void txtPasswordLeave(object sender, EventArgs e)
        {
            if (textBox_password.Text.Equals(""))
            {
                textBox_password.Text = @"Password";
                //textBox_password.PasswordChar = default;
                textBox_password.ForeColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
                panel5.BackColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            }
        }

        private void txtConfirmPasswordEnter(object sender, EventArgs e)
        {
            if (textBox_confirmPassword.Text.Equals(@"Confirm Password"))
            {
                textBox_confirmPassword.Text = "";
                // textBox_confirmPassword.PasswordChar = '*';
                textBox_confirmPassword.ForeColor = Color.White;
                panel7.BackColor = Color.White;
            }
        }

        private void txtConfirmPasswordLeave(object sender, EventArgs e)
        {
            if (textBox_confirmPassword.Text.Equals(""))
            {
                textBox_confirmPassword.Text = @"Confirm Password";
                //textBox_confirmPassword.PasswordChar = default;
                textBox_confirmPassword.ForeColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
                panel7.BackColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            }
        }

        #endregion



        #region FrontEnd Restrictions
        private void textBox_idNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsNumber(pressed) && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox_name_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressedkey = e.KeyChar;
            //if (!char.IsLetter(pressedkey) && pressedkey != (char)Keys.Back && pressedkey != (char)Keys.Space)
            //{
            //    e.Handled = true;
            //}

            if (char.IsNumber(pressedkey)) {
                e.Handled = true;
            }
        }
        #endregion
    }
}

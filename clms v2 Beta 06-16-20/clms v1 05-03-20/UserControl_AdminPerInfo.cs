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
    public partial class UserControl_AdminPerInfo : UserControl
    {
        private readonly Form_AdminAccount form;
        public UserControl_AdminPerInfo(Form_AdminAccount frm)
        {
            InitializeComponent();
            form = frm;
        }

        private void button_back_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            this.Controls.Add(new Form_AdminAccount().panel4);
        }


        private void UserControl_AdminPerInfo_Load(object sender, EventArgs e)
        {

            textBox_id.Text = Form_AdminAccount.id;
            textBox_name.Text = Form_AdminAccount.name;
            textBox_usrnme.Text = Form_AdminAccount.username;

            /*Set Field in defaule disable*/
            textBox_id.Enabled = false;
            textBox_name.Enabled = false;
            textBox_pwd.Enabled = false;
            textBox_usrnme.Enabled = false;
            button_update.Enabled = false;
            picBox_showPassword.Enabled = false;
        }

        private void checkBox_manage_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_manage.Checked == true)
            {
                textBox_id.Enabled = true;
                textBox_name.Enabled = true;
                textBox_pwd.Enabled = true;
                textBox_usrnme.Enabled = true;
                button_update.Enabled = true;
                picBox_showPassword.Enabled = true;

                if ( button_update.Enabled == true )
                {
                    buttonUpdateEnabledAppearance();
                }

            }
            else
            {
                textBox_id.Enabled = false;
                textBox_name.Enabled = false;
                textBox_pwd.Enabled = false;
                textBox_usrnme.Enabled = false;
                button_update.Enabled = false;
                picBox_showPassword.Enabled = false;

                if ( button_update.Enabled == false )
                {
                    buttonUpdateDefaultAppearance();
                }
            }
        }

        private void button_update_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox_id.Text) && !string.IsNullOrWhiteSpace(textBox_id.Text) &&
                !string.IsNullOrEmpty(textBox_name.Text) && !string.IsNullOrWhiteSpace(textBox_name.Text) &&
                !string.IsNullOrEmpty(textBox_usrnme.Text) && !string.IsNullOrWhiteSpace(textBox_usrnme.Text) &&
               !string.IsNullOrEmpty(textBox_pwd.Text) && !string.IsNullOrWhiteSpace(textBox_pwd.Text))
            {
                DialogResult result = MessageBox.Show("Are you sure to Update Admin Personal Information?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    bool success = new MyClass.dbClass_admin().updateAdminPersonlInfo(Form_AdminAccount.primaryAdminID, textBox_usrnme.Text, textBox_id.Text, textBox_name.Text, MyClass.EncryptData.Encypted(textBox_pwd.Text));

                    if (success == true)
                    {
                        MessageBox.Show("Update Information Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Controls.Clear();
                        this.Controls.Add(new Form_AdminAccount().panel4);
                        form.loadAdminAccount();

                    }
                }
            }
            else {
                MessageBox.Show("All fields must be filled completely.","Problem",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void picBox_showPassword_Click(object sender, EventArgs e)
        {
            if (textBox_pwd.PasswordChar == '*')
            {
                picBox_showPassword.Image = Resources.eye_20;
                textBox_pwd.PasswordChar = '\0';
            }
            else if (textBox_pwd.PasswordChar == '\0')
            {
                picBox_showPassword.Image = Resources.eye_cancel_20;
                textBox_pwd.PasswordChar = '*';
            }
        }

        private void textBox_id_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressedKey = e.KeyChar;

            if (!char.IsNumber(pressedKey) && pressedKey != (char)Keys.Back) {
                e.Handled = true;
            }
        }

        private void textBox_name_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (char.IsNumber(pressed)) {
                e.Handled = true;
            }
        }

        #region Button Appearance
        private void buttonUpdateDefaultAppearance()
        {
            this.button_update.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
            this.button_update.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
            this.button_update.ForeColor = Color.White;
        }
        private void buttonUpdateEnabledAppearance()
        {
            this.button_update.ForeColor = Color.White;
            this.button_update.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            this.button_update.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
        }
        #endregion
    }
}

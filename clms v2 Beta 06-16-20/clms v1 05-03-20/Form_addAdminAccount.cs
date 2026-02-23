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
    public partial class Form_addAdminAccount : Form
    {
        public Form_addAdminAccount()
        {
            InitializeComponent();
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            //Add account to the database
            string fullName, username, idNum, password;
            fullName = textBox_fullName.Text;
            username = textBox_username.Text;
            idNum = textBox_id.Text;
            password = textBox_password.Text;


            try
            {

                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(idNum) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show(this, "Empty Field Not Allow.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    new MyClass.dbClass_admin().registerAdmin(username, password, fullName, idNum);
      

                }
            }
            catch (MySql.Data.MySqlClient.MySqlException x)
            {
                MessageBox.Show(this,x.Message,"Mysql Query Error");

            }
            catch(Exception x) {
                MessageBox.Show(this,x.Message);
            }
        }

        private void labelCloseMouseEnter( object sender, EventArgs e )
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave( object sender, EventArgs e )
        {
            labelClose.Visible = false;
        }

        private void panel1_addAdminAccounts_mouseMove( object sender, MouseEventArgs e )
        {
            if ( e.Button == MouseButtons.Left )
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;
        private void panel1_addAdminAccounts_mouseDown( object sender, MouseEventArgs e )
        {
            lastPoint = new Point(e.X, e.Y);
        }

       
    }
}

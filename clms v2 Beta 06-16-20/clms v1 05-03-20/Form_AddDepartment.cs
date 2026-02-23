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
    public partial class Form_AddDepartment : Form
    {
        public Form_AddDepartment()
        {
            InitializeComponent();
        }




        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void textBox_DepartmentName_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsLetter(pressed) && pressed != (char)Keys.Back && !char.IsWhiteSpace(pressed))
            {
                e.Handled = true;
            }
        }

        private void button_cofirm_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox_DepartmentName.Text) || !string.IsNullOrEmpty(textBox_DepartmentName.Text))
            {
                try
                {
                    new MyClass.dbClass_admin().registerDepartment(textBox_DepartmentName.Text);
                    MessageBox.Show("New record has been successfully added", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult result = MessageBox.Show("Would you like to add new record?", "Add New Faculty", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        new Form_AddDepartment().Show();
                        this.Close();
                    }
                    else
                    {
                        this.Close();
                    }

                }
                catch (MySql.Data.MySqlClient.MySqlException x)
                {
                    Console.WriteLine(x.Message);
                }
            }
            else {
                MessageBox.Show("‘All fields must be filled", "Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            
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
        
    }
}

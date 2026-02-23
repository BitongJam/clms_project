using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_Faculty.MyClasses;

namespace clms_Faculty
{
    public partial class Form_AddStudentsMessageBox : Form
    {
        public Form_AddStudentsMessageBox()
        {
            InitializeComponent();
            //this.BringToFront();
        }


        private void Form_AddStudentsMessageBox_Load(object sender, EventArgs e)
        {

        }

        private void button_tomanualform_Click(object sender, EventArgs e)
        {
            //Form_AddStudents form = new Form_AddStudents(new Form_ClassList());
            //form.Show();
            //new formbackground().background(form);
             
        }

        private void label_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_toimportform_Click(object sender, EventArgs e)
        {
            new formbackground().background(new Form_ImportStudents());
        }

        private void labelCloseMouseEnter( object sender, EventArgs e )
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave( object sender, EventArgs e )
        {
            labelClose.Visible = false;
        }
    }
}

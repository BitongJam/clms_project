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
    public partial class Form_forceDisabled : Form
    {
        private readonly Form_Screenlock form;
        public Form_forceDisabled(Form_Screenlock frm)
        {
            InitializeComponent();
            form = frm; 
        }

        private void button_submit_Click(object sender, EventArgs e)
        {

            if (new MyClasses.dbclass_faculty().checkOverrideCode(textBox_code.Text) == true)
            {
                //new form_screenlock().Hide();
                form.Hide();
                this.Close();
                form.timer_timerticker.Enabled = false;
                MessageBox.Show("Screen Lock Deactivated Temporarilty. It will return active after restarting the machine", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Wrong Input", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox_code_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

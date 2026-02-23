using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace clms_student_application
{
    public partial class Form_ForceDisable : Form
    {
        private readonly form_screenlock form;
        public Form_ForceDisable(form_screenlock frm)
        {
            InitializeComponent();
            this.TopMost = true;
            form = frm;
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
        private void button_submit_Click(object sender, EventArgs e)
        {
            if (new dbclass_student().checkOverrideCode(textBox_code.Text) == true)
            {
                //new form_screenlock().Hide();
                form.Hide();
                form.timerCheckSLStatus.Enabled = false;
                this.Close();
                Console.WriteLine("Success");
                MessageBox.Show("Screen Lock Deactivated Temporarilty. It will return active after restarting the machine","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Wrong Input", "Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }
    }
}

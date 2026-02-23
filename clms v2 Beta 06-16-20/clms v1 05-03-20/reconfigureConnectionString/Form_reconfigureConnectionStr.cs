using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_v1_05_03_20.Properties;
using MySql.Data.MySqlClient;

namespace clms_v1_05_03_20.reconfigureConnectionString
{
    public partial class Form_reconfigureConnectionStr : Form
    {
        
        static string pathCon =@Program.pathFile;
        
        public Form_reconfigureConnectionStr()
        {
            InitializeComponent();
        }

        private void Form_reconfigureConnectionStr_Load(object sender, EventArgs e)
        { 
            try
            {
                if (File.Exists(pathCon))
                {
                    label_defaultConStr.Text = File.ReadAllText(pathCon);

                }
                else
                {
                    label_defaultConStr.Text = Program.defconstr;
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(this, x.Message);
            }
        }


        private void storeConnectionString(string value)
        {
            StreamWriter sw = File.AppendText(pathCon);
            sw.WriteLine(value);
            sw.Flush();
            sw.Close();
        }

        private void button_check_Click(object sender, EventArgs e)
        {
            string defaultcon = label_defaultConStr.Text;
            if (new MyClass.dbClass_admin().checkConnectionString(defaultcon) == true)
            {
                MessageBox.Show("Connection String Successfully Connected", "Check Connection",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else {
                MessageBox.Show("Connection String Failed", "Check Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
           
            string conStr = "server=" + textBox_server.Text + ";port=" + textBox_port.Text + ";username=" + textBox_usrname.Text
                + ";password=" + textBox_psw.Text + ";database=" + textBox_db.Text;
           

           

            if (File.Exists(pathCon))
            {
                if (File.ReadAllText(pathCon).Length > 0)
                {
                    File.WriteAllText(pathCon, string.Empty);
                }
                storeConnectionString(conStr);
                label_defaultConStr.Text = File.ReadAllText(pathCon);
            }
            else
            {
                System.IO.Directory.CreateDirectory(@"C:\connectionStorage\");
                storeConnectionString(conStr);
                label_defaultConStr.Text = File.ReadAllText(pathCon);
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

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
            Process.Start(Application.ExecutablePath);
            
        }

        private void panel_reconfigureConnectionStr_mouseMove( object sender, MouseEventArgs e )
        {
            if ( e.Button == MouseButtons.Left )
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;
        private void panel_reconfigureConnectionStr_mouseDown( object sender, MouseEventArgs e )
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void picBox_Password_Click(object sender, EventArgs e)
        {
            if (textBox_psw.PasswordChar == '*')
            {
                picBox_Password.Image = Resources.eye_20;
                textBox_psw.PasswordChar = '\0';
            }
            else if (textBox_psw.PasswordChar == '\0')
            {
                picBox_Password.Image = Resources.eye_cancel_20;
                textBox_psw.PasswordChar = '*';
            }
        }
    }
}

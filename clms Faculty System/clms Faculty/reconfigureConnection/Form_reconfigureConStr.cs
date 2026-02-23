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
using clms_Faculty.Properties;
using MySql.Data.MySqlClient;

namespace clms_Faculty.reconfigureConnection
{
    public partial class Form_reconfigureConStr : Form
    {
        static string pathCon = @Program.pathFile;
        public Form_reconfigureConStr()
        {
            InitializeComponent();
        }

        private void Form_reconfigureConStr_Load(object sender, EventArgs e)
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
            MySqlConnection con = new MySqlConnection(label_defaultConStr.Text);
            try
            {
                con.Open();
                con.Close();
                MessageBox.Show(this,"Connection String Successfully Connected","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch {
                MessageBox.Show(this, "Connection String Failed ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            string server, port, username, password, database;
            server = textBox_server.Text;
            port = textBox_port.Text;
            username = textBox_usrname.Text;
            password = textBox_psw.Text;
            database = textBox_db.Text;
            string constr = "server=" + server + ";port=" + port + ";username=" + username + ";password=" + password + ";database=" + database;
     

            if (File.Exists(pathCon))
            {
                if (File.ReadAllText(pathCon).Length > 0)
                {
                    File.WriteAllText(pathCon, string.Empty);
                }

                storeConnectionString(constr);
                label_defaultConStr.Text = File.ReadAllText(pathCon);
            }
            else
            {
                System.IO.Directory.CreateDirectory(@"C:\connectionStorage\");
                storeConnectionString(constr);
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
           
            //Application.Exit();
        }

        private void panel1_reconfigureConnectionStr_mouseMove( object sender, MouseEventArgs e )
        {
            if ( e.Button == MouseButtons.Left )
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;
        private void panel1_reconfigureConnectionStr_mouseDown( object sender, MouseEventArgs e )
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

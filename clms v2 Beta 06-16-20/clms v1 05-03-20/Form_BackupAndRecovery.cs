using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using MySql.Data.MySqlClient;
namespace clms_v1_05_03_20
{
    public partial class Form_BackupAndRecovery : Form
    {
        static string folderDirectory;
        public Form_BackupAndRecovery()
        {
            InitializeComponent();
        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_testBackup_Click(object sender, EventArgs e)
        {
            ////Testing Backup
            //string strDateTime = DateTime.Now.ToString("MMddyyhhmmsstt");
            ////string constr = "server=localhost;port=3306;username = root;password=;database=db_capsv2";
            // string fileNameAndDirectory = textBox_downloadDir.Text + "/backup" + strDateTime + ".sql";
            //MessageBox.Show(fileNameAndDirectory);
            ////using(MySqlConnection con = new MySqlConnection(constr))
            ////         {
            ////	using(MySqlCommand cmd = new MySqlCommand())
            ////             {
            ////		using (MySqlBackup mb = new MySqlBackup(cmd)) {
            ////			cmd.Connection = con;
            ////			con.Open();
            ////			mb.ExportToFile(fileNameAndDirectory);
            ////			con.Close();
            ////			MessageBox.Show("Backup Success!");
            ////		}
            ////             }
            ////         }
            //new MyClass.dbClass_admin().backupDatabase(fileNameAndDirectory);

            try
            {
                string strDateTime = DateTime.Now.ToString("MMddyyhhmmsstt");
                string fileNameAndDirectory = textBox_downloadDir.Text + "/backup" + strDateTime + ".sql";

                new MyClass.dbClass_admin().backupDatabase(fileNameAndDirectory);
                MessageBox.Show("Backup Success! Downloaded at " + fileNameAndDirectory);
            }
            catch
            {
                MessageBox.Show("Backup Failed");
            }
        }

        private void button_testRestore_Click(object sender, EventArgs e)
        {
            try
            {
                string server, port, username, password, database;
                server = textBox_server.Text;
                port = textBox_port.Text;
                username = textBox_username.Text;
                password = textBox_password.Text;
                database = textBox_database.Text;
                bool connectionStatus = checkConnectionForImporting(server, port, username, password);



                if (connectionStatus == true)
                {
                    if (!string.IsNullOrWhiteSpace(server) && !string.IsNullOrWhiteSpace(port) && !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(database) && !string.IsNullOrWhiteSpace(textBox_fileDirectory.Text))
                    {
                        MessageBox.Show("Connection is good");
                        //OpenFileDialog openfile = new OpenFileDialog();
                        //openfile.Filter = "All Files(*.*)|";
                        //if (openfile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                        //{
                        //string fileNameAndDirectory = openfile.FileName;
                        string connection = "server=" + server + ";port=" + port + ";username=" + username + ";password=" + password;

                        //new MyClass.dbClass_admin().ImportDatabase(fileNameAndDirectory, database, connection);

                        //}
                        new MyClass.dbClass_admin().ImportDatabase(textBox_fileDirectory.Text, database, connection);

                        textBox_server.Text = string.Empty;
                        textBox_username.Text = string.Empty;
                        textBox_port.Text = string.Empty;
                        textBox_password.Text = string.Empty;
                        textBox_database.Text = string.Empty;
                    }

                }
                else
                {
                    MessageBox.Show("Connection Failed");
                }
            }
            catch (MySqlException x)
            {
                MessageBox.Show("MY SQL: " + x.Message);
            }
            catch (Exception x)
            {
                MessageBox.Show("Program: " + x.Message);
            }


        }




        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void checkBox_import_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_import.Checked == true)
            {
                textBox_server.Enabled = true;
                textBox_port.Enabled = true;
                textBox_username.Enabled = true;
                textBox_password.Enabled = true;
                textBox_database.Enabled = true;

                button_testRestore.Enabled = true;
                if (button_testRestore.Enabled == true)
                {
                    buttonTestRestoreEnabledAppearance();
                }
            }
            else
            {
                textBox_server.Enabled = false;
                textBox_port.Enabled = false;
                textBox_username.Enabled = false;
                textBox_password.Enabled = false;
                textBox_database.Enabled = false;


                button_testRestore.Enabled = false;
                if (button_testRestore.Enabled == false)
                {
                    buttonTestRestoreDefaultAppearance();
                }

            }
        }
        #region Button Appearance
        private void buttonTestRestoreDefaultAppearance()
        {
            this.button_testRestore.BackColor = Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.button_testRestore.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.button_testRestore.ForeColor = Color.White;
        }
        private void buttonTestRestoreEnabledAppearance()
        {
            this.button_testRestore.ForeColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_testRestore.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_testRestore.BackColor = Color.White;
        }
        private void button_testRestore_MouseEnter(object sender, EventArgs e)
        {
            this.button_testRestore.ForeColor = Color.White;
            this.button_testRestore.BackColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
        }

        private void button_testRestore_MouseLeave(object sender, EventArgs e)
        {
            buttonTestRestoreEnabledAppearance();
        }
        private void button_testBackup_MouseEnter(object sender, EventArgs e)
        {
            this.button_testBackup.ForeColor = Color.White;
            this.button_testBackup.BackColor = Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));

        }

        private void button_testBackup_MouseLeave(object sender, EventArgs e)
        {
            this.button_testBackup.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_testBackup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_testBackup.BackColor = Color.White;
        }
        #endregion
        private bool checkConnectionForImporting(string server, string port, string username, string password)
        {
            bool conGood = false;
            try
            {
                string connection = "server=" + server + ";port=" + port + ";username=" + username + ";password=" + password;
                using (MySqlConnection con = new MySqlConnection(connection))
                {
                    con.Open();
                    con.Close();
                    conGood = true;
                }
            }
            catch (MySqlException)
            {
                conGood = false;
            }
            return conGood;

        }

        private void checkBox_editDir_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_editDir.Checked == true)
            {
                textBox_downloadDir.Text = string.Empty;
                textBox_downloadDir.Enabled = true;
            }
            else
            {
                textBox_downloadDir.Text = folderDirectory;
                textBox_downloadDir.Enabled = false;
            }
        }

        private void Form_BackupAndRecovery_Load(object sender, EventArgs e)
        {
            folderDirectory = Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.Personal));
            folderDirectory = Path.Combine(folderDirectory, "Downloads");

            textBox_downloadDir.Text = folderDirectory;
        }

        private void textBox_downloadDir_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox_downloadDir.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void textBox_port_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsNumber(pressed) && pressed != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox_fileDirectory_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog();
            openfile.Filter = "All Files(*.*)|";
            if (openfile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string fileNameAndDirectory = openfile.FileName;
                textBox_fileDirectory.Text = fileNameAndDirectory;
                //string connection = "server=" + server + ";port=" + port + ";username=" + username + ";password=" + password;

                // new MyClass.dbClass_admin().ImportDatabase(fileNameAndDirectory, database, connection);

            }
        }
    }
}

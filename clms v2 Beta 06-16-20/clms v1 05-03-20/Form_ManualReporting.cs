using clms_v1_05_03_20.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20
{
	public partial class Form_ManualReporting : Form
	{
        //Field nedded --- subject,coureseCode,ComputerLab,instructor,dateSchedule,timeschedule,techDuty
        public Form_ManualReporting()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button_import_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + textBox_browse.Text +
                 "; Extended Properties=\"Excel 8.0;HDR=Yes;\";";
                OleDbConnection con = new OleDbConnection(path);

                OleDbDataAdapter mydataadpter = new OleDbDataAdapter("Select * from[" + textBox_import.Text + "$]", con);
                DataTable dt = new DataTable();

                mydataadpter.Fill(dt);
                dataGridView1.DataSource = dt;

            }
            catch (Exception x) {
                MessageBox.Show(x.Message);
            }
            


            //textBox3.Text = dt.Rows[0][1].ToString();

        }

        private void button_browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog();
            openfile.Filter = "Excel Sheet(*.xls)|*.xls|Excel Sheet(*.xlsx)|*.xlsx|All Files(*.*)|*.*";
            if (openfile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.textBox_browse.Text = openfile.FileName;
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

        private void button_browse_MouseEnter( object sender, EventArgs e )
        {
            this.button_browse.ForeColor = Color.White;
            this.button_browse.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            button_browse.Image = Resources.browse__3_;
        }

        private void button_browse_MouseLeave( object sender, EventArgs e )
        {
            this.button_browse.ForeColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            //this.button_addToTable.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            this.button_browse.BackColor = Color.White;
            button_browse.Image = Resources.browse__2_;
        }

        private void button_import_MouseEnter( object sender, EventArgs e )
        {
            this.button_import.ForeColor = Color.White;
            this.button_import.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            button_import.Image = Resources.import__2_;
        }

        private void button_import_MouseLeave( object sender, EventArgs e )
        {
            this.button_import.ForeColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            this.button_import.BackColor = Color.White;
            button_import.Image = Resources.import;
        }
    }
}

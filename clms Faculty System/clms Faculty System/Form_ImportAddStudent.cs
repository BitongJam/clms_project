using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace clms_Faculty_System
{
	public partial class Form_ImportAddStudent : Form
	{
		public Form_ImportAddStudent()
		{
			InitializeComponent();
		}

		private void button_ChooseFile_Click(object sender, EventArgs e)
		{
			OpenFileDialog openfile = new OpenFileDialog();


			if(openfile.ShowDialog()==System.Windows.Forms.DialogResult.OK)
			{
				this.textBox_path.Text = openfile.FileName;
			}
		}

		private void button_LoadExcel_Click(object sender, EventArgs e)
		{
			string PathConn = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source=" + textBox_path.Text + ";Extended Properties=\"Excel 8.0;HDR=Yes;\";";
			OleDbConnection con =new OleDbConnection(PathConn);

			OleDbDataAdapter adpter =new OleDbDataAdapter("Select * from[" + textBox_sheet.Text + "$]", con);
			DataTable dt = new DataTable();

			adpter.Fill(dt);
			dataGridView_students.DataSource = dt;
		}

        private void dataGridView_students_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using clms_Faculty.MyClasses;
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

namespace clms_Faculty
{
	public partial class Form_ImportStudents : Form
	{
		public Form_ImportStudents()
		{
			InitializeComponent();
		}

        private void label_close_Click(object sender, EventArgs e)
        {
			this.Close();
			
        }

        private void button_choosefile_Click(object sender, EventArgs e)
        {
			OpenFileDialog openfile = new OpenFileDialog();
            openfile.Filter = "Excel Sheet(*.xls)|*.xls|Excel Sheet(*.xlsx)|*.xlsx|All Files(*.*)|*.*";
			if(openfile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
				this.textBox_import_directory.Text = openfile.FileName;
            }
        }

        private void button_loadexcel_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + textBox_import_directory.Text +
                "; Extended Properties=\"Excel 8.0;HDR=Yes;\";";
                OleDbConnection con = new OleDbConnection(path);

                OleDbDataAdapter mydataadpter = new OleDbDataAdapter("Select * from[" + textBox_import_sheet.Text + "$]"
                    , con);
                DataTable dt = new DataTable();

                mydataadpter.Fill(dt);
                dataGridView_importedexcel.DataSource = dt;
            }
            catch(Exception)
            {
                MessageBox.Show("Sheet Does not exist.", "Sheet Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }

        private void button_confirm_Click(object sender, EventArgs e)
        {
            try
            {
                int count = dataGridView_importedexcel.Rows.Count;

                for (int i = 0; i <= count - 1; i++)
                {
                    string studentId = dataGridView_importedexcel.Rows[i].Cells[0].Value.ToString();
                    string studentName = dataGridView_importedexcel.Rows[i].Cells[1].Value.ToString();
                    string courseCode = Form_main.subjectCode;
                    string laboratoryNumber = Form_main.comlab;
                    string facultyId = Form_main.id;
                    string timeIn = Form_main.TimeIn;
                    string timeOut = Form_main.TimeOut;
                    string dateFrom = Form_main.dateFrom.ToString("yyyy-MM-dd");
                    string dateTo = Form_main.dateTo.ToString("yyyy-MM-dd");

                    new MyClasses.dbclass_faculty().registerStudentSched(studentId, studentName, facultyId, courseCode, laboratoryNumber, timeIn, timeOut, dateFrom, dateTo);

                }
                this.Close();
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        private void label_close_MouseEnter( object sender, EventArgs e )
        {
            labelClose.Visible = true;
        }

        private void label_close_MouseLeave( object sender, EventArgs e )
        {
            labelClose.Visible = false;
        }
    }
}

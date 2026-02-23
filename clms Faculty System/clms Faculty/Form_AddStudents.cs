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
using MySql.Data.MySqlClient;

namespace clms_Faculty
{
	public partial class Form_AddStudents : Form
	{
        string comLab = string.Empty;
        string courseCode = string.Empty;
        string facultyId = string.Empty;
        DateTime timeIn, timeOut;
        DateTime dateFrom, dateTo;

        private readonly Form_ClassList formClss;
		public Form_AddStudents(Form_ClassList frm)
		{
			InitializeComponent();
            formClss = frm;

        }

        private void Form_AddStudents_Load(object sender, EventArgs e)
        {
            //Load Combox
            
        }

        private void label_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void addstudenttodatagrid() 
        {
            
          
            string fullName = textBox_fullname.Text;


            string id = textBox_stuedentid.Text;      
            

            if (String.Compare(fullName,"") == 0 || String.Compare(id, "") == 0)
            {
                MessageBox.Show("Required to fill all fields");
            }
            else
            {
                String[] row = { id, fullName};
                dataGridView_addstudent.Rows.Add(row);
                //Empty Fields    
                textBox_fullname.Text = string.Empty;
                textBox_stuedentid.Text = string.Empty;
            }
        }

        private void button_remove_Click(object sender, EventArgs e)
        {
            //Remove Selected Row

            try
            {
                int selectedRowIndex = dataGridView_addstudent.CurrentRow.Index;
                dataGridView_addstudent.Rows.RemoveAt(selectedRowIndex);

                button_remove.Enabled = false;
                MessageBox.Show(selectedRowIndex.ToString());
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }

        }

     

        private void dataGridView_addstudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //When cell is click button remove will be enabled
            MessageBox.Show(dataGridView_addstudent.Rows.Count.ToString());
            if (dataGridView_addstudent.Rows.Count == 0)
            {

            }
            else
            {
                button_remove.Enabled = true;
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

        private void linkLabel_import_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panel_manual.SendToBack();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panel_import.SendToBack();
        }

        private void button_choosefile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog();
            openfile.Filter = "Excel Sheet(*.xls)|*.xls|Excel Sheet(*.xlsx)|*.xlsx|All Files(*.*)|*.*";
            if (openfile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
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
                
                int countRows = dt.Rows.Count;
                for (int i = 0; i <= countRows - 1; i++) {
                    string id = dt.Rows[i][0].ToString();
                    string name = dt.Rows[i][1].ToString();
                    String []row = {id,name};
                    dataGridView_addstudent.Rows.Add(row);
                }

                //dataGridView_addstudent.DataSource = dt;
            }
            catch (Exception)
            {
                MessageBox.Show("Sheet Does not exist.", "Sheet Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox_fullname_KeyPress(object sender, KeyPressEventArgs e)
        {
            char keyPress = e.KeyChar;
            if (char.IsNumber(keyPress)) {
                e.Handled = true;
            }
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            addstudenttodatagrid();
        }

        private void button_confirm_Click(object sender, EventArgs e)
        {
            //Add To the database Function
            try {
                int count = dataGridView_addstudent.Rows.Count;

                for (int i = 0; i <= count - 1; i++)
                {
                    string studentId = dataGridView_addstudent.Rows[i].Cells[0].Value.ToString();
                    string studentName = dataGridView_addstudent.Rows[i].Cells[1].Value.ToString();
                    string courseCode = Form_main.subjectCode;
                    string laboratoryNumber = Form_main.comlab;
                    string facultyId = Form_main.id;
                    string timeIn = Form_main.TimeIn;
                    string timeOut = Form_main.TimeOut;
                    string dateFrom = Form_main.dateFrom.ToString("yyyy-MM-dd");
                    string dateTo = Form_main.dateTo.ToString("yyyy-MM-dd");

                    new MyClasses.dbclass_faculty().registerStudentSched(studentId, studentName, facultyId, courseCode, laboratoryNumber, timeIn, timeOut, dateFrom, dateTo);
               }
                formClss.loadtriger();
                this.Close();
            } catch (Exception x) {
                MessageBox.Show(x.Message);
            }
           
        }
    }
}

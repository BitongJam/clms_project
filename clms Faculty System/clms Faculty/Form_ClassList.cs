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
	public partial class Form_ClassList : Form
	{
        string courseCode = string.Empty;
        

        public Form_ClassList()
		{
			InitializeComponent();
		}
        
        private void Form_ClassList_Load(object sender, EventArgs e)
        {
            timer_refresh.Start();
            //Display Student Class
             courseCode = Form_main.subjectCode;
            dataGridView_students.DataSource = new MyClasses.dbclass_faculty().displayStudentClass(courseCode);
        }
        public void loadtriger()
        {
          dataGridView_students.DataSource = new MyClasses.dbclass_faculty().displayStudentClass(courseCode);
        }
        private void button_Close_Click(object sender, EventArgs e)
		{
			this.Close();
		}


		private void button_AddStudents_Click(object sender, EventArgs e)
		{

            Form_ClassList newFOrm = new Form_ClassList();
            //new formbackground().background(new Form_AddStudentsMessageBox());
            Form_AddStudents form = new Form_AddStudents(this);
            form.Show();


        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer_refresh_Tick(object sender, EventArgs e)
        {
            

            //if (textBox_search.Lines.Length == 0) {
            //    string courseCode = Form_main.subjectCode;
            //    dataGridView_students.DataSource = new MyClasses.dbclass_faculty().displayStudentClass(courseCode);
            //}
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string courseCode = Form_main.subjectCode;
                string search = textBox_search.Text;
                dataGridView_students.DataSource = new MyClasses.dbclass_faculty().searchAllCellsClassList(search, courseCode);
            }
            catch (MySql.Data.MySqlClient.MySqlException x) {

                Console.WriteLine(x.Message);
            }
            
        }

        private void label3_MouseEnter( object sender, EventArgs e )
        {
            labelBack.Visible = true;
        }

        private void label3_MouseLeave( object sender, EventArgs e )
        {
            labelBack.Visible = false;
        }

        private void button_remove_Click(object sender, EventArgs e)
        {
            if (dataGridView_students.Rows.Count > 0)
            {
                int selectedRow = dataGridView_students.CurrentRow.Index;

                string id = dataGridView_students.Rows[selectedRow].Cells[0].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    new dbclass_faculty().deleteStudent(id, courseCode);
                    loadtriger();
                }

            }       

        }
    }
}

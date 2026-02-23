using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_v1_05_03_20.MyClass;

namespace clms_v1_05_03_20
{
    public partial class form_facultyAccounts : Form
    {
        
        public form_facultyAccounts()
        {
            InitializeComponent();
			viewFacultyAccount();
	
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_AddNewAccount_Click(object sender, EventArgs e)
        {

            //openChildForm(new form_AddFacultyAccounts());
            //new ChangeChildForm().openChildForm(new form_AddFacultyAccounts(), new Form_main().panel_DispalyChildForm);

            //panel_changeform.BringToFront();
            //new form_AddFacultyAccounts().Show();
            
            form_AddFacultyAccounts form = new form_AddFacultyAccounts(this);
            if (Application.OpenForms["form_AddFacultyAccounts"] == null)
            {
                form.Show();
                Console.WriteLine("not already Open");
                
            }
            else {
                Console.WriteLine("already Open");
            }
           // new Class_FormBackgroundMain().background(form.Show()); ;
            



            /*form_AddFacultyAccounts addfacultyaccount = new form_AddFacultyAccounts();

			addfacultyaccount.Show();
            this.Close();*/
        }

		public void viewFacultyAccount()
		{
            //string viewquery = "SELECT idnumber as 'ID Number',fullname as 'Fullname',department as 'Department' FROM faculty";
            //dbClass_admin connect = new dbClass_admin();

            //connect.SelectQuery(viewquery, "faculty", dataGridView1);

            try {
                dataGridView_facultyAccounts.DataSource = new MyClass.dbClass_admin().displayAllFacultyAccount();
            }
            catch (Exception x) {
                MessageBox.Show(x.Message);
            }          
		}

       

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox_search_KeyPress(object sender, KeyPressEventArgs e)
        {
            //To Search Name in faculty accounts
            DataTable dt = new MyClass.dbClass_admin().displayAllFacultyAccount();

            if (e.KeyChar == (char)13) {
                DataView dv = dt.DefaultView;
                dv.RowFilter = string.Format("name like '%{0}%'",textBox_search.Text);
                dataGridView_facultyAccounts.DataSource = dv.ToTable();
            }
            
        }

        private void form_facultyAccounts_Load(object sender, EventArgs e)
        {
            timer_refresh.Start();
        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void timer_refresh_Tick(object sender, EventArgs e)
        {

            //if (textBox_search.Lines.Length == 0 && button_manage.Enabled == true)
            //{

            //    viewFacultyAccount();
            //}
            //else { 
            
            //}
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            dataGridView_facultyAccounts.DataSource = new MyClass.dbClass_admin().searchAllCellsInFacultyAccount(textBox_search.Text);
        }

       

       

        private void button_remove_Click(object sender, EventArgs e)
        {
            if (dataGridView_facultyAccounts.Rows.Count > 0) {
                //Delete selected index
                int selectedIndex = dataGridView_facultyAccounts.CurrentRow.Index;
                string rowCellValue = dataGridView_facultyAccounts.Rows[selectedIndex].Cells[0].Value.ToString();
                try
                {
                    DialogResult res = MessageBox.Show("Are you sure you want to delete this?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (res == DialogResult.Yes)
                    {
                        /*Main*/
                        new MyClass.dbClass_admin().deleteDataFacultyAccount(rowCellValue);

                        /*On test*/
                        //new MyClass.dbClass_admin().updateFacultyAccountActive(rowCellValue,false);

                        MessageBox.Show("Data Deleted", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        viewFacultyAccount();
                    }
                }
                catch (MySql.Data.MySqlClient.MySqlException x) {
                    MessageBox.Show("MYSQL: "+x.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
                catch (Exception x)
                {
                    MessageBox.Show(x.Message,"Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
            

            
        }
        //------------------
        //#region openCloseForm
        //private Form activeForm = null;
        /*private void openChildForm(Form childForm)
		{
			//open single form inside container panel

			if (activeForm != null)//if active form is different from null, we close the active form
				activeForm.Close(); // if there is an active form we close it

			//we save the form that open in the active form variable, to do this we create a form type parameter of the childForm, then activeForm will be equal to the childForm parameter


			activeForm = childForm; // this way we stored the active form and close the form and opening an another form
			childForm.TopLevel = false;//now we indicate that the childForm is not of the top level that is it will behave like a control

			childForm.FormBorderStyle = FormBorderStyle.None;//we remove the border of the form

			childForm.Dock = DockStyle.Fill;// we set the dock property to fill to fill the entire container panel


			panel_changeform.Controls.Add(childForm);//Now we add the form to the list of controls in the container panel 

			panel_changeform.Tag = childForm;//we associate the form with the container panel

			childForm.BringToFront();//incase you put the logo on the panel we need to brinig the form to the front
			childForm.Show();//finally we show the childForm

		}*/
       
    }
}

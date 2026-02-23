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
    public partial class form_classSchedule : Form
    {
        public form_classSchedule()
        {
            InitializeComponent();
        }


        public void refreshView() {
            if (comboBox_filter.SelectedIndex == 0)
            {
                dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().displayCurrentClassSchedules();
            }
            else if (comboBox_filter.SelectedIndex == 1)
            {
                dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().displayAllClassSchedule();
            }
        }
        private void button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            Form_AddClassSchedule facs = new Form_AddClassSchedule(this);
            if (Application.OpenForms["Form_AddClassSchedule"] == null)
            {
                facs.Show();
                Console.WriteLine("not already Open");

            }
            else
            {
                Console.WriteLine("already Open");
            }

            //new Class_FormBackgroundMain().background(new Form_AddClassSchedule());
           
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_cancelSched_Click(object sender, EventArgs e)
        {
            int countTable = dataGridView_classSchedule.Rows.Count;
            if (countTable > 0) {
                try
                {
                    int selectedIndex = dataGridView_classSchedule.CurrentRow.Index;
                    string value = dataGridView_classSchedule.Rows[selectedIndex].Cells[0].Value.ToString();
                    //Remove the selected Sched from the database
                    DialogResult result = MessageBox.Show("Are you sure you want to cancel this schedule?", "Cancel Schedule", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        //Approved
                        new MyClass.dbClass_admin().deleteDataRowClassSchedule(value);
                        MessageBox.Show("Schedule Class Deleted");

                        //Refresh table
                        //dataGridView_classSchedule.DataSource = null;
                        //dataGridView_classSchedule.DataSource = dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().displayCurrentClassSchedules();
                        refreshView();

                        button_cancelSched.Enabled = false;
                        if (button_cancelSched.Enabled == false)
                        {
                            buttonCancelSchedDefaultAppearance();
                        }
                    }
                    else
                    {
                        //Disapproved
                    }
                }
                catch (MySql.Data.MySqlClient.MySqlException x)
                {
                    MessageBox.Show(this, "Mysql Error problem: " + x.Message, "Mysql Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception x)
                {
                    MessageBox.Show(this, x.Message, "Error Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
           
           
            //Refresh the Table
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            //Search all cells 
            dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().searchAllCellsInClassSchedule(textBox_search.Text.Trim());
        }

        private void form_classSchedule_Load(object sender, EventArgs e)
        {
            //Display Class Schedule
            dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().displayCurrentClassSchedules();

            //Combobox Filter
            comboBox_filter.Items.Add("Current");
            comboBox_filter.Items.Add("All");
            comboBox_filter.SelectedIndex = 0;

            //start time_ticker
            timer_refresh.Start();
        }

        private void comboBox_filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if(comboBox_filter.SelectedIndex == 0)
            //{
            //    dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().displayCurrentClassSchedules();
            //}else if(comboBox_filter.SelectedIndex == 1)
            //{
            //    dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().displayAllClassSchedule();
            //}
            refreshView();
           
        }

        private void timer_refresh_Tick(object sender, EventArgs e)
        {            
            //if (button_manage.Enabled == true) {
            //    if (textBox_search.Lines.Length == 0)
            //    {
            //        if (comboBox_filter.SelectedIndex == 0)
            //        {
            //            //Display Class Schedule
            //            dataGridView_classSchedule.DataSource = new MyClass.dbClass_admin().displayCurrentClassSchedules();
            //        }
            //    }
            //}                   
        }

        private void dataGridView_classSchedule_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            button_cancelSched.Enabled = true;
            buttonCancelSchedEnabledAppearance();
            if (dataGridView_classSchedule.RowCount < 0)
            {
                button_cancelSched.Enabled = false;
                buttonCancelSchedDefaultAppearance();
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

        private void button_manage_Click(object sender, EventArgs e)
        {
            if (button_manage.Enabled == true)
            {
                button_add.Visible = true;
                button_cancel.Visible = true;
                button_cancelSched.Visible = true;
                button_manage.Enabled = false;
                if ( button_manage.Enabled == false )
                {
                    buttonManageDefaultAppearance();
                }
            }
            
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            button_add.Visible = false;
            button_cancel.Visible = false;
            button_cancelSched.Visible = false;
            button_manage.Enabled = true;
            if ( button_manage.Enabled == true ) 
            {
                buttonManageEnabledAppearance();
            }
            
        }

        #region Button Appearance
        private void buttonManageDefaultAppearance()
        {
            this.button_manage.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
            this.button_manage.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
            this.button_manage.ForeColor = Color.White;
        }
        private void buttonManageEnabledAppearance()
        {
            this.button_manage.ForeColor = Color.White;
            this.button_manage.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            this.button_manage.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
        }
        private void buttonCancelSchedDefaultAppearance()
        {
            this.button_cancelSched.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
            this.button_cancelSched.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ), ( ( int ) ( ( ( byte ) ( 178 ) ) ) ));
            this.button_cancelSched.ForeColor = Color.White;
        }
        private void buttonCancelSchedEnabledAppearance()
        {
            this.button_cancelSched.ForeColor = Color.White;
            this.button_cancelSched.FlatAppearance.BorderColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
            this.button_cancelSched.BackColor = Color.FromArgb(( ( int ) ( ( ( byte ) ( 233 ) ) ) ), ( ( int ) ( ( ( byte ) ( 63 ) ) ) ), ( ( int ) ( ( ( byte ) ( 81 ) ) ) ));
        }
        #endregion
    }
}

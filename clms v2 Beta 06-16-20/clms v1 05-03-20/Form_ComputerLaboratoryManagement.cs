using clms_v1_05_03_20.MyClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20
{
    public partial class Form_ComputerLaboratoryManagement : Form
    {
        public Form_ComputerLaboratoryManagement()
        {
            InitializeComponent();
        }

        public void refreshTable()
        {
            //Refresh table every 1sec
            if (comboBox_filter.SelectedItem.ToString() == "Laboratory")
            {
                //Display All Computer Laboratory
                dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllLaboratory();
            }
            else if (comboBox_filter.SelectedItem.ToString() == "Units")
            {
                //Display All Register Unit
                dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllRegisterUnits();
            }
        }

        private void button_manage_Click(object sender, EventArgs e)
        {
            showChoiceManagement();
        }
        private void button_cancel_Click(object sender, EventArgs e)
        {
            hideChoiceManagement();
        }
        private void showChoiceManagement()
        {


            if (comboBox_filter.SelectedIndex == 0)
            {
                button_add.Show();
                button_remove.Show();
                button_cancel.Show();
                button_manage.Hide();
            }
            else
            {
                button_remove.Show();
                button_cancel.Show();
                button_manage.Hide();
            }
        }
        private void hideChoiceManagement()
        {
            button_add.Hide();
            button_remove.Hide();
            button_cancel.Hide();
            button_manage.Show();
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            //new Class_FormBackgroundMain().background(new Form_AddComputerLaboratory());

            Form_AddComputerLaboratory facl = new Form_AddComputerLaboratory(this);
            if (Application.OpenForms["Form_AddComputerLaboratory"] == null)
            {
                facl.Show();
                Console.WriteLine("not already Open");

            }
            else
            {
                Console.WriteLine("already Open");
            }

        }

        private void Form_ComputerLaboratoryManagement_Load(object sender, EventArgs e)
        {
            timer_refresh.Start();
            try
            {
                //Display All Register Unit
                dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllRegisterUnits();


                //item of filter combobox
                comboBox_filter.Items.Add("Laboratory");
                comboBox_filter.Items.Add("Units");
                comboBox_filter.SelectedIndex = 0;

                if (comboBox_filter.SelectedItem.ToString() == "Laboratory")
                {
                    //Display All Computer Laboratory
                    dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllLaboratory();
                }
                else if (comboBox_filter.SelectedItem.ToString() == "Units")
                {
                    //Display All Register Unit
                    dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllRegisterUnits();
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }



        }

        private void comboBox_filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            //When filter Index changed datagrid will reload based on selected Items
            if (comboBox_filter.SelectedItem.ToString() == "Laboratory")
            {
                //Display All Computer Laboratory
                dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllLaboratory();
            }
            else if (comboBox_filter.SelectedItem.ToString() == "Units")
            {
                //Display All Register Unit
                dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllRegisterUnits();
            }
        }

        private void button_remove_Click(object sender, EventArgs e)
        {
            if (dataGridView_addfacultydisplay.Rows.Count > 0)
            {
                try
                {
                    //Delete Register Unit or Laboatory
                    int selectedIndex = dataGridView_addfacultydisplay.CurrentRow.Index;
                    string val = dataGridView_addfacultydisplay.Rows[selectedIndex].Cells[0].Value.ToString();


                    if (comboBox_filter.SelectedIndex == 0)
                    {
                        //Laboratory


                        DialogResult res = MessageBox.Show("Are you sure you want to delete this?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (res == DialogResult.Yes)
                        {
                            new MyClass.dbClass_admin().deleteDataRowComputerLaboratory(val);
                            MessageBox.Show("Data Deleted", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            refreshTable();
                        }
                    }
                    else if (comboBox_filter.SelectedIndex == 1)
                    {
                        //Unit
                        DialogResult res = MessageBox.Show("Are you sure you want to delete this?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (res == DialogResult.Yes)
                        {
                            new MyClass.dbClass_admin().deleteDataRowRegisteredUnit(val);
                            MessageBox.Show("Data Deleted", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            refreshTable();
                        }
                    }
                }
                catch (MySql.Data.MySqlClient.MySqlException x)
                {
                    MessageBox.Show("MySql Exception: " + x.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }

        }

        private void label_closePanel_Click(object sender, EventArgs e)
        {
            this.Close();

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
            //    if (button_manage.Visible == true) {
            //        //Refresh table every 1sec
            //        if (comboBox_filter.SelectedItem.ToString() == "Laboratory")
            //        {
            //            //Display All Computer Laboratory
            //            dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllLaboratory();
            //        }
            //        else if (comboBox_filter.SelectedItem.ToString() == "Units")
            //        {
            //            //Display All Register Unit
            //            dataGridView_addfacultydisplay.DataSource = new MyClass.dbClass_admin().displayAllRegisterUnits();
            //        }
            //}
        }
    }
}

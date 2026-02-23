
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
    public partial class form_meetingSchedule : Form
    {
        public form_meetingSchedule()
        {
            InitializeComponent();
        }
        public void refreshTable() {
            /*--Display All registered meeting schedules--*/
            if (comboBox_filter.SelectedIndex == 0)
            {
                dataGridView_meetingSchedule.DataSource = new MyClass.dbClass_admin().displayCurrentMeetingSchedule();
            }
            else
            {
                dataGridView_meetingSchedule.DataSource = new MyClass.dbClass_admin().displayAllMeetingSchedules();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Form_addMeetingSchedule fams = new Form_addMeetingSchedule();
            //fams.Show();
            // new Class_FormBackgroundMain().background(new Form_addMeetingSchedule());
            Form_addMeetingSchedule form = new Form_addMeetingSchedule(this);
            if (Application.OpenForms["Form_addMeetingSchedule"] == null)
            {
                form.Show();
                Console.WriteLine("not already Open");

            }
            else
            {
                Console.WriteLine("already Open");
            }

           
        }

        private void form_meetingSchedule_Load(object sender, EventArgs e)
        {

            refreshTable();
            //combobox filter
            comboBox_filter.Items.Add("Current");
            comboBox_filter.Items.Add("All");
            comboBox_filter.SelectedIndex = 0;
        }

        private void button_cancelMeeting_Click(object sender, EventArgs e)
        {

            int countTable = dataGridView_meetingSchedule.Rows.Count;
           

            if (countTable > 0) {
                //Cancel Meeting 
                try
                {
                    DialogResult sure = MessageBox.Show("Are sure you want to cancel this schedule?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (sure == DialogResult.Yes)
                    {
                        int selectedRowIndex = dataGridView_meetingSchedule.CurrentRow.Index;
                        string value = dataGridView_meetingSchedule.Rows[selectedRowIndex].Cells[0].Value.ToString();
                        new MyClass.dbClass_admin().deleteDataRowMeetingSchedule(value);
                        MessageBox.Show("Meeting Cancel Successfully","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        refreshTable();
                    }
                }
                catch (Exception x)
                {
                    MessageBox.Show(x.Message);
                }
            }
            

        }

        private void comboBox_filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            refreshTable();
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            //Searching all Cells of Meeting Schedule            
            try
            {
             dataGridView_meetingSchedule.DataSource = new MyClass.dbClass_admin().searchAllCellsInMeetingSchedule(textBox_search.Text);
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        private void dataGridView_meetingSchedule_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            button_cancelMeeting.Enabled = true;
            
            if (dataGridView_meetingSchedule.RowCount < 0) {
                button_cancelMeeting.Enabled = false;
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
                button_addMeetingSched.Visible = true;
                button_cancelMeeting.Visible = true;
                button_cancel.Visible = true;
                button_manage.Enabled = false;
                if ( button_manage.Enabled == false )
                {
                    buttonManageDefaultAppearance();
                }
            }
            
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            button_addMeetingSched.Visible = false;
            button_cancelMeeting.Visible = false;
            button_cancel.Visible = false;
            button_manage.Enabled = true;
            if ( button_manage.Enabled == true )
            {
                buttonManageEnabledAppearance();
            }
        }

        private void timer_refresh_Tick(object sender, EventArgs e)
        {
            //if (button_manage.Enabled == true) {
            //    if (textBox_search.TextLength == 0) {
            //        if (comboBox_filter.SelectedIndex == 0) {
            //            dataGridView_meetingSchedule.DataSource = new MyClass.dbClass_admin().displayCurrentMeetingSchedule();
            //        }
            //    }
            //}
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
        #endregion
    }
}

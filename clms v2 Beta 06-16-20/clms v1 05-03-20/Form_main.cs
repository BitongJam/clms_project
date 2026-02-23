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
    public partial class Form_main : Form
    {
		static string name = Form_login.Fname;
		static string id = Form_login.id;
        public Form_main()
        {
			
            InitializeComponent();
			
        }

		private void Form_main_Load(object sender, EventArgs e)
		{
			customizeMenu();
			MainPanelToFormHome();
		}

		#region Created Methods
			#region publicFunction

		public void MyCustom_FormMainDisabled(bool TrueOrFalse)
		{
			button_Home.Enabled = TrueOrFalse;
		}

		#endregion

			#region privatefunction


		private void customizeMenu()
		{

			panel_SessionScheduleSubMenu.Visible = false;
			panel_SettingsSubMenu.Visible = false;
			panel_UserAccountsSubMenu.Visible = false;
			panel_ReportsSubMenu.Visible = false;

		}
		public void hideSubMenu()
		{

			if (panel_SessionScheduleSubMenu.Visible == true)
				panel_SessionScheduleSubMenu.Visible = false;

			if (panel_SettingsSubMenu.Visible == true)
				panel_SettingsSubMenu.Visible = false;

			if (panel_UserAccountsSubMenu.Visible == true)
				panel_UserAccountsSubMenu.Visible = false;

			if (panel_ReportsSubMenu.Visible == true)
				panel_ReportsSubMenu.Visible = false;

		}
		private void showSubMenu(Panel subMenu)
		{
			if (subMenu.Visible == false)
			{
				hideSubMenu();
				subMenu.Visible = true;
			}
			else
				subMenu.Visible = false;
		}

		private void MainPanelToFormHome()
		{
			Form NewMainForm = new Form_Home();
			Panel panelchange = panel_DispalyChildForm;

			NewMainForm.TopLevel = false;//now we indicate that the childForm is not of the top level that is it will behave like a control

			NewMainForm.FormBorderStyle = FormBorderStyle.None;//we remove the border of the form

			NewMainForm.Dock = DockStyle.Fill;// we set the dock property to fill to fill the entire container panel


			panelchange.Controls.Add(NewMainForm);//Now we add the form to the list of controls in the container panel 

			panelchange.Tag = NewMainForm;//we associate the form with the container panel

			NewMainForm.BringToFront();//incase you put the logo on the panel we need to brinig the form to the front
			NewMainForm.Show();//finally we show the childForm
		}
		#endregion

			#region protectedfunction
		protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keydata)
		{
			//To Disable the Alt+F4 feature...
			if (keydata == (Keys.Alt | Keys.F4))
			{
				MessageBox.Show("Alr+F4 Disabled", "virus.exe");
				return true;
			}
			else
			{
				return base.ProcessCmdKey(ref msg, keydata);
			}
		}
		#endregion

			#region HomeSubMenu

		#endregion


			#region SessionScheduleSubMenu
		private void button_ClassSchedule_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new form_classSchedule(), panel_DispalyChildForm);
			hideSubMenu();
		}

		private void button_MeetingSchedule_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new form_meetingSchedule(), panel_DispalyChildForm);
			hideSubMenu();
		}
		private void button_SessionSchedule_Click(object sender, EventArgs e)
		{
			showSubMenu(panel_SessionScheduleSubMenu);
			//hideSubMenu();
		}
		#endregion

			#region SettingsSubMenu

		private void button_settings_Click(object sender, EventArgs e)
		{
			showSubMenu(panel_SettingsSubMenu);
			//hideSubMenu();
		}

		private void button_logs_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new form_Logs(), panel_DispalyChildForm);
			hideSubMenu();
		}
		private void button_Backupandrecovery_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_BackupAndRecovery(), panel_DispalyChildForm);
			hideSubMenu();
		}
		#endregion
		#endregion

		#region Button Action
		private void button_Home_Click(object sender, EventArgs e)
		{
			//panel_DispalyChildForm.Show();
			new ChangeChildForm().openChildForm(new Form_Home(), panel_DispalyChildForm);
			hideSubMenu();
		}

		private void button_Reports_Click(object sender, EventArgs e)
		{
			showSubMenu(panel_ReportsSubMenu);
		}

		private void button_exit_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Do you really want to Exit?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				MessageBox.Show("Admin Logging Out", "Loging Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
				this.Close();
				new Form_login().Show();
			}

		}

		private void button_ComLabReports_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_ComputerLaboratoryReports(), panel_DispalyChildForm);
			hideSubMenu();
		}

		private void button_ManualReporting_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_ManualReporting(), panel_DispalyChildForm);
			hideSubMenu();
		}

		private void button_Minimize_Click(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Minimized;
		}

		private void button_UserAccounts_Click(object sender, EventArgs e)
		{
			showSubMenu(panel_UserAccountsSubMenu);
			//hideSubMenu();
		}

		private void button_StudentAccounts_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new form_studentsAccounts(), panel_DispalyChildForm);
			hideSubMenu();
		}
		private void button_FacultyAccounts_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new form_facultyAccounts(), panel_DispalyChildForm);
			hideSubMenu();
		}
		private void button_computerLaboratoryManagement_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_ComputerLaboratoryManagement(), panel_DispalyChildForm);
			hideSubMenu();
		}
		private void button_adminAccount_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_AdminAccount(), panel_DispalyChildForm);
			hideSubMenu();
		}
		private void button_close_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Do you really want to Exit?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				this.Hide();
				new Form_login().Show();
			}
		}

		private void button_minimize_Click_1(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Minimized;
		}
		private void button_ovverideScrLck_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_override(), panel_DispalyChildForm);
			hideSubMenu();
		}
		#endregion

		#region Panel Action
		private void panel1_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.Left += e.X - lastPoint.X;
				this.Top += e.Y - lastPoint.Y;
			}
		}
		Point lastPoint;
		private void panel1_MouseDown(object sender, MouseEventArgs e)
		{
			lastPoint = new Point(e.X, e.Y);
		}
		#endregion

		// #region openCloseForm
		/* private Form activeForm = null;
		 private void openChildForm(Form childForm)
		 {
			 //open single form inside container panel

			 if (activeForm != null)//if active form is different from null, we close the active form
				 activeForm.Close(); // if there is an active form we close it

			 //we save the form that open in the active form variable, to do this we create a form type parameter of the childForm, then activeForm will be equal to the childForm parameter


			 activeForm = childForm; // this way we stored the active form and close the form and opening an another form
			 childForm.TopLevel = false;//now we indicate that the childForm is not of the top level that is it will behave like a control

			 childForm.FormBorderStyle = FormBorderStyle.None;//we remove the border of the form

			 childForm.Dock = DockStyle.Fill;// we set the dock property to fill to fill the entire container panel


			 panel_DispalyChildForm.Controls.Add(childForm);//Now we add the form to the list of controls in the container panel 

			 panel_DispalyChildForm.Tag = childForm;//we associate the form with the container panel

			 childForm.BringToFront();//incase you put the logo on the panel we need to brinig the form to the front
			 childForm.Show();//finally we show the childForm

		 }
		 #endregion
	 */
	}
}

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
	public partial class Form_main : Form
	{
		public static string id;
		public static string comlab;
		public static DateTime dateFrom;
		public static DateTime dateTo;
		public static string TimeIn;
		public static string TimeOut;
		public static string subjectCode;
		public static string subjectTitle;

		public static string module = Form_Screenlock.module;


		//string timeStart;
		string timeEnd;

		public Form_main()
		{
			InitializeComponent();
			FormHomeToPanelMain();			
		}

		#region UI created class
		private void FormHomeToPanelMain()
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

		public void HideSubPanel()
		{

			if (panel_SubMenu_MyClass.Visible == true)
				panel_SubMenu_MyClass.Visible = false;

			if (panel_SubMenu_Settings.Visible == true)
				panel_SubMenu_Settings.Visible = false;

		}

		private void ShowSubPanel(Panel SubMenu)
		{
			if (SubMenu.Visible == false)
			{
				HideSubPanel();
				SubMenu.Visible = true;
			}
			else
				SubMenu.Visible = false;
		}




		#endregion

		
		#region Button Actions
		private void button_close_Click(object sender, EventArgs e)
		{
			this.Close();
		}
		private void button8_Click(object sender, EventArgs e)
		{
			//new ChangeChildForm().openChildForm(new Form_ComputerLaboratoryManagement(), panel_DispalyChildForm);
			//HideSubPanel();
		}
		private void button_MyClass_Click(object sender, EventArgs e)
		{
			ShowSubPanel(panel_SubMenu_MyClass);

		}

		private void button_Settings_Click(object sender, EventArgs e)
		{
			ShowSubPanel(panel_SubMenu_Settings);
		}

		private void button_ClassList_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_ClassList(), panel_DispalyChildForm);
			HideSubPanel();
		}

		private void button_ClassAttendance_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_ClassAttendance(), panel_DispalyChildForm);
			HideSubPanel();
		}

		private void button_Home_Click(object sender, EventArgs e)
		{
			new ChangeChildForm().openChildForm(new Form_Home(), panel_DispalyChildForm);
		}

		private void button_Logout_Click(object sender, EventArgs e)
		{
			//string Comlab = Form_Screenlock.comLab;
			//string workstatioName = Form_Screenlock.workstationName;
			//string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
			//string currentTime = DateTime.Now.ToString("HH:mm:ss");
			//string facultyName = Form_Screenlock.name;
			//string id = Form_Screenlock.id;
			//string courseCode = Form_Screenlock.subjectCode;


			//if (MessageBox.Show("Do you really want to Logout?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
			//{
			//	MessageBox.Show("Faculty Logging Out", "Logging Out");
			//	new MyClasses.dbclass_faculty().logWorkstation(workstatioName,Comlab,currentDate,currentTime,courseCode,id,facultyName,"logout");//Loging out

			//	new Form_Screenlock().Show();
			//	this.Hide();
			//}
			this.Close();
		}

		private void button_Minimize_Click(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Minimized;
		}
		#endregion

		#region Panel Actions
		private void panel7_MouseDown(object sender, MouseEventArgs e)
		{
			lastPoint = new Point(e.X, e.Y);
		}
		Point lastPoint;
		private void panel7_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.Left += e.X - lastPoint.X;
				this.Top += e.Y - lastPoint.Y;
			}
		}
		#endregion


		#region form actions
		private void Form_main_FormClosing(object sender, FormClosingEventArgs e)
		{
            try
            {
				//new Form_Screenlock().Show();
				string Comlab = Form_Screenlock.comLab;
				string workstatioName = Form_Screenlock.workstationName;
				string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
				string currentTime = DateTime.Now.ToString("HH:mm:ss");
				string facultyName = Form_Screenlock.name;
				string id = Form_Screenlock.id;
				string courseCode = Form_Screenlock.subjectCode;

				Console.WriteLine("Workstation Name:" + workstatioName);
				if (MessageBox.Show("Do you really want to Logout?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					MessageBox.Show("Faculty Logging Out", "Logging Out");
					string strTotalhrs = string.Empty;
					string type = string.Empty;
					if (module == "class")
					{
						type = "class";
						//DateTime dateOut = DateTime.Parse(new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, Comlab, "tbl_classschedule", "dateTo", "courseCode"));
						DateTime dateOut = DateTime.Now;
						/*Loging out*/

						/*log the total hours used this day*/
						//timeEnd = DateTime.Now.ToString("hh:mm tt");
						timeEnd = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, comlab, "tbl_classschedule", "timeOut", "courseCode");
						new MyClasses.dbclass_faculty().logWorkstation(workstatioName, Comlab, dateOut.ToString("yyyy-MM-dd"), timeEnd, courseCode, id, facultyName, "logout");

						TimeSpan totalHours = DateTime.Parse(timeEnd).Subtract(DateTime.Parse(Form_Screenlock.timeIn));
						strTotalhrs = totalHours.TotalHours.ToString();

						/*get the type class based on what module has been login*/
					}
					else if (module == "meeting")
					{
						type = "reservation";
						/*Loging out*/

						//DateTime dateOut = DateTime.Parse(new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, Comlab, "tbl_meetingschedule", "dateTo", "unqCode"));
						DateTime dateOut = DateTime.Now;
						/*log the total hours used this day*/
						//timeEnd = DateTime.Now.ToString("hh:mm tt");
						timeEnd = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(courseCode, Comlab, "tbl_meetingschedule", "timeOut", "unqCode");
						new MyClasses.dbclass_faculty().logWorkstation(workstatioName, Comlab, dateOut.ToString("yyyy-MM-dd"), timeEnd, courseCode, id, facultyName, "logout");

						TimeSpan totalHours = DateTime.Parse(timeEnd).Subtract(DateTime.Parse(Form_Screenlock.timeIn));
						strTotalhrs = totalHours.TotalHours.ToString();
						/*get the type class based on what module has been login*/
					}

					new MyClasses.dbclass_faculty().logOutForTotalHoursOfClass(courseCode, currentDate, strTotalhrs, type);
					e.Cancel = true;
					new Form_Screenlock().Show();
					Hide();
				}
				else
				{
					e.Cancel = true;
				}
			}
			catch(MySql.Data.MySqlClient.MySqlException x)
            {
				MessageBox.Show("MySQL Throw Exception: "+x.Message,"ERROR",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            catch(Exception x) {
				MessageBox.Show("Throw Exception: " + x.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			

		}

		private void Form_main_Load(object sender, EventArgs e)
		{
			Console.WriteLine("module: " + module);

			try
			{
				/*Method geting the time current time agter login*/
				//timeStart = DateTime.Now.ToString("hh:mm tt");
				/*Method getting the timelog from the database*/
				//timeStart = new MyClasses.dbclass_faculty().returnTimeInLog(DateTime.Now.ToString("yyyy-MM-dd"), Form_Screenlock.subjectCode);


				if (module == "class")
				{
					//timeStart = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(subjectCode, Form_Screenlock.comLab, "tbl_classschedule", "timeIn", "courseCode");
					//Test  Class Module
					label_idnumber.Text = "ID: " + Form_Screenlock.id;
					label_name.Text = "Name: " + Form_Screenlock.name;
					label_role.Text = "Class Code: " + Form_Screenlock.subjectCode + " Subject:" + Form_Screenlock.subjectName;//Not Yet Done
					label_comLab.Text = Form_Screenlock.comLab;

					id = Form_Screenlock.id;
					subjectCode = Form_Screenlock.subjectCode;
					comlab = label_comLab.Text;
					dateFrom = new MyClasses.dbclass_faculty().returnScheduleDateFrom(Form_Screenlock.subjectCode);
					dateTo = new MyClasses.dbclass_faculty().returnScheduleDateTo(Form_Screenlock.subjectCode);

					Console.WriteLine("Check DateFrom: " + dateFrom + " DateTo: " + dateTo);

					TimeIn = new MyClasses.dbclass_faculty().returnScheduleTimeIn(Form_Screenlock.subjectCode);
					TimeOut = new MyClasses.dbclass_faculty().returnScheduleTimeOut(Form_Screenlock.subjectCode);
				}
				else if (module == "meeting")
				{
					//timeStart = new MyClasses.dbclass_faculty().returnClassDateTimeComlumn(Form_Screenlock.subjectCode, Form_Screenlock.comLab, "tbl_meetingschedule", "timeIn", "unqCode");
					label_idnumber.Text = "ID: ";
					label_name.Text = "Name: " + Form_Screenlock.name;
					label_role.Text = "Class Code: " + " Subject:";//Not Yet Done
					label_comLab.Text = Form_Screenlock.comLab;

					//Temporary disabled
					button_ClassList.Enabled = false;
				}
			}
			catch (Exception x)
			{
				MessageBox.Show(x.Message);
			}


		}

		#endregion







	}
}

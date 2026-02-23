using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_Faculty_System.MyClasses;

namespace clms_Faculty_System
{
	public partial class form_main : Form
	{
		public form_main()
		{
			InitializeComponent();
			new ChangeChildForm().openChildForm(new Form_dashboard(), panel_changeform);
			
		}

		
		private void showhideSubMenu(Panel submenu)
		{
			if(submenu.Visible == false)
			{
				submenu.Visible = true;
				
			}
			else
			{
				submenu.Visible = false;

			}
		}

		


		public void MainForm_Enable(bool set)
		{
			this.Enabled = set;
		}
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_student_application
{
	public partial class Form_confirmLogout : Form
	{
		public Form_confirmLogout()
		{
			InitializeComponent();
		}

		private void Button_yes_Click(object sender, EventArgs e)
		{
			form_screenlock screenlock = new form_screenlock();
			form_timer timerFeature = new form_timer();

			timerFeature.Dispose();
			this.Hide();
			screenlock.Show();

			
		}

		private void Button_no_Click(object sender, EventArgs e)
		{
			this.Hide();
		}
	}
}

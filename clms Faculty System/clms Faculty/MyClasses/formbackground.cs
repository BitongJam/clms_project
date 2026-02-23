using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_Faculty.MyClasses
{
	class formbackground
	{
		public void background(Form foreground)
		{
			Form formbackground = new Form();

			try
			{
				using (foreground)
				{
					formbackground.StartPosition = FormStartPosition.Manual;
					formbackground.FormBorderStyle = FormBorderStyle.None;
					formbackground.Opacity = .70d;
					//formbackground.BackColor =colo ;
					formbackground.WindowState = FormWindowState.Maximized;
					formbackground.TopMost = true;
					formbackground.Location = foreground.Location;
					formbackground.ShowInTaskbar = false;
					formbackground.Show();

					foreground.Owner = formbackground;

					foreground.ShowDialog();
					formbackground.Dispose();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			finally
			{
				formbackground.Dispose();
			}
		}
	}
	
}

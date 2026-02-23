using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace clms_Faculty_System.MyClasses
{
	class submenu
	{
		public void hidesubmenu(Panel submenu)
		{
			if(submenu.Visible == true)
			{
				submenu.Visible = false;
			}
		}
		public void showsubmenu(Panel submenu)
		{
		}
	}
}

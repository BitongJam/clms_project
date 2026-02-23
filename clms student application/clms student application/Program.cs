using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_student_application
{
	static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		/// 
		public static string macAddress;
		public static string defconstr;
		//public static string pathFile = @"D:\studentCurConnStr.txt";
		public static string pathFile = @"C:\connectionStorage\studentCurConnStr.txt";
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			//try {
			//	macAddress = new ReturnMacAddress().GetMACAddress();
			//	//macAddress = "Dummy Address";
			//	if (new dbclass_student().checkUnitIFRegisteredToTheDB(macAddress) == true)
			//	{
			//		//Already Exist
			//		Application.Run(new form_screenlock());
			//	}
			//	else
			//	{
			//		Application.Run(new Form_StationRegistration());
			//	}
			//}
			//catch(Exception x)
			//         {
			//	MessageBox.Show(x.Message);
			//         }

			if (PriorProcess() == null)
			{
				RunApp();
			}
			else {
				MessageBox.Show("Another instance of the app is already running.","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
			}

			
		}

		private static void RunApp() {
			if (File.Exists(pathFile))
			{
				defconstr = File.ReadAllText(pathFile);
			}
			else
			{
				defconstr = "server=192.168.136.1;port=3306;username=root;password=;database=db_capsv2";
			}

			if (new dbclass_student().checkConnectionString(defconstr) == false)
			{
				MessageBox.Show("ERROR Connection String", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				Application.Run(new reconfigureConnectionString.Form_reconfigureConnection());
			}
			else
			{
				try
				{
					/*Actual Mac Address*/
					macAddress = new ReturnMacAddress().GetMACAddress();

					if (new dbclass_student().checkUnitIFRegisteredToTheDB(macAddress) == true)
					{
						/*Available for registration*/

						Application.Run(new Form_StationRegistration());
					}
					else
					{
						/*Already Registerd*/
						Application.Run(new form_screenlock());
					}
				}
				catch (Exception x)
				{
					MessageBox.Show(x.Message,"Error Connection",MessageBoxButtons.OK,MessageBoxIcon.Error);
					Application.Run(new reconfigureConnectionString.Form_reconfigureConnection());
				}
			}
		}

		private static Process PriorProcess(){
			// Returns a System.Diagnostics.Process pointing to
			// a pre-existing process with the same name as the
			// current one, if any; or null if the current process
			// is unique.
			Process curr = Process.GetCurrentProcess();
			Process[] procs = Process.GetProcessesByName(curr.ProcessName);
			foreach (Process p in procs)
			{
				if ((p.Id != curr.Id) &&
					(p.MainModule.FileName == curr.MainModule.FileName))
					return p;
			}
			return null;
		}
	}
}

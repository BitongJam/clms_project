using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_Faculty
{
	static class Program
	{
        static public string defconstr;
        public static string macAddress;
        //static public string pathFile = @"D:\facultyConStr.txt";
        static public string pathFile = @"C:\connectionStorage\facultyConStr.txt";
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);


            if (PriorProcess() == null)
            {
                RunApp();
            }
            else
            {
                MessageBox.Show("Another instance of the app is already running.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private static void RunApp() {
            if (File.Exists(pathFile))
            {
                defconstr = File.ReadAllText(pathFile);
            }
            else
            {
                defconstr = "server=localhost;port=3306;username=root;password=;database=db_caps2";
            }

            if (new MyClasses.dbclass_faculty().checkConnection(defconstr) == false)
            {
                MessageBox.Show("ERROR Connection String", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Run(new reconfigureConnection.Form_reconfigureConStr());
            }
            else
            {
                macAddress = new MyClasses.ReturnMacAddress().GetMACAddress();

                try
                {
                    if (new MyClasses.dbclass_faculty().checkIfThisUnitAlreadyRegisterd(macAddress))
                    {
                        Application.Run(new Form_Screenlock());
                    }
                    else
                    {
                        Application.Run(new Form_StationRegistration());

                    }
                }
                catch (Exception x)
                {
                    MessageBox.Show(x.Message,"Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Run(new reconfigureConnection.Form_reconfigureConStr());
                }
            }

        }

        private static Process PriorProcess()
        {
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

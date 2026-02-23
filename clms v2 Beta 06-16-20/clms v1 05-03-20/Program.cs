using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20
{
    static class Program
    {
        static public string defconstr;
        //static public string pathFile = @"D:\clmsCurrentCon.txt";
        static public string pathFile = @"C:\connectionStorage\clmsCurrentCon.txt";
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]     
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //int numberOfAdminAcc = Int32.Parse(new MyClass.dbClass_admin().returnCountOfAdminAcct());
            //if (numberOfAdminAcc == 0)
            //{
            //    Application.Run(new Form_StationRegistration());
            //}
            //else
            //{
            //    Application.Run(new Form_login());
            //}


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
                defconstr = "server=localhost;port=3306;username=root;password=password;database=db_clms";
            }

            if (new MyClass.dbClass_admin().checkConnectionString(defconstr) == false)
            {
                MessageBox.Show("ERROR Connection String", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Run(new reconfigureConnectionString.Form_reconfigureConnectionStr());
            }
            else
            {
                try
                {
                    int numberOfAdminAcc = Int32.Parse(new MyClass.dbClass_admin().returnCountOfAdminAcct());
                    if (numberOfAdminAcc == 0)
                    {
                        Application.Run(new Form_StationRegistration());
                    }
                    else
                    {
                        Application.Run(new Form_login());
                    }
                }
                catch (MySql.Data.MySqlClient.MySqlException x)
                {
                    Console.WriteLine(x.Message);
                    MessageBox.Show(x.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Run(new reconfigureConnectionString.Form_reconfigureConnectionStr());
                }

            }

            //Application.Run(new Form_AdminAccount());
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

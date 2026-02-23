using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20.MyClass
{
    class Class_FormBackgroundMain
    {
           public void background(Form foreground)
        {
            Form Class_FormBackgroundMain = new Form();

            try
            {
                using (foreground)
                {
                    Class_FormBackgroundMain.StartPosition = FormStartPosition.Manual;
                    Class_FormBackgroundMain.FormBorderStyle = FormBorderStyle.None;
                    Class_FormBackgroundMain.Opacity = .70d;
                    //Class_FormBackgroundMain.BackColor =colo ;
                    Class_FormBackgroundMain.WindowState = FormWindowState.Maximized;
                    Class_FormBackgroundMain.TopMost = true;
                    Class_FormBackgroundMain.Location = foreground.Location;
                    Class_FormBackgroundMain.ShowInTaskbar = false;
                    Class_FormBackgroundMain.Show();

                    foreground.Owner = Class_FormBackgroundMain;

                    foreground.ShowDialog();
                    Class_FormBackgroundMain.Dispose();

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Class_FormBackgroundMain.Dispose();
            }

        }
    }
}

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
    public partial class form_studentsAccounts : Form
    {
        public form_studentsAccounts()
        {
            InitializeComponent();
        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelClose_login_form_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }
    }
}

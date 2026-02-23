using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20
{
    public partial class Form_override : Form
    {
        public Form_override()
        {
            InitializeComponent();
        }

        private void Form_override_Load(object sender, EventArgs e)
        {
            //Load Combobox Computer Lab
            comboBox_comLab.DisplayMember = "name";
            comboBox_comLab.DataSource = new MyClass.dbClass_admin().displayAllLaboratory();

            //Load Datagrid
            dataGridView_clStatus.DataSource = new MyClass.dbClass_admin().displayComLabScreenStatus();

            //Load Ovverrid Code
            textBox_gen.Text = new MyClass.dbClass_admin().returnOvverideScrnLckCode();
        }

        private void button_disable_Click(object sender, EventArgs e)
        {
            try
            {
                new MyClass.dbClass_admin().updateComLabScreenLock(comboBox_comLab.Text, "false");

                //Load Datagrid
                dataGridView_clStatus.DataSource = new MyClass.dbClass_admin().displayComLabScreenStatus();
            }
            catch (Exception x) {
                Console.WriteLine(x.Message);
            }
           
        }

        private void button_gen_Click(object sender, EventArgs e)
        {
            int length = 4;
            StringBuilder str_build = new StringBuilder();
            Random random = new Random();

            char letter;
            for (int i = 0; i < length; i++) {
                double flt = random.NextDouble();
                int shift = Convert.ToInt32(Math.Floor(25 * flt));
                letter = Convert.ToChar(shift + 65);
                str_build.Append(letter);
            }

            textBox_gen.Text = str_build.ToString();

            //Update Code
            new MyClass.dbClass_admin().updateOverrideScrnlockCode(textBox_gen.Text);
            //Load Ovverrid Code
            textBox_gen.Text = new MyClass.dbClass_admin().returnOvverideScrnLckCode();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                new MyClass.dbClass_admin().updateComLabScreenLock(comboBox_comLab.Text, "true");

                //Load Datagrid
                dataGridView_clStatus.DataSource = new MyClass.dbClass_admin().displayComLabScreenStatus();
            }
            catch (Exception x)
            {
                Console.WriteLine(x.Message);
            }
        }
    }
}

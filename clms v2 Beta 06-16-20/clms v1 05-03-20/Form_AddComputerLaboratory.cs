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
    public partial class Form_AddComputerLaboratory : Form
    {
        private readonly Form_ComputerLaboratoryManagement form = new Form_ComputerLaboratoryManagement();
        public Form_AddComputerLaboratory(Form_ComputerLaboratoryManagement frm)
        {
            InitializeComponent();
            form = frm;
        }

        private void labelClose_addComputerLaboratory_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_submit_Click(object sender, EventArgs e)
        {
            //Insert Computer Lab to the database
            if (!string.IsNullOrEmpty(textBox_ComputerLaboratory.Text) || !string.IsNullOrWhiteSpace(textBox_ComputerLaboratory.Text))
            {
                try
                {
                    DialogResult result = MessageBox.Show("Are you sure you want to continue this?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        new MyClass.dbClass_admin().registerComputerLab(textBox_ComputerLaboratory.Text);
                        MessageBox.Show("New record has been Successfully Added", "Succesful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        result = MessageBox.Show("Would you like to Add New Record?", "Add New", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.Yes)
                        {
                            new Form_AddComputerLaboratory(form).Show();
                        }

                        form.refreshTable();
                        this.Close();
                    }
                }
                catch (Exception x)
                {
                    MessageBox.Show(x.Message);
                }
            }
            else {
                MessageBox.Show("‘All fields must be filled","Problem",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            
            
            
        }

        private void labelCloseMouseEnter(object sender, EventArgs e)
        {
            labelClose.Visible = true;
        }

        private void labelCloseMouseLeave(object sender, EventArgs e)
        {
            labelClose.Visible = false;
        }

        private void textBox_ComputerLaboratory_KeyPress(object sender, KeyPressEventArgs e)
        {
            char pressed = e.KeyChar;
            if (!char.IsLetterOrDigit(pressed) && pressed != (char)Keys.Back) {
                e.Handled = true;
            }
        }

        private void panel1_MouseMove( object sender, MouseEventArgs e )
        {
            if ( e.Button == MouseButtons.Left )
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }
        Point lastPoint;
        private void panel1_MouseDown( object sender, MouseEventArgs e )
        {
            lastPoint = new Point(e.X, e.Y);
        }
        
    }
}

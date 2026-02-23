using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20.MyClass
{
	class ChangeChildForm
	{
		private static Form activeForm = null;
		public void openChildForm(Form childForm, Panel panelchange)
		{

            //open single form inside container panel

            if (activeForm != null)//if active form is different from null, we close the active form
            {
                activeForm.Hide(); // if there is an active form we close it
            }


            //we save the form that open in the active form variable, to do this we create a form type parameter of the childForm, then activeForm will be equal to the childForm parameter


            activeForm = childForm; // this way we stored the active form and close the form and opening an another form
			childForm.TopLevel = false;//now we indicate that the childForm is not of the top level that is it will behave like a control

			childForm.FormBorderStyle = FormBorderStyle.None;//we remove the border of the form

			childForm.Dock = DockStyle.Fill;// we set the dock property to fill to fill the entire container panel


			panelchange.Controls.Add(childForm);//Now we add the form to the list of controls in the container panel 

			panelchange.Tag = childForm;//we associate the form with the container panel

			childForm.BringToFront();//incase you put the logo on the panel we need to brinig the form to the front
			childForm.Show();//finally we show the childForm

		}

	
	}
}

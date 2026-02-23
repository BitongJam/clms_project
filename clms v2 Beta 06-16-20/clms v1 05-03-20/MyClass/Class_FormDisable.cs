using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20.MyClass
{
	class Class_FormDisable
	{
		public void SetFormOwning(Form OtherForm,Form OriginalForm)
		{
			OtherForm.Owner = OriginalForm;
			OtherForm.Show();
		}

		public void DisablingTheOwnForm(Form TheSetForm, Form TheOwnedForm)
		{
			
			//(TheSetForm.Owner as TheOwnedForm).Enabled = false;
		}
	}
}

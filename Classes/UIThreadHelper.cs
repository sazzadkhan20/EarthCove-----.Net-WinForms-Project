using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EarthCove.Classes
{
    public class UIThreadHelper
    {
        public static void ShowFormSafe(Form form)
        {
            if (form == null)
                throw new ArgumentNullException(nameof(form));

            if (form.InvokeRequired)
            {
                form.Invoke(new Action(() => form.Show()));
            }
            else
            {
                form.Show();
            }
        }
    }
}

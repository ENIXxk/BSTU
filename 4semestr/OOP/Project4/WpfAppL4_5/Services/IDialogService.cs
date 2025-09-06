using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppL4_5.Services
{
    public interface IDialogService
    {
        void ShowMessage(string text, string caption);
        bool Confirm(string text, string caption);
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfAppL4_5.Services
{
    public class DialogService : IDialogService
    {
        public void ShowMessage(string text, string caption)
            => MessageBox.Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Information);

        public bool Confirm(string text, string caption)
            => MessageBox.Show(text, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

}

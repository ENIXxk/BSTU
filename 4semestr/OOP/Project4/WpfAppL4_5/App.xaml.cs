using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace WpfAppL4_5
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Mouse.OverrideCursor = Cursors.Hand;
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Mouse.OverrideCursor = null;
            base.OnExit(e);
        }
    }
}

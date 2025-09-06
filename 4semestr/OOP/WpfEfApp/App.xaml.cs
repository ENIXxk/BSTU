using System.Configuration;
using System.Data;
using System.Windows;
using WpfEfApp.Data;
using Microsoft.EntityFrameworkCore;

namespace WpfEfApp {
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            using var context = new AppDbContext();
            context.Database.Migrate();
        }
    }
}

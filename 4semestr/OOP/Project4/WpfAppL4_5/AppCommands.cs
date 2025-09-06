using System.Windows.Input;

namespace WpfAppL4_5
{
    public static class AppCommands
    {
        public static RoutedUICommand SaveProfile { get; } = new RoutedUICommand(
            "Сохранить профиль", "SaveProfile", typeof(AppCommands));
    }
}

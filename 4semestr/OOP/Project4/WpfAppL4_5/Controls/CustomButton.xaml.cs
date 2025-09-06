    using System.Windows;
    using System.Windows.Controls;
using System.Windows.Input;

    namespace WpfAppL4_5.Controls
    {
    public partial class CustomButton : UserControl
    {
        public CustomButton()
        {
            InitializeComponent();
        }

        public static readonly RoutedEvent DirectClickEvent =
            EventManager.RegisterRoutedEvent("DirectClick", RoutingStrategy.Direct,
            typeof(RoutedEventHandler), typeof(CustomButton));

        public event RoutedEventHandler DirectClick
        {
            add => AddHandler(DirectClickEvent, value);
            remove => RemoveHandler(DirectClickEvent, value);
        }

        public static readonly RoutedEvent BubbleClickEvent =
            EventManager.RegisterRoutedEvent("BubbleClick", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(CustomButton));

        public event RoutedEventHandler BubbleClick
        {
            add => AddHandler(BubbleClickEvent, value);
            remove => RemoveHandler(BubbleClickEvent, value);
        }

        public static readonly RoutedEvent TunnelClickEvent =
            EventManager.RegisterRoutedEvent("TunnelClick", RoutingStrategy.Tunnel,
            typeof(RoutedEventHandler), typeof(CustomButton));

        public event RoutedEventHandler TunnelClick
        {
            add => AddHandler(TunnelClickEvent, value);
            remove => RemoveHandler(TunnelClickEvent, value);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(DirectClickEvent, sender));
            RaiseEvent(new RoutedEventArgs(BubbleClickEvent, sender));
        }

        private void Button_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(TunnelClickEvent, sender));
        }

    }

}
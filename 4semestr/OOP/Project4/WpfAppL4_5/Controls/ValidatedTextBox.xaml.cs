using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfAppL4_5.Controls
{
    public partial class ValidatedTextBox : UserControl
    {
        public ValidatedTextBox()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(
                "Label",
                typeof(string),
                typeof(ValidatedTextBox),
                new PropertyMetadata(""));

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                "Value",
                typeof(int),
                typeof(ValidatedTextBox),
                new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceValue),
                ValidateValue);

        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register(
                "MinValue",
                typeof(int),
                typeof(ValidatedTextBox),
                new PropertyMetadata(0));

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(
                "MaxValue",
                typeof(int),
                typeof(ValidatedTextBox),
                new PropertyMetadata(100));

        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public int MinValue
        {
            get => (int)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }

        public int MaxValue
        {
            get => (int)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        private static bool ValidateValue(object value)
        {
            if (value is int intValue)
            {
                return intValue >= 0 || intValue < 0;
            }
            return false;
        }

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            var control = (ValidatedTextBox)d;
            int value = (int)baseValue;

            if (value < control.MinValue) return control.MinValue;
            if (value > control.MaxValue) return control.MaxValue;
            return value;
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

    }
}

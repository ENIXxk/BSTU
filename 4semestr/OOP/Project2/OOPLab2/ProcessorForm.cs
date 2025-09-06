using System;
using System.Windows.Forms;

namespace OOPLab2
{
    public partial class ProcessorForm : Form
    {
        public Processor SelectedProcessor { get; private set; } 
        public ProcessorForm()
        {
            InitializeComponent();
            button1.Click += Button1_Click;
            ToBackBtn.Click += BackBtn_Click;
        }
        private void BackBtn_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            string manufacturer = checkedListBox1.SelectedItem?.ToString() ?? "Unknown";
            string series = GetSelectedSeries();
            int coreCount = (int)numericUpDown1.Value;
            string baseFrequency = comboBox1.SelectedItem?.ToString() ?? "0.0";
            string architectureBitness = checkedListBox2.SelectedItem?.ToString() ?? "64";
            string cacheL1 = listBox1.SelectedItem?.ToString() ?? "0";
            string cacheL2 = listBox2.SelectedItem?.ToString() ?? "0";
            string cacheL3 = listBox3.SelectedItem?.ToString() ?? "0";
            SelectedProcessor = new Processor(manufacturer, series, coreCount,
                                   baseFrequency, baseFrequency, architectureBitness,
                                   cacheL1, cacheL2, cacheL3);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private string GetSelectedSeries()
        {
            if (radioButton1.Checked)
                return "Xeon";
            if (radioButton2.Checked)
                return "Core i7";
            if (radioButton3.Checked)
                return "Ryzen 5";
            if (radioButton4.Checked)
                return "Ryzen 7";
            return string.Empty;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace OOPLab2
{
    public partial class SearchForm : Form
    {
        private List<Computer> comps;
        public List<Computer> results;
        private TextBox SearchBox;
        private CheckBox RegexCheckBox;
        private ListBox ResultsListBox;
        private Button SearchButton;

        public SearchForm() { }

        private bool searchByGraphCard = false;

        public SearchForm(List<Computer> computers, bool searchByGraphCard = false)
        {
            this.comps = computers;
            this.searchByGraphCard = searchByGraphCard;
            InitializeComponents();
        }


        private void InitializeComponents()
        {
            ClientSize = new Size(600, 450);

            SearchBox = new TextBox
            {
                Left = 10,
                Top = 10,
                Width = 300,  
                Height = 25   
            };

            RegexCheckBox = new CheckBox
            {
                Left = 320,  
                Top = 10,
                Width = 150, 
                Height = 25, 
                Text = "Использовать RegExp"
            };

            ResultsListBox = new ListBox
            {
                Left = 10,
                Top = 45,  
                Width = 570, 
                Height = 350
            };

            SearchButton = new Button
            {
                Left = 10,
                Top = 400,  
                Width = 100, 
                Height = 30, 
                Text = "Искать"
            };

            SearchButton.Click += SearchButton_Click;
            RegexCheckBox.Checked = false;
            Controls.Add(SearchBox);
            Controls.Add(RegexCheckBox);
            Controls.Add(ResultsListBox);
            Controls.Add(SearchButton);
        }

private void SearchButton_Click(object sender, EventArgs e)
{
    results = null;
    string query = SearchBox.Text;
    if (string.IsNullOrWhiteSpace(query)) return;

    if (RegexCheckBox.Checked)
    {
        try
        {
            Regex regex = new Regex(query, RegexOptions.IgnoreCase);
            results = searchByGraphCard
                ? comps.Where(c => regex.IsMatch(c.GraphCard)).ToList()
                : comps.Where(c => regex.IsMatch(c.TypeComp)).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка в регулярном выражении: {ex.Message}");
            return;
        }
    }
    else
    {
        results = searchByGraphCard
            ? comps.Where(c => c.GraphCard.Equals(query, StringComparison.OrdinalIgnoreCase)).ToList()
            : comps.Where(c => c.TypeComp.Equals(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }
    
    ResultsListBox.Items.Clear();
    DisplayComputers(results);
}


        private void DisplayComputers(List<Computer> computers)
        {
            if (computers == null || computers.Count == 0)
            {
                ResultsListBox.Items.Clear();
                ResultsListBox.Items.Add("Нет данных для отображения.");
                return;
            }

            ResultsListBox.Items.Clear();
            foreach (var computer in computers)
            {
                string[] lines = new string[]
                {
            $"- Тип: {computer.TypeComp ?? "Не указано"}",
            $"  Графическая карта: {computer.GraphCard ?? "Не указана"}",
            $"  RAM: {(computer.RAMSize > 0 ? computer.RAMSize + " ГБ" : "Не указано")} {computer.RAMType ?? "Не указана"}",
            $"  ROM: {(computer.ROMSize > 0 ? computer.ROMSize + " ГБ" : "Не указано")} {computer.ROMType ?? "Не указана"}",
            $"  Процессор: {(computer.Processor != null ? computer.Processor.Manufacturer + " " + computer.Processor.Series : "Не указан")}",
            $"  Стоимость: {computer.Cost} у.е.",
            $"  Дата покупки: {computer.buyDate.ToShortDateString()}"
                };
                ResultsListBox.Items.AddRange(lines);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel.DataAnnotations;

namespace OOPLab2
{
    public partial class ExtentedSearchForm : Form
    {
        private List<Computer> computers;
        public List<Computer> Results { get; private set; }

        public ExtentedSearchForm(List<Computer> computers)
        {
            InitializeComponent();
            this.computers = computers;
            Results = new List<Computer>();
            PopulateFilters();
            buttonSearch.Click += ButtonSearch_Click;
        }

        private void PopulateFilters()
        {
            comboBoxGraphCard.Items.AddRange(computers.Select(c => c.GraphCard).Distinct().ToArray());
        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            if (comboBoxGraphCard.SelectedItem == null &&
                comboBoxType.SelectedItem == null &&
                numericUpDownMinRAM.Value == numericUpDownMinRAM.Minimum &&
                numericUpDownMaxRAM.Value == numericUpDownMaxRAM.Maximum &&
                numericUpDownMinPrice.Value == numericUpDownMinPrice.Minimum &&
                numericUpDownMaxPrice.Value == numericUpDownMaxPrice.Maximum)
            {
                MessageBox.Show("Выберите хотя бы один критерий для поиска!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedGraphCard = comboBoxGraphCard.SelectedItem?.ToString();
            string selectedType = comboBoxType.SelectedItem?.ToString();
            int minRAM = (int)numericUpDownMinRAM.Value;
            int maxRAM = (int)numericUpDownMaxRAM.Value;
            decimal minPrice = numericUpDownMinPrice.Value;
            decimal maxPrice = numericUpDownMaxPrice.Value;

            Results = computers.Where(c =>
                (string.IsNullOrEmpty(selectedGraphCard) || c.GraphCard == selectedGraphCard) &&
                (string.IsNullOrEmpty(selectedType) || c.TypeComp == selectedType) &&
                (c.RAMSize >= minRAM && c.RAMSize <= maxRAM) &&
                (c.Cost >= minPrice && c.Cost <= maxPrice)
            ).ToList();
            listBoxResults.Items.Clear();
            if (Results.Count > 0)
            {
                foreach (var comp in Results)
                {
                    string[] lines = new string[]
               {
            $"- Тип: {comp.TypeComp ?? "Не указано"}",
            $"  Графическая карта: {comp.GraphCard ?? "Не указана"}",
            $"  RAM: {(comp.RAMSize > 0 ? comp.RAMSize + " ГБ" : "Не указано")} {comp.RAMType ?? "Не указана"}",
            $"  ROM: {(comp.ROMSize > 0 ? comp.ROMSize + " ГБ" : "Не указано")} {comp.ROMType ?? "Не указана"}",
            $"  Процессор: {(comp.Processor != null ? comp.Processor.Manufacturer + " " + comp.Processor.Series : "Не указан")}",
            $"  Стоимость: {comp.Cost} у.е.",
            $"  Дата покупки: {comp.buyDate.ToShortDateString()}"
               };
                    listBoxResults.Items.AddRange(lines);
                }
                MessageBox.Show($"Найдено {Results.Count} компьютеров.");
            }
            else
            {
                MessageBox.Show("Компьютеры по данным критериям не найдены.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Serialization;
using Microsoft.VisualBasic;
//@"^(?=.*(?<type>(?:Ноутбук|Рабочая станция|Сервер))?.*$
namespace OOPLab2
{
    public partial class Form1 : Form
    {
        List<Computer> computers = new List<Computer>();
        List<Computer> computersCopy = new List<Computer>();
        private Processor selectedProcessor;
        bool flagShow = true;

        public Form1()
        {
            InitializeComponent();
            InitMenu();
            UpdateStatus("Программа запущена.");
            listBoxRAM.SelectedIndexChanged += ListBoxRAM_SelectedIndexChanged;
            costOfLab.Click += calculateTotalCost_Click;
            processorButton.Click += processorButton_Click;
            saveLab.Click += saveButton_Click;
            ExtentedSearchToolStrip.Click += ExtSearchButton_Click;
            ToForwardBtn.Click += ForwardBtn_Click;

            loadLab.Click += loadButton_Click;  
            numericUpDownRAM.Minimum = 1;
            numericUpDownRAM.Maximum = 16;
            numericUpDownRAM.Value = 1;
            ROMCapasityTrackBar.Minimum = 256;
            ROMCapasityTrackBar.Maximum = 4096;
            ROMCapasityTrackBar.Value = 256;
            ROMCapasityTrackBar.TickFrequency = 256;
            label6.Text = ROMCapasityTrackBar.Value.ToString() + " ГБ";
            statusStrip1.Text = DateTime.Now.ToString();

        }
        private void ForwardBtn_Click(object sender, EventArgs e)
        {
            ProcessorForm processorForm = new ProcessorForm();
            if (processorForm.ShowDialog() == DialogResult.OK)
            {
                selectedProcessor = processorForm.SelectedProcessor;
            }
        }
        private void UpdateStatus(string message)
        {
            StatusLabel1.Text = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} - {message} (Объектов: {computersCopy.Count})";
        }
        private void ExtSearchButton_Click(object sender, EventArgs e)
        {
            computersCopy = computers;
            ExtentedSearchForm searchForm = new ExtentedSearchForm(computersCopy);

            if (searchForm.ShowDialog() == DialogResult.OK)
            {
                computersCopy = searchForm.Results;

                if (computersCopy.Count > 0)
                {
                    MessageBox.Show("Результаты поиска обновлены.");
                }
                else
                {
                    MessageBox.Show("По заданным критериям компьютеры не найдены.");
                }

                DisplayComputers(computersCopy);
            }
        }

        private void InitMenu()
        {
            SearchNameToolStrip.Click += SearchByName_Click;
            SeacrhGPUToolStrip.Click += SearchByGPU_Click;
            SortPriceToolStrip.Click += SortByPrice_Click;
            SortRamToolStrip.Click += SortByRam_Click;
            SaveResultsToolStrip.Click += SaveResults_Click;
            AboutToolStrip.Click += ShowAboutInfo;
            SearchNameCopyToolStrip.Click += SearchByName_Click;
            SeacrhGPUCopyToolStrip.Click += SearchByGPU_Click;
            SortPriceCopyToolStrip.Click += SortByPrice_Click;
            SortRAMCopyToolStrip.Click += SortByRam_Click;
            SaveResultsCopyToolStrip.Click += SaveResults_Click;
            AboutCopyToolStrip.Click += ShowAboutInfo;
            DeleteToolStrip.Click += DeleteRes_Click;
            ClearToolStrip.Click += ClearRes_Click;
            HideShowBtn.Click += HideBtn_Click;
        }
        private void HideBtn_Click(object sender, EventArgs e) {
            if (flagShow)
            {
                SearchToolStrip.Visible = false;
                SortToolStrip.Visible = false;
                SaveResultsToolStrip.Visible = false;
                AboutToolStrip.Visible = false;
                ToolToolStrip.Visible = false;
                flagShow = false;
                HideShowBtn.Text = ">>";

            }
            else
            {
                SearchToolStrip.Visible = true;
                SortToolStrip.Visible = true;
                SaveResultsToolStrip.Visible = true;
                AboutToolStrip.Visible = true;
                ToolToolStrip.Visible = true;
                flagShow = true;
                HideShowBtn.Text = "<<";
            }
        }
        private void ClearRes_Click(object sender, EventArgs e)
        {
            if (computersCopy.Count == 0)
            {
                MessageBox.Show("Список компьютеров пуст.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            computersCopy.Clear();
            MessageBox.Show("Список компьютеров очищен.");
        }
        private void DeleteRes_Click(object sender, EventArgs e)
        {
            if (computersCopy.Count == 0)
            {
                MessageBox.Show("Список компьютеров пуст.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string computerInfo = "Выберите компьютер для удаления:\n\n";
            for (int i = 0; i < computersCopy.Count; i++)
            {
                computerInfo += $"{i + 1}. Тип: {computersCopy[i].TypeComp ?? "Не указано"}\n" +
                               $"   Графическая карта: {computersCopy[i].GraphCard ?? "Не указана"}\n" +
                               $"   RAM: {(computersCopy[i].RAMSize > 0 ? computersCopy[i].RAMSize + " ГБ" : "Не указано")}\n\n";
            }

            Form inputForm = new Form();
            inputForm.Text = "Удаление компьютера";
            inputForm.Size = new Size(400, 350);
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;

            Label label = new Label();
            label.Text = computerInfo;
            label.Location = new Point(20, 20);
            label.Size = new Size(360, 200);
            label.AutoSize = true;

            TextBox inputBox = new TextBox();
            inputBox.Location = new Point(20, 240);
            inputBox.Size = new Size(100, 20);
            inputBox.TabIndex = 0;

            Label inputLabel = new Label();
            inputLabel.Text = "Введите номер компьютера:";
            inputLabel.Location = new Point(20, 220);
            inputLabel.AutoSize = true;

            Button okButton = new Button();
            okButton.Text = "Удалить";
            okButton.Location = new Point(130, 240);
            okButton.Size = new Size(75, 25);
            okButton.Click += (object buttonSender, EventArgs buttonArgs) =>
            {
                string input = inputBox.Text;
                if (!string.IsNullOrWhiteSpace(input))
                {
                    if (int.TryParse(input, out int selectedIndex) &&
                        selectedIndex > 0 && selectedIndex <= computersCopy.Count)
                    {
                        Computer computerToDelete = computersCopy[selectedIndex - 1];
                        if (computersCopy.Remove(computerToDelete))
                        {
                            MessageBox.Show("Компьютер успешно удален из списка.", "Информация",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DisplayComputers(computersCopy);
                            UpdateStatus("Удален компьютер");
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при удалении компьютера.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        inputForm.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Введите корректный номер компьютера.", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.Location = new Point(215, 240);
            cancelButton.Size = new Size(75, 25);
            cancelButton.Click += (object cancelSender, EventArgs cancelArgs) =>
            {
                inputForm.DialogResult = DialogResult.Cancel;
            };

            inputForm.Controls.AddRange(new Control[] { label, inputBox, inputLabel, okButton, cancelButton });
            inputForm.AcceptButton = okButton;
            inputForm.CancelButton = cancelButton;

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                inputForm.Dispose();
            }
        }
        private void SearchByName_Click(object sender, EventArgs e)
        {
            OpenSearchForm();
        }
        private void SearchByGPU_Click(object sender, EventArgs e)
        {
            OpenSearchFormByGraphCard();
        }
        private void OpenSearchForm()
        {
            computersCopy = computers;
            SearchForm searchForm = new SearchForm(computersCopy);
            searchForm.ShowDialog();
            if (searchForm.results != null)
            {
                computersCopy = searchForm.results;
                MessageBox.Show("Результаты поиска обновлены");

            }
            
        }
        private void OpenSearchFormByGraphCard()
        {
            computersCopy = computers;
            SearchForm searchForm = new SearchForm(computersCopy, searchByGraphCard: true);
            searchForm.ShowDialog();
            if (searchForm.results != null)
            {
                computers = searchForm.results;
                MessageBox.Show("Результаты поиска обновлены");
            }
        }

        private void SortByPrice_Click(object sender, EventArgs e)
        {
            computersCopy = computers;
            computersCopy = computersCopy.OrderBy(c => c.Cost).ToList();
            MessageBox.Show("Сортировка по цене выполнена.");
            DisplayComputers(computersCopy);
            }

        private void SortByRam_Click(object sender, EventArgs e)
        {
            computersCopy = computers;
            computersCopy = computersCopy.OrderBy(c => c.RAMSize).ToList();
            MessageBox.Show("Сортировка по RAM выполнена.");
            DisplayComputers(computersCopy);
        }

        private void SaveResults_Click(object sender, EventArgs e)
        {
            SaveResultsToFile("results.json");
        }

        private void SaveResultsToFile(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(computersCopy, options);
            File.WriteAllText(filePath, json);
            MessageBox.Show("Результаты сохранены в JSON.");
        }
        private void ShowAboutInfo(object sender, EventArgs e)
        {
            MessageBox.Show("Лабораторная работа №3\nРазработчик: Шмат А.С.\nВерсия 1.0", "О программе");
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveComputersToFile("computers.json"); 
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            LoadComputersFromFile("computers.json");
        }

        private void SaveComputersToFile(string filePath)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize(computers, options);
            File.WriteAllText(filePath, json);
            MessageBox.Show("Данные успешно сохранены.");
        }

        private void LoadComputersFromFile(string filePath)
        {

            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                computers = JsonSerializer.Deserialize<List<Computer>>(json);
                computersCopy = computers;
            //    foreach (var computer in computers)
            //    {
            //        computerInfo += $"- Тип: {computer.TypeComp ?? "Не указано"}, " +
            //    $"Графическая карта: {computer.GraphCard ?? "Не указана"}, " +
            //    $"RAM: {(computer.RAMSize > 0 ? computer.RAMSize + " ГБ" : "Не указано")} {computer.RAMType ?? "Не указана"}, " +
            //    $"ROM: {(computer.ROMSize > 0 ? computer.ROMSize + " ГБ" : "Не указано")} {computer.ROMType ?? "Не указана"}, " +
            //    $"Процессор: {(computer.Processor != null ? computer.Processor.Manufacturer + " " + computer.Processor.Series : "Не указан")}, " +
            //    $"Стоимость: {computer.Cost} у.е., " + $"Дата покупки: {computer.buyDate}.\n";
                
            //}

                MessageBox.Show("Информация о компьютерах");
                DisplayComputers(computers);

            }
            else
            {
                MessageBox.Show("Файл не найден.");
            }
        }

        private void processorButton_Click(object sender, EventArgs e)
        {
            ProcessorForm processorForm = new ProcessorForm();
            if (processorForm.ShowDialog() == DialogResult.OK) 
            {
                selectedProcessor = processorForm.SelectedProcessor;
            }
        }
        private void calculateTotalCost_Click(object sender, EventArgs e)
        {
            decimal totalCost = CalculateTotalCost();
            MessageBox.Show($"Общая стоимость лаборатории: {totalCost} у.е.");
        }

        private decimal CalculateTotalCost()
        {
            decimal total = 0;
            foreach (var computer in computers)
            {
                total += computer.Cost;
            }
            return total;
        }
        private void ListBoxRAM_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedRAM = listBoxRAM.SelectedItem.ToString();
            if (selectedRAM == "DDR2") { numericUpDownRAM.Maximum = 4; }
            if (selectedRAM == "DDR3") { numericUpDownRAM.Maximum = 16; }
            if (selectedRAM == "DDR4") { numericUpDownRAM.Maximum = 128; }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            label6.Text = ROMCapasityTrackBar.Value.ToString() + " ГБ";
        }

        private void addToLab_Click(object sender, EventArgs e)
        {

            Computer computer = new Computer
            {
                TypeComp = GetSelectedComputerType() ?? "ПК",
                GraphCard = graphCardComboBox.SelectedItem?.ToString() ?? "Unknown",
                RAMType = listBoxRAM.SelectedItem?.ToString() ?? "Unknown",
                RAMSize = (int)numericUpDownRAM.Value,
                ROMType = checkedListBox1.SelectedItem?.ToString() ?? "Unknown",
                ROMSize = ROMCapasityTrackBar.Value,
                buyDate = dateTimePicker1.Value,
                Processor = selectedProcessor 
            };

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(computer);

            if (!Validator.TryValidateObject(computer, validationContext, validationResults, true))
            {
                string errors = string.Join("\n", validationResults.Select(r => r.ErrorMessage));
                MessageBox.Show($"Ошибка валидации:\n{errors}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            computer.Cost = computer.CalculatePrice();
            computers.Add(computer);
            computersCopy = computers;
            MessageBox.Show("Компьютер добавлен в лабораторию.");
            UpdateStatus("Добавлен новый компьютер");
        }
        private string GetSelectedComputerType()
        {
            if (laptopRadio.Checked)
                return "Ноутбук";
            if (workstatioRadio.Checked)
                return "Рабочая станция";
            if (serverRadio.Checked)
                return "Сервер";

            return string.Empty; 
        }
        private void DisplayComputers(List<Computer> computers)
        {
            if (computers == null || computers.Count == 0)
            {
                MessageBox.Show("Нет данных для отображения.");
                return;
            }

            string computerInfo = "";
            foreach (var computer in computers)
            {
                 computerInfo += $@"
                - Тип: {computer.TypeComp ?? "Не указано"}
                  Графическая карта: {computer.GraphCard ?? "Не указана"}
                  RAM: {(computer.RAMSize > 0 ? computer.RAMSize + " ГБ" : "Не указано")} {computer.RAMType ?? "Не указана"}
                  ROM: {(computer.ROMSize > 0 ? computer.ROMSize + " ГБ" : "Не указано")} {computer.ROMType ?? "Не указана"}
                  Процессор: {(computer.Processor != null ? computer.Processor.Manufacturer + " " + computer.Processor.Series : "Не указан")}
                  Стоимость: {computer.Cost} у.е.
                  Дата покупки: {computer.buyDate.ToShortDateString()}

                ";
            }
            MessageBox.Show(computerInfo);
        }
    }
}
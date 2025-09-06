namespace OOPLab2
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.laptopRadio = new System.Windows.Forms.RadioButton();
            this.workstatioRadio = new System.Windows.Forms.RadioButton();
            this.serverRadio = new System.Windows.Forms.RadioButton();
            this.graphCardComboBox = new System.Windows.Forms.ComboBox();
            this.numericUpDownRAM = new System.Windows.Forms.NumericUpDown();
            this.listBoxRAM = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.ROMCapasityTrackBar = new System.Windows.Forms.TrackBar();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.costOfLab = new System.Windows.Forms.Button();
            this.addToLab = new System.Windows.Forms.Button();
            this.processorButton = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.saveLab = new System.Windows.Forms.Button();
            this.loadLab = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.SearchToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SearchNameToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SeacrhGPUToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.ExtentedSearchToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SortToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SortPriceToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SortRamToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveResultsToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.поискToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SearchNameCopyToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SeacrhGPUCopyToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.ExtentedSearchCopyToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.сортировкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SortPriceCopyToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SortRAMCopyToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveResultsCopyToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.ClearToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutCopyToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.StatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.ToForwardBtn = new System.Windows.Forms.Button();
            this.HideShowBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRAM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ROMCapasityTrackBar)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 215);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Дата покупки";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Тип компьютера";
            // 
            // laptopRadio
            // 
            this.laptopRadio.AutoSize = true;
            this.laptopRadio.Checked = true;
            this.laptopRadio.Location = new System.Drawing.Point(41, 68);
            this.laptopRadio.Name = "laptopRadio";
            this.laptopRadio.Size = new System.Drawing.Size(84, 20);
            this.laptopRadio.TabIndex = 3;
            this.laptopRadio.TabStop = true;
            this.laptopRadio.Text = "Ноутбук";
            this.laptopRadio.UseVisualStyleBackColor = true;
            // 
            // workstatioRadio
            // 
            this.workstatioRadio.AutoSize = true;
            this.workstatioRadio.Location = new System.Drawing.Point(131, 68);
            this.workstatioRadio.Name = "workstatioRadio";
            this.workstatioRadio.Size = new System.Drawing.Size(140, 20);
            this.workstatioRadio.TabIndex = 4;
            this.workstatioRadio.Text = "Рабочая станция";
            this.workstatioRadio.UseVisualStyleBackColor = true;
            // 
            // serverRadio
            // 
            this.serverRadio.AutoSize = true;
            this.serverRadio.Location = new System.Drawing.Point(277, 68);
            this.serverRadio.Name = "serverRadio";
            this.serverRadio.Size = new System.Drawing.Size(77, 20);
            this.serverRadio.TabIndex = 5;
            this.serverRadio.Text = "Сервер";
            this.serverRadio.UseVisualStyleBackColor = true;
            // 
            // graphCardComboBox
            // 
            this.graphCardComboBox.FormattingEnabled = true;
            this.graphCardComboBox.Items.AddRange(new object[] {
            "Nvidia RTX 3060",
            "Intel Arc A750",
            "AMD Radeon RX 6600 XT",
            "AMD Radeon RX 6600",
            "Nvidia GeForce GTX 1660 Super",
            "Nvidia GeForce RTX 3070",
            "AMD Radeon RX 6700 XT"});
            this.graphCardComboBox.Location = new System.Drawing.Point(41, 143);
            this.graphCardComboBox.Name = "graphCardComboBox";
            this.graphCardComboBox.Size = new System.Drawing.Size(175, 24);
            this.graphCardComboBox.TabIndex = 7;
            this.graphCardComboBox.Text = "видеокарта";
            // 
            // numericUpDownRAM
            // 
            this.numericUpDownRAM.Location = new System.Drawing.Point(575, 80);
            this.numericUpDownRAM.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownRAM.Name = "numericUpDownRAM";
            this.numericUpDownRAM.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownRAM.TabIndex = 8;
            this.numericUpDownRAM.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // listBoxRAM
            // 
            this.listBoxRAM.FormattingEnabled = true;
            this.listBoxRAM.ItemHeight = 16;
            this.listBoxRAM.Items.AddRange(new object[] {
            "DDR2",
            "DDR3",
            "DDR4"});
            this.listBoxRAM.Location = new System.Drawing.Point(442, 80);
            this.listBoxRAM.Name = "listBoxRAM";
            this.listBoxRAM.Size = new System.Drawing.Size(110, 36);
            this.listBoxRAM.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(439, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Тип ОЗУ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(572, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Объем ОЗУ";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(41, 234);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(175, 22);
            this.dateTimePicker1.TabIndex = 12;
            // 
            // ROMCapasityTrackBar
            // 
            this.ROMCapasityTrackBar.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.ROMCapasityTrackBar.Location = new System.Drawing.Point(575, 215);
            this.ROMCapasityTrackBar.Name = "ROMCapasityTrackBar";
            this.ROMCapasityTrackBar.Size = new System.Drawing.Size(253, 56);
            this.ROMCapasityTrackBar.TabIndex = 13;
            this.ROMCapasityTrackBar.Tag = "";
            this.ROMCapasityTrackBar.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(582, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 16);
            this.label5.TabIndex = 14;
            this.label5.Text = "Объем ПЗУ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(679, 255);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "label6";
            // 
            // costOfLab
            // 
            this.costOfLab.Location = new System.Drawing.Point(159, 333);
            this.costOfLab.Name = "costOfLab";
            this.costOfLab.Size = new System.Drawing.Size(140, 57);
            this.costOfLab.TabIndex = 17;
            this.costOfLab.Text = "стоимость лаборатории";
            this.costOfLab.UseVisualStyleBackColor = true;
            // 
            // addToLab
            // 
            this.addToLab.Location = new System.Drawing.Point(14, 333);
            this.addToLab.Name = "addToLab";
            this.addToLab.Size = new System.Drawing.Size(109, 72);
            this.addToLab.TabIndex = 18;
            this.addToLab.Text = "добавление";
            this.addToLab.UseVisualStyleBackColor = true;
            this.addToLab.Click += new System.EventHandler(this.addToLab_Click);
            // 
            // processorButton
            // 
            this.processorButton.Location = new System.Drawing.Point(41, 112);
            this.processorButton.Name = "processorButton";
            this.processorButton.Size = new System.Drawing.Size(175, 23);
            this.processorButton.TabIndex = 19;
            this.processorButton.Text = "Выбор процессора";
            this.processorButton.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(439, 185);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 16);
            this.label7.TabIndex = 20;
            this.label7.Text = "Тип ПЗУ";
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Items.AddRange(new object[] {
            "SSD",
            "HDD"});
            this.checkedListBox1.Location = new System.Drawing.Point(433, 214);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(118, 38);
            this.checkedListBox1.TabIndex = 21;
            // 
            // saveLab
            // 
            this.saveLab.Location = new System.Drawing.Point(324, 333);
            this.saveLab.Name = "saveLab";
            this.saveLab.Size = new System.Drawing.Size(227, 37);
            this.saveLab.TabIndex = 22;
            this.saveLab.Text = "Сохранить лабораторию";
            this.saveLab.UseVisualStyleBackColor = true;
            // 
            // loadLab
            // 
            this.loadLab.Location = new System.Drawing.Point(324, 388);
            this.loadLab.Name = "loadLab";
            this.loadLab.Size = new System.Drawing.Size(227, 34);
            this.loadLab.TabIndex = 23;
            this.loadLab.Text = "Выгрузить лабораторию";
            this.loadLab.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SearchToolStrip,
            this.SortToolStrip,
            this.SaveResultsToolStrip,
            this.AboutToolStrip,
            this.ToolToolStrip});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(983, 28);
            this.menuStrip1.TabIndex = 24;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // SearchToolStrip
            // 
            this.SearchToolStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SearchNameToolStrip,
            this.SeacrhGPUToolStrip,
            this.ExtentedSearchToolStrip});
            this.SearchToolStrip.Name = "SearchToolStrip";
            this.SearchToolStrip.Size = new System.Drawing.Size(66, 24);
            this.SearchToolStrip.Text = "Поиск";
            // 
            // SearchNameToolStrip
            // 
            this.SearchNameToolStrip.Name = "SearchNameToolStrip";
            this.SearchNameToolStrip.Size = new System.Drawing.Size(237, 26);
            this.SearchNameToolStrip.Text = "по названию";
            // 
            // SeacrhGPUToolStrip
            // 
            this.SeacrhGPUToolStrip.Name = "SeacrhGPUToolStrip";
            this.SeacrhGPUToolStrip.Size = new System.Drawing.Size(237, 26);
            this.SeacrhGPUToolStrip.Text = "по видеокарте";
            // 
            // ExtentedSearchToolStrip
            // 
            this.ExtentedSearchToolStrip.Name = "ExtentedSearchToolStrip";
            this.ExtentedSearchToolStrip.Size = new System.Drawing.Size(237, 26);
            this.ExtentedSearchToolStrip.Text = "расширенный поиск";
            // 
            // SortToolStrip
            // 
            this.SortToolStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SortPriceToolStrip,
            this.SortRamToolStrip});
            this.SortToolStrip.Name = "SortToolStrip";
            this.SortToolStrip.Size = new System.Drawing.Size(106, 24);
            this.SortToolStrip.Text = "Сортировка";
            // 
            // SortPriceToolStrip
            // 
            this.SortPriceToolStrip.Name = "SortPriceToolStrip";
            this.SortPriceToolStrip.Size = new System.Drawing.Size(148, 26);
            this.SortPriceToolStrip.Text = "по цене";
            // 
            // SortRamToolStrip
            // 
            this.SortRamToolStrip.Name = "SortRamToolStrip";
            this.SortRamToolStrip.Size = new System.Drawing.Size(148, 26);
            this.SortRamToolStrip.Text = "по ОЗУ";
            // 
            // SaveResultsToolStrip
            // 
            this.SaveResultsToolStrip.Name = "SaveResultsToolStrip";
            this.SaveResultsToolStrip.Size = new System.Drawing.Size(196, 24);
            this.SaveResultsToolStrip.Text = "Сохранение результатов";
            // 
            // AboutToolStrip
            // 
            this.AboutToolStrip.Name = "AboutToolStrip";
            this.AboutToolStrip.Size = new System.Drawing.Size(118, 24);
            this.AboutToolStrip.Text = "О программе";
            // 
            // ToolToolStrip
            // 
            this.ToolToolStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поискToolStripMenuItem,
            this.сортировкаToolStripMenuItem,
            this.SaveResultsCopyToolStrip,
            this.DeleteToolStrip,
            this.ClearToolStrip,
            this.AboutCopyToolStrip});
            this.ToolToolStrip.Name = "ToolToolStrip";
            this.ToolToolStrip.Size = new System.Drawing.Size(177, 24);
            this.ToolToolStrip.Text = "Панель инструментов";
            // 
            // поискToolStripMenuItem
            // 
            this.поискToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SearchNameCopyToolStrip,
            this.SeacrhGPUCopyToolStrip,
            this.ExtentedSearchCopyToolStrip});
            this.поискToolStripMenuItem.Name = "поискToolStripMenuItem";
            this.поискToolStripMenuItem.Size = new System.Drawing.Size(265, 26);
            this.поискToolStripMenuItem.Text = "Поиск";
            // 
            // SearchNameCopyToolStrip
            // 
            this.SearchNameCopyToolStrip.Name = "SearchNameCopyToolStrip";
            this.SearchNameCopyToolStrip.Size = new System.Drawing.Size(237, 26);
            this.SearchNameCopyToolStrip.Text = "по названию";
            // 
            // SeacrhGPUCopyToolStrip
            // 
            this.SeacrhGPUCopyToolStrip.Name = "SeacrhGPUCopyToolStrip";
            this.SeacrhGPUCopyToolStrip.Size = new System.Drawing.Size(237, 26);
            this.SeacrhGPUCopyToolStrip.Text = "по видеокарте";
            // 
            // ExtentedSearchCopyToolStrip
            // 
            this.ExtentedSearchCopyToolStrip.Name = "ExtentedSearchCopyToolStrip";
            this.ExtentedSearchCopyToolStrip.Size = new System.Drawing.Size(237, 26);
            this.ExtentedSearchCopyToolStrip.Text = "расширенный поиск";
            // 
            // сортировкаToolStripMenuItem
            // 
            this.сортировкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SortPriceCopyToolStrip,
            this.SortRAMCopyToolStrip});
            this.сортировкаToolStripMenuItem.Name = "сортировкаToolStripMenuItem";
            this.сортировкаToolStripMenuItem.Size = new System.Drawing.Size(265, 26);
            this.сортировкаToolStripMenuItem.Text = "Сортировка";
            // 
            // SortPriceCopyToolStrip
            // 
            this.SortPriceCopyToolStrip.Name = "SortPriceCopyToolStrip";
            this.SortPriceCopyToolStrip.Size = new System.Drawing.Size(148, 26);
            this.SortPriceCopyToolStrip.Text = "по цене";
            // 
            // SortRAMCopyToolStrip
            // 
            this.SortRAMCopyToolStrip.Name = "SortRAMCopyToolStrip";
            this.SortRAMCopyToolStrip.Size = new System.Drawing.Size(148, 26);
            this.SortRAMCopyToolStrip.Text = "по ОЗУ";
            // 
            // SaveResultsCopyToolStrip
            // 
            this.SaveResultsCopyToolStrip.Name = "SaveResultsCopyToolStrip";
            this.SaveResultsCopyToolStrip.Size = new System.Drawing.Size(265, 26);
            this.SaveResultsCopyToolStrip.Text = "Сохранение результатов";
            // 
            // DeleteToolStrip
            // 
            this.DeleteToolStrip.Name = "DeleteToolStrip";
            this.DeleteToolStrip.Size = new System.Drawing.Size(265, 26);
            this.DeleteToolStrip.Text = "Удалить";
            // 
            // ClearToolStrip
            // 
            this.ClearToolStrip.Name = "ClearToolStrip";
            this.ClearToolStrip.Size = new System.Drawing.Size(265, 26);
            this.ClearToolStrip.Text = "Очистить";
            // 
            // AboutCopyToolStrip
            // 
            this.AboutCopyToolStrip.Name = "AboutCopyToolStrip";
            this.AboutCopyToolStrip.Size = new System.Drawing.Size(265, 26);
            this.AboutCopyToolStrip.Text = "О программе";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.StatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 498);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(983, 26);
            this.statusStrip1.TabIndex = 25;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // StatusLabel1
            // 
            this.StatusLabel1.Name = "StatusLabel1";
            this.StatusLabel1.Size = new System.Drawing.Size(151, 20);
            this.StatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // ToForwardBtn
            // 
            this.ToForwardBtn.Location = new System.Drawing.Point(750, 464);
            this.ToForwardBtn.Name = "ToForwardBtn";
            this.ToForwardBtn.Size = new System.Drawing.Size(166, 23);
            this.ToForwardBtn.TabIndex = 26;
            this.ToForwardBtn.Text = "Вперед";
            this.ToForwardBtn.UseVisualStyleBackColor = true;
            // 
            // HideShowBtn
            // 
            this.HideShowBtn.Location = new System.Drawing.Point(944, 0);
            this.HideShowBtn.Name = "HideShowBtn";
            this.HideShowBtn.Size = new System.Drawing.Size(39, 28);
            this.HideShowBtn.TabIndex = 27;
            this.HideShowBtn.Text = "<<";
            this.HideShowBtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(983, 524);
            this.Controls.Add(this.HideShowBtn);
            this.Controls.Add(this.ToForwardBtn);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.loadLab);
            this.Controls.Add(this.saveLab);
            this.Controls.Add(this.checkedListBox1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.processorButton);
            this.Controls.Add(this.addToLab);
            this.Controls.Add(this.costOfLab);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.ROMCapasityTrackBar);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listBoxRAM);
            this.Controls.Add(this.numericUpDownRAM);
            this.Controls.Add(this.graphCardComboBox);
            this.Controls.Add(this.serverRadio);
            this.Controls.Add(this.workstatioRadio);
            this.Controls.Add(this.laptopRadio);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "IT лаборатория";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRAM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ROMCapasityTrackBar)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton laptopRadio;
        private System.Windows.Forms.RadioButton workstatioRadio;
        private System.Windows.Forms.RadioButton serverRadio;
        private System.Windows.Forms.ComboBox graphCardComboBox;
        private System.Windows.Forms.NumericUpDown numericUpDownRAM;
        private System.Windows.Forms.ListBox listBoxRAM;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TrackBar ROMCapasityTrackBar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button costOfLab;
        private System.Windows.Forms.Button addToLab;
        private System.Windows.Forms.Button processorButton;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.Button saveLab;
        private System.Windows.Forms.Button loadLab;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem SearchToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SortToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SortPriceToolStrip;
        private System.Windows.Forms.ToolStripMenuItem AboutToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SearchNameToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SeacrhGPUToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SortRamToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SaveResultsToolStrip;
        private System.Windows.Forms.ToolStripMenuItem ExtentedSearchToolStrip;
        private System.Windows.Forms.ToolStripMenuItem ToolToolStrip;
        private System.Windows.Forms.ToolStripMenuItem поискToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SearchNameCopyToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SeacrhGPUCopyToolStrip;
        private System.Windows.Forms.ToolStripMenuItem ExtentedSearchCopyToolStrip;
        private System.Windows.Forms.ToolStripMenuItem сортировкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SortPriceCopyToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SortRAMCopyToolStrip;
        private System.Windows.Forms.ToolStripMenuItem SaveResultsCopyToolStrip;
        private System.Windows.Forms.ToolStripMenuItem AboutCopyToolStrip;
        private System.Windows.Forms.ToolStripMenuItem DeleteToolStrip;
        private System.Windows.Forms.ToolStripMenuItem ClearToolStrip;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel StatusLabel1;
        private System.Windows.Forms.Button ToForwardBtn;
        private System.Windows.Forms.Button HideShowBtn;
    }
}


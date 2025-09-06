namespace OOPLab2
{
    partial class ExtentedSearchForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBoxGraphCard = new System.Windows.Forms.ComboBox();
            this.comboBoxType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDownMinPrice = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownMaxPrice = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDownMinRAM = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownMaxRAM = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.listBoxResults = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMinPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMinRAM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxRAM)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxGraphCard
            // 
            this.comboBoxGraphCard.FormattingEnabled = true;
            this.comboBoxGraphCard.Items.AddRange(new object[] {
            "Nvidia RTX 3060.",
            "Intel Arc A750. ",
            "AMD Radeon RX 6600 XT.",
            "AMD Radeon RX 6600. ",
            "Nvidia GeForce GTX 1660 Super. ",
            "Nvidia GeForce RTX 3070. ",
            "AMD Radeon RX 6700 XT."});
            this.comboBoxGraphCard.Location = new System.Drawing.Point(542, 77);
            this.comboBoxGraphCard.Name = "comboBoxGraphCard";
            this.comboBoxGraphCard.Size = new System.Drawing.Size(219, 24);
            this.comboBoxGraphCard.TabIndex = 0;
            this.comboBoxGraphCard.Text = "видеокарта";
            // 
            // comboBoxType
            // 
            this.comboBoxType.FormattingEnabled = true;
            this.comboBoxType.Items.AddRange(new object[] {
            "Ноутбук",
            "Рабочая станция",
            "Сервер"});
            this.comboBoxType.Location = new System.Drawing.Point(342, 77);
            this.comboBoxType.Name = "comboBoxType";
            this.comboBoxType.Size = new System.Drawing.Size(163, 24);
            this.comboBoxType.TabIndex = 1;
            this.comboBoxType.Text = "тип компютера";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(479, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Диапазон цен";
            // 
            // numericUpDownMinPrice
            // 
            this.numericUpDownMinPrice.Location = new System.Drawing.Point(342, 200);
            this.numericUpDownMinPrice.Maximum = new decimal(new int[] {
            9800,
            0,
            0,
            0});
            this.numericUpDownMinPrice.Minimum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.numericUpDownMinPrice.Name = "numericUpDownMinPrice";
            this.numericUpDownMinPrice.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownMinPrice.TabIndex = 3;
            this.numericUpDownMinPrice.Value = new decimal(new int[] {
            150,
            0,
            0,
            0});
            // 
            // numericUpDownMaxPrice
            // 
            this.numericUpDownMaxPrice.Location = new System.Drawing.Point(599, 200);
            this.numericUpDownMaxPrice.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownMaxPrice.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numericUpDownMaxPrice.Name = "numericUpDownMaxPrice";
            this.numericUpDownMaxPrice.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownMaxPrice.TabIndex = 4;
            this.numericUpDownMaxPrice.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(339, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Минимум";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(596, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Максимум";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(479, 292);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Объем ОЗУ";
            // 
            // numericUpDownMinRAM
            // 
            this.numericUpDownMinRAM.Location = new System.Drawing.Point(342, 335);
            this.numericUpDownMinRAM.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownMinRAM.Name = "numericUpDownMinRAM";
            this.numericUpDownMinRAM.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownMinRAM.TabIndex = 8;
            this.numericUpDownMinRAM.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDownMaxRAM
            // 
            this.numericUpDownMaxRAM.Location = new System.Drawing.Point(599, 335);
            this.numericUpDownMaxRAM.Maximum = new decimal(new int[] {
            128,
            0,
            0,
            0});
            this.numericUpDownMaxRAM.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDownMaxRAM.Name = "numericUpDownMaxRAM";
            this.numericUpDownMaxRAM.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownMaxRAM.TabIndex = 9;
            this.numericUpDownMaxRAM.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(339, 316);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Минимум";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(596, 316);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "Максимум";
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(470, 394);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(119, 32);
            this.buttonSearch.TabIndex = 12;
            this.buttonSearch.Text = "Искать";
            this.buttonSearch.UseVisualStyleBackColor = true;
            // 
            // listBoxResults
            // 
            this.listBoxResults.FormattingEnabled = true;
            this.listBoxResults.ItemHeight = 16;
            this.listBoxResults.Location = new System.Drawing.Point(12, 22);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.Size = new System.Drawing.Size(285, 404);
            this.listBoxResults.TabIndex = 13;
            // 
            // ExtentedSearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.listBoxResults);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.numericUpDownMaxRAM);
            this.Controls.Add(this.numericUpDownMinRAM);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDownMaxPrice);
            this.Controls.Add(this.numericUpDownMinPrice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxType);
            this.Controls.Add(this.comboBoxGraphCard);
            this.Name = "ExtentedSearchForm";
            this.Text = "ExtentedSearch";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMinPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMinRAM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxRAM)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxGraphCard;
        private System.Windows.Forms.ComboBox comboBoxType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDownMinPrice;
        private System.Windows.Forms.NumericUpDown numericUpDownMaxPrice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDownMinRAM;
        private System.Windows.Forms.NumericUpDown numericUpDownMaxRAM;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.ListBox listBoxResults;
    }
}
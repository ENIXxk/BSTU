namespace OOPLab1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            AndRadio = new RadioButton();
            OrRadio = new RadioButton();
            XORRadio = new RadioButton();
            NotFirstRadio = new RadioButton();
            CalculateButton = new Button();
            ClearButton = new Button();
            BinaryResult = new Label();
            OctalResult = new Label();
            DecimalResult = new Label();
            HexResult = new Label();
            label5 = new Label();
            label6 = new Label();
            NotSecondRadio = new RadioButton();
            notBothButton = new RadioButton();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(128, 255, 255);
            textBox1.Location = new Point(366, 113);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(178, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(128, 255, 255);
            textBox2.Location = new Point(607, 113);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(178, 27);
            textBox2.TabIndex = 1;
            // 
            // AndRadio
            // 
            AndRadio.AutoSize = true;
            AndRadio.BackColor = SystemColors.GradientActiveCaption;
            AndRadio.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            AndRadio.Location = new Point(820, 192);
            AndRadio.Margin = new Padding(3, 4, 3, 4);
            AndRadio.Name = "AndRadio";
            AndRadio.Size = new Size(66, 50);
            AndRadio.TabIndex = 2;
            AndRadio.TabStop = true;
            AndRadio.Text = "И";
            AndRadio.UseVisualStyleBackColor = false;
            // 
            // OrRadio
            // 
            OrRadio.AutoSize = true;
            OrRadio.BackColor = SystemColors.GradientActiveCaption;
            OrRadio.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            OrRadio.Location = new Point(820, 250);
            OrRadio.Margin = new Padding(3, 4, 3, 4);
            OrRadio.Name = "OrRadio";
            OrRadio.Size = new Size(104, 50);
            OrRadio.TabIndex = 3;
            OrRadio.TabStop = true;
            OrRadio.Text = "Или";
            OrRadio.UseVisualStyleBackColor = false;
            // 
            // XORRadio
            // 
            XORRadio.AutoSize = true;
            XORRadio.BackColor = SystemColors.GradientActiveCaption;
            XORRadio.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            XORRadio.Location = new Point(820, 308);
            XORRadio.Margin = new Padding(3, 4, 3, 4);
            XORRadio.Name = "XORRadio";
            XORRadio.Size = new Size(173, 50);
            XORRadio.TabIndex = 4;
            XORRadio.TabStop = true;
            XORRadio.Text = "Иск. или";
            XORRadio.UseVisualStyleBackColor = false;
            // 
            // NotFirstRadio
            // 
            NotFirstRadio.AutoSize = true;
            NotFirstRadio.BackColor = SystemColors.GradientActiveCaption;
            NotFirstRadio.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            NotFirstRadio.Location = new Point(820, 366);
            NotFirstRadio.Margin = new Padding(3, 4, 3, 4);
            NotFirstRadio.Name = "NotFirstRadio";
            NotFirstRadio.Size = new Size(206, 50);
            NotFirstRadio.TabIndex = 5;
            NotFirstRadio.TabStop = true;
            NotFirstRadio.Text = "Не первое";
            NotFirstRadio.UseVisualStyleBackColor = false;
            // 
            // CalculateButton
            // 
            CalculateButton.BackColor = Color.Red;
            CalculateButton.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            CalculateButton.Location = new Point(499, 621);
            CalculateButton.Margin = new Padding(3, 4, 3, 4);
            CalculateButton.Name = "CalculateButton";
            CalculateButton.Size = new Size(193, 119);
            CalculateButton.TabIndex = 6;
            CalculateButton.Text = "Считать";
            CalculateButton.UseVisualStyleBackColor = false;
            CalculateButton.Click += CalculateButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.BackColor = Color.Wheat;
            ClearButton.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            ClearButton.Location = new Point(516, 748);
            ClearButton.Margin = new Padding(3, 4, 3, 4);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(163, 51);
            ClearButton.TabIndex = 7;
            ClearButton.Text = "Очистка";
            ClearButton.UseVisualStyleBackColor = false;
            ClearButton.Click += ClearButton_Click;
            // 
            // BinaryResult
            // 
            BinaryResult.AutoSize = true;
            BinaryResult.BackColor = Color.Salmon;
            BinaryResult.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            BinaryResult.Location = new Point(46, 244);
            BinaryResult.Name = "BinaryResult";
            BinaryResult.Size = new Size(218, 37);
            BinaryResult.TabIndex = 8;
            BinaryResult.Text = "Бинарный ответ";
            // 
            // OctalResult
            // 
            OctalResult.AutoSize = true;
            OctalResult.BackColor = Color.Salmon;
            OctalResult.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            OctalResult.Location = new Point(46, 348);
            OctalResult.Name = "OctalResult";
            OctalResult.Size = new Size(278, 37);
            OctalResult.TabIndex = 9;
            OctalResult.Text = "Восьмеричный ответ";
            // 
            // DecimalResult
            // 
            DecimalResult.AutoSize = true;
            DecimalResult.BackColor = Color.Salmon;
            DecimalResult.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            DecimalResult.Location = new Point(46, 440);
            DecimalResult.Name = "DecimalResult";
            DecimalResult.Size = new Size(242, 37);
            DecimalResult.TabIndex = 10;
            DecimalResult.Text = "Десятичный ответ";
            // 
            // HexResult
            // 
            HexResult.AutoSize = true;
            HexResult.BackColor = Color.Salmon;
            HexResult.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            HexResult.Location = new Point(46, 531);
            HexResult.Name = "HexResult";
            HexResult.Size = new Size(353, 37);
            HexResult.TabIndex = 11;
            HexResult.Text = "Шестнадцатиричный ответ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(128, 255, 128);
            label5.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(366, 55);
            label5.Name = "label5";
            label5.Size = new Size(190, 37);
            label5.TabIndex = 12;
            label5.Text = "Первое число";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(128, 255, 128);
            label6.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(611, 55);
            label6.Name = "label6";
            label6.Size = new Size(185, 37);
            label6.TabIndex = 13;
            label6.Text = "Второе число";
            // 
            // NotSecondRadio
            // 
            NotSecondRadio.AutoSize = true;
            NotSecondRadio.BackColor = SystemColors.GradientActiveCaption;
            NotSecondRadio.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            NotSecondRadio.Location = new Point(820, 424);
            NotSecondRadio.Margin = new Padding(3, 4, 3, 4);
            NotSecondRadio.Name = "NotSecondRadio";
            NotSecondRadio.Size = new Size(202, 50);
            NotSecondRadio.TabIndex = 14;
            NotSecondRadio.TabStop = true;
            NotSecondRadio.Text = "Не второе";
            NotSecondRadio.UseVisualStyleBackColor = false;
            // 
            // notBothButton
            // 
            notBothButton.AutoSize = true;
            notBothButton.BackColor = SystemColors.GradientActiveCaption;
            notBothButton.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            notBothButton.Location = new Point(820, 482);
            notBothButton.Margin = new Padding(3, 4, 3, 4);
            notBothButton.Name = "notBothButton";
            notBothButton.Size = new Size(224, 50);
            notBothButton.TabIndex = 15;
            notBothButton.TabStop = true;
            notBothButton.Text = "Не для двух";
            notBothButton.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1063, 835);
            Controls.Add(notBothButton);
            Controls.Add(NotSecondRadio);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(HexResult);
            Controls.Add(DecimalResult);
            Controls.Add(OctalResult);
            Controls.Add(BinaryResult);
            Controls.Add(ClearButton);
            Controls.Add(CalculateButton);
            Controls.Add(NotFirstRadio);
            Controls.Add(XORRadio);
            Controls.Add(OrRadio);
            Controls.Add(AndRadio);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private RadioButton AndRadio;
        private RadioButton OrRadio;
        private RadioButton XORRadio;
        private RadioButton NotFirstRadio;
        private Button CalculateButton;
        private Button ClearButton;
        private Label BinaryResult;
        private Label OctalResult;
        private Label DecimalResult;
        private Label HexResult;
        private Label label5;
        private Label label6;
        private RadioButton NotSecondRadio;
        private RadioButton notBothButton;
    }
}
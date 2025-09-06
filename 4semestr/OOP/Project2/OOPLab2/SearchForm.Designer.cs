namespace OOPLab2
{
    partial class SearchForm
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
            this.SearchBox1 = new System.Windows.Forms.TextBox();
            this.RegExCheckBox1 = new System.Windows.Forms.CheckBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // SearchBox1
            // 
            this.SearchBox1.Location = new System.Drawing.Point(55, 64);
            this.SearchBox1.Name = "SearchBox1";
            this.SearchBox1.Size = new System.Drawing.Size(196, 22);
            this.SearchBox1.TabIndex = 0;
            // 
            // RegExCheckBox1
            // 
            this.RegExCheckBox1.AutoSize = true;
            this.RegExCheckBox1.Location = new System.Drawing.Point(351, 66);
            this.RegExCheckBox1.Name = "RegExCheckBox1";
            this.RegExCheckBox1.Size = new System.Drawing.Size(184, 20);
            this.RegExCheckBox1.TabIndex = 1;
            this.RegExCheckBox1.Text = "Регулярные выражения";
            this.RegExCheckBox1.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(41, 160);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(867, 228);
            this.listBox1.TabIndex = 2;
            // 
            // SearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 450);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.RegExCheckBox1);
            this.Controls.Add(this.SearchBox1);
            this.Name = "SearchForm";
            this.Text = "SearchForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox SearchBox1;
        private System.Windows.Forms.CheckBox RegExCheckBox1;
        private System.Windows.Forms.ListBox listBox1;
    }
}
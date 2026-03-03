namespace Dariya
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.comboBoxOptions = new System.Windows.Forms.ComboBox();
            this.checkBoxOption = new System.Windows.Forms.CheckBox();
            this.numericUpDownCount = new System.Windows.Forms.NumericUpDown();
            this.listBoxItems = new System.Windows.Forms.ListBox();
            this.buttonGenerate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(12, 12);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(260, 27);
            this.textBoxInput.PlaceholderText = "Base text";
            // 
            // comboBoxOptions
            // 
            this.comboBoxOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxOptions.FormattingEnabled = true;
            this.comboBoxOptions.Items.AddRange(new object[] {"Normal","UPPER","lower"});
            this.comboBoxOptions.Location = new System.Drawing.Point(12, 50);
            this.comboBoxOptions.Name = "comboBoxOptions";
            this.comboBoxOptions.Size = new System.Drawing.Size(160, 28);
            // 
            // checkBoxOption
            // 
            this.checkBoxOption.AutoSize = true;
            this.checkBoxOption.Location = new System.Drawing.Point(12, 90);
            this.checkBoxOption.Name = "checkBoxOption";
            this.checkBoxOption.Size = new System.Drawing.Size(128, 24);
            this.checkBoxOption.Text = "Include index";
            this.checkBoxOption.UseVisualStyleBackColor = true;
            // 
            // numericUpDownCount
            // 
            this.numericUpDownCount.Location = new System.Drawing.Point(12, 130);
            this.numericUpDownCount.Minimum = new decimal(new int[] {1,0,0,0});
            this.numericUpDownCount.Maximum = new decimal(new int[] {100,0,0,0});
            this.numericUpDownCount.Value = new decimal(new int[] {5,0,0,0});
            this.numericUpDownCount.Name = "numericUpDownCount";
            this.numericUpDownCount.Size = new System.Drawing.Size(120, 27);
            // 
            // listBoxItems
            // 
            this.listBoxItems.FormattingEnabled = true;
            this.listBoxItems.ItemHeight = 20;
            this.listBoxItems.Location = new System.Drawing.Point(290, 12);
            this.listBoxItems.Name = "listBoxItems";
            this.listBoxItems.Size = new System.Drawing.Size(300, 244);
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.Location = new System.Drawing.Point(12, 170);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(120, 32);
            this.buttonGenerate.Text = "Generate";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 270);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.comboBoxOptions);
            this.Controls.Add(this.checkBoxOption);
            this.Controls.Add(this.numericUpDownCount);
            this.Controls.Add(this.listBoxItems);
            this.Controls.Add(this.buttonGenerate);
            this.Name = "Form3";
            this.Text = "Logic";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox textBoxInput;
        private System.Windows.Forms.ComboBox comboBoxOptions;
        private System.Windows.Forms.CheckBox checkBoxOption;
        private System.Windows.Forms.NumericUpDown numericUpDownCount;
        private System.Windows.Forms.ListBox listBoxItems;
        private System.Windows.Forms.Button buttonGenerate;
    }
}

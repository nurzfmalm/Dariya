using System;
using System.Windows.Forms;

namespace Dariya
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            comboBoxOptions.SelectedIndex = 0;
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            listBoxItems.Items.Clear();
            int count = (int)numericUpDownCount.Value;
            string baseText = textBoxInput.Text;
            if (string.IsNullOrWhiteSpace(baseText)) baseText = "Item";

            for (int i = 1; i <= count; i++)
            {
                string item = baseText;
                if (comboBoxOptions.SelectedItem != null)
                {
                    var opt = comboBoxOptions.SelectedItem.ToString();
                    if (opt == "UPPER") item = item.ToUpper();
                    else if (opt == "lower") item = item.ToLower();
                }

                if (checkBoxOption.Checked)
                {
                    item = $"{item} #{i}";
                }

                listBoxItems.Items.Add(item);
            }
        }

        // Process button removed per user request
    }
}

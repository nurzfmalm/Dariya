namespace Dariya
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void buttonOpenForm2_Click(object sender, EventArgs e)
        {
            using (var f2 = new Form2())
            {
                f2.ShowDialog();
            }
        }

        private void buttonOpenForm3_Click(object sender, EventArgs e)
        {
            using (var f3 = new Form3())
            {
                f3.ShowDialog();
            }
        }

        private void buttonOpenForm4_Click(object sender, EventArgs e)
        {
            using (var f4 = new Form4())
            {
                f4.ShowDialog();
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

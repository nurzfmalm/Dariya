using System;
using System.Media;
using System.Windows.Forms;

namespace Dariya
{
    public partial class Form4 : Form
    {
        private SoundPlayer player;
        private string currentFile;

        public Form4()
        {
            InitializeComponent();
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Wave files|*.wav|All files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        currentFile = ofd.FileName;
                        player = new SoundPlayer(currentFile);
                        player.Load();
                        labelFile.Text = System.IO.Path.GetFileName(currentFile);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки аудио: {ex.Message}");
                    }
                }
            }
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            if (player == null)
            {
                MessageBox.Show("No audio loaded.");
                return;
            }

            try
            {
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка воспроизведения: {ex.Message}");
            }
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            try
            {
                player?.Stop();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка остановки: {ex.Message}");
            }
        }
    }
}

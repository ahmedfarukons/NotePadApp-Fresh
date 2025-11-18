using System;
using System.IO;
using System.Windows.Forms;

namespace SimpleNotepad
{
    public partial class MainForm : Form
    {
        private string currentFilePath = string.Empty;
        private bool isModified = false;

        public MainForm()
        {
            InitializeComponent();
            UpdateTitle();
            textBox.TextChanged += TextBox_TextChanged;
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (!isModified)
            {
                isModified = true;
                UpdateTitle();
            }
        }

        private void UpdateTitle()
        {
            string fileName = string.IsNullOrEmpty(currentFilePath) ? "Adsız" : Path.GetFileName(currentFilePath);
            string modifiedIndicator = isModified ? "*" : "";
            this.Text = $"{fileName}{modifiedIndicator} - Not Defteri";
        }

        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckSaveBeforeAction())
            {
                textBox.Clear();
                currentFilePath = string.Empty;
                isModified = false;
                UpdateTitle();
            }
        }

        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckSaveBeforeAction())
            {
                using (OpenFileDialog openDialog = new OpenFileDialog())
                {
                    openDialog.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
                    openDialog.Title = "Dosya Aç";

                    if (openDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            textBox.Text = File.ReadAllText(openDialog.FileName);
                            currentFilePath = openDialog.FileName;
                            isModified = false;
                            UpdateTitle();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Dosya açılırken hata oluştu: {ex.Message}", "Hata", 
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void farklıKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileAs();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox.SelectionLength > 0)
                textBox.Cut();
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox.SelectionLength > 0)
                textBox.Copy();
        }

        private void yapıştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox.Paste();
        }

        private void tümünüSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox.SelectAll();
        }

        private void hakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Basit Not Defteri v1.0\n\nC# Windows Forms ile geliştirilmiştir.", 
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                return SaveFileAs();
            }
            else
            {
                try
                {
                    File.WriteAllText(currentFilePath, textBox.Text);
                    isModified = false;
                    UpdateTitle();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dosya kaydedilirken hata oluştu: {ex.Message}", "Hata", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        private bool SaveFileAs()
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
                saveDialog.Title = "Farklı Kaydet";
                saveDialog.DefaultExt = "txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(saveDialog.FileName, textBox.Text);
                        currentFilePath = saveDialog.FileName;
                        isModified = false;
                        UpdateTitle();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya kaydedilirken hata oluştu: {ex.Message}", "Hata", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return false;
        }

        private bool CheckSaveBeforeAction()
        {
            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "Değişiklikler kaydedilmedi. Kaydetmek istiyor musunuz?",
                    "Not Defteri",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    return SaveFile();
                }
                else if (result == DialogResult.Cancel)
                {
                    return false;
                }
            }
            return true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!CheckSaveBeforeAction())
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
    }
}


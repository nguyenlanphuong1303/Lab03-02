using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace WordPadLab
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                toolStripComboBox1.Items.Add(font.Name);
            }

            List<int> sizes = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                toolStripComboBox2.Items.Add(size);
            }

            richTextBox1.Font = new Font("Tahoma", 14);
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = 14;
        }

        // === Hệ thống ===
        private void NewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            currentFilePath = null;
            richTextBox1.Font = new Font("Tahoma", 14);
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = 14;
        }

        private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog1.FileName;
                try
                {
                    if (currentFilePath.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                saveFileDialog1.DefaultExt = "rtf";
                saveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf";
                if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;
                currentFilePath = saveFileDialog1.FileName;
                if (!currentFilePath.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                    currentFilePath += ".rtf";
            }
            richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        // === Định dạng ===
        private void FormatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowColor = true;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
                richTextBox1.SelectionColor = fontDialog1.Color;

                toolStripComboBox1.SelectedItem = fontDialog1.Font.Name;
                toolStripComboBox2.SelectedItem = (int)fontDialog1.Font.Size;
            }
        }

        // === ComboBox Events ===
        private void ToolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (toolStripComboBox1.SelectedItem != null && toolStripComboBox2.SelectedItem != null)
            {
                string font = toolStripComboBox1.SelectedItem.ToString();
                int size = (int)toolStripComboBox2.SelectedItem;
                FontStyle style = richTextBox1.SelectionFont?.Style ?? FontStyle.Regular;
                richTextBox1.SelectionFont = new Font(font, size, style);
            }
        }

        private void ToolStripComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToolStripComboBox1_SelectedIndexChanged(sender, e); // reuse logic
        }

        // === Toggle Bold/Italic/Underline ===
        private void ToggleStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont != null)
            {
                FontStyle current = richTextBox1.SelectionFont.Style;
                FontStyle toggled = current ^ style;
                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, toggled);
            }
        }

        private void ToolStripButtonBold_CheckedChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
                ToggleStyle(FontStyle.Bold);
        }

        private void ToolStripButtonItalic_CheckedChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
                ToggleStyle(FontStyle.Italic);
        }

        private void ToolStripButtonUnderline_CheckedChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
                ToggleStyle(FontStyle.Underline);
        }
    }
}
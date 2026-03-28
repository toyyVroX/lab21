using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace lab21
{
    public partial class blank : Form
    {
        public string DocName = "";
        private string BufferText = "";

        public blank()
        {
            InitializeComponent();
        }

        public void Cut()
        {
            BufferText = richTextBox1.SelectedText;
            richTextBox1.SelectedText = "";
        }

        public void Copy()
        {
            BufferText = richTextBox1.SelectedText;
        }

        public void Paste()
        {
            richTextBox1.SelectedText = BufferText;
        }

        public void SelectAll()
        {
            richTextBox1.SelectAll();
        }

        public void Delete()
        {
            richTextBox1.SelectedText = "";
        }

        public void Open(string fileName)
        {
            if (fileName.EndsWith(".rtf"))
                richTextBox1.LoadFile(fileName);
            else
                richTextBox1.Text = File.ReadAllText(fileName);

            DocName = fileName;
        }

        public void Save(string fileName)
        {
            if (fileName.EndsWith(".rtf"))
                richTextBox1.SaveFile(fileName);
            else
                File.WriteAllText(fileName, richTextBox1.Text);

            DocName = fileName;
        }

        public void AlignLeft() => richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
        public void AlignCenter() => richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
        public void AlignRight() => richTextBox1.SelectionAlignment = HorizontalAlignment.Right;

        public void ChangeFont(FontDialog dialog)
        {
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = dialog.Font;
                richTextBox1.SelectionColor = dialog.Color;
            }
        }
    }
}
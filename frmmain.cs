using System;
using System.Windows.Forms;

namespace lab21
{
    public partial class frmmain : Form
    {
        private int openDocuments = 0;

        public frmmain()
        {
            InitializeComponent();
        }

        private void mnuNew_Click(object sender, EventArgs e)
        {
            blank frm = new blank();
            frm.DocName = "Untitled " + ++openDocuments;
            frm.MdiParent = this;
            frm.Text = frm.DocName;
            frm.Show();
        }

        private void mnuOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Text (*.txt)|*.txt|RTF (*.rtf)|*.rtf";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                blank frm = new blank();
                frm.Open(openFileDialog1.FileName);
                frm.MdiParent = this;
                frm.DocName = openFileDialog1.FileName;
                frm.Text = frm.DocName;
                frm.Show();
            }
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is blank frm)
                frm.Save(frm.DocName);
        }

        private void mnuSaveAs_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Text (*.txt)|*.txt|RTF (*.rtf)|*.rtf";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (this.ActiveMdiChild is blank frm)
                    frm.Save(saveFileDialog1.FileName);
            }
        }

        private void mnuLeft_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is blank frm)
                frm.AlignLeft();
        }

        private void mnuCenter_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is blank frm)
                frm.AlignCenter();
        }

        private void mnuRight_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is blank frm)
                frm.AlignRight();
        }

        private void mnuFont_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is blank frm)
                frm.ChangeFont(fontDialog1);
        }

        private void mnuUA_Click(object sender, EventArgs e)
        {
            mnuFile.Text = "Файл";
            mnuNew.Text = "Новий";
            mnuOpen.Text = "Відкрити";
            mnuSave.Text = "Зберегти";
        }

        private void mnuEN_Click(object sender, EventArgs e)
        {
            mnuFile.Text = "File";
            mnuNew.Text = "New";
            mnuOpen.Text = "Open";
            mnuSave.Text = "Save";
        }
    }
}
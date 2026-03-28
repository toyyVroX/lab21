using System.Windows.Forms;

namespace lab21
{
    partial class blank
    {
        private System.ComponentModel.IContainer components = null;
        public RichTextBox richTextBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.richTextBox1 = new RichTextBox();
            this.richTextBox1.Dock = DockStyle.Fill;

            this.Controls.Add(this.richTextBox1);
            this.Text = "Document";
            this.ClientSize = new System.Drawing.Size(600, 400);
        }
    }
}
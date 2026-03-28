using System.Windows.Forms;

namespace lab21
{
    partial class frmmain
    {
        private System.ComponentModel.IContainer components = null;
        private MainMenu mainMenu1;
        private MenuItem mnuFile, mnuNew, mnuOpen, mnuSave, mnuSaveAs;
        private MenuItem mnuEdit, mnuAlign, mnuLeft, mnuCenter, mnuRight, mnuFont;
        private MenuItem mnuLang, mnuUA, mnuEN;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private FontDialog fontDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainMenu1 = new MainMenu();

            this.mnuFile = new MenuItem("File");
            this.mnuNew = new MenuItem("New", mnuNew_Click);
            this.mnuOpen = new MenuItem("Open", mnuOpen_Click);
            this.mnuSave = new MenuItem("Save", mnuSave_Click);
            this.mnuSaveAs = new MenuItem("Save As", mnuSaveAs_Click);

            this.mnuEdit = new MenuItem("Edit");
            this.mnuAlign = new MenuItem("Align");
            this.mnuLeft = new MenuItem("Left", mnuLeft_Click);
            this.mnuCenter = new MenuItem("Center", mnuCenter_Click);
            this.mnuRight = new MenuItem("Right", mnuRight_Click);
            this.mnuFont = new MenuItem("Font", mnuFont_Click);

            this.mnuLang = new MenuItem("Language");
            this.mnuUA = new MenuItem("Українська", mnuUA_Click);
            this.mnuEN = new MenuItem("English", mnuEN_Click);

            this.openFileDialog1 = new OpenFileDialog();
            this.saveFileDialog1 = new SaveFileDialog();
            this.fontDialog1 = new FontDialog();

            this.mnuFile.MenuItems.AddRange(new MenuItem[] { mnuNew, mnuOpen, mnuSave, mnuSaveAs });

            this.mnuAlign.MenuItems.AddRange(new MenuItem[] { mnuLeft, mnuCenter, mnuRight });
            this.mnuEdit.MenuItems.AddRange(new MenuItem[] { mnuAlign, mnuFont });

            this.mnuLang.MenuItems.AddRange(new MenuItem[] { mnuUA, mnuEN });

            this.mainMenu1.MenuItems.AddRange(new MenuItem[] { mnuFile, mnuEdit, mnuLang });

            this.Menu = this.mainMenu1;
            this.IsMdiContainer = true;
            this.Text = "Text Editor";
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
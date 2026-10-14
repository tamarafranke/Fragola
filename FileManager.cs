// Started on 2026.4.2

using System.Diagnostics;

namespace FileManager
{
    public partial class FileManager : Form
    {
        /// <summary>
        /// Shows whether files are read-only, can be renamed and moved, or even deleted.
        /// </summary>
        enum AccessStates { Readonly, Move, Delete };
        AccessStates AccessState = AccessStates.Readonly;
        
        /// <summary>
        /// The ToolStripItem which shows the AccessState in the StatusStrip.
        /// </summary>
        ToolStripStatusLabel statusLabel = new ToolStripStatusLabel();

        public FileManager()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            driveView1.SetStandardActiveFolder(); // root folder of the first drive
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            switch (AccessState)
            {
                case AccessStates.Readonly: AccessState = AccessStates.Move; break;
                case AccessStates.Move: AccessState = AccessStates.Delete; break;
                case AccessStates.Delete: AccessState = AccessStates.Readonly; break;
            }
            statusLabel.Text = "Next";
        Debug.WriteLine("ItemClicked");
        }
    }
}

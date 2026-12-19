/*
 * Somi Seol
 * CST-150
 * Activity 3
 * 2021220
 */

namespace CST_150_Activity_3
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();

            // properties for selectFileDialog control
            // initial dir shown
            selectFileDialog.InitialDirectory = Application.StartupPath + @"Data";

            // title of dialog
            selectFileDialog.Title = "Browse txt Files";

            // 
            selectFileDialog.DefaultExt = "txt";
            selectFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            // make invisible when start
            lblResults.Visible = false;
            lblSelectedFile.Visible = false;
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        /// <summary>
        /// click event handler to read file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnReadFileClickEvent(object sender, EventArgs e)
        {
            string txtFile = "";
            string dirLocation = "";
            const int PadSpace = 20;
            string header1 = "Type", header2 = "Color", header3 = "Qty";
            string headerLine1 = "----", headerLine2 = "-----", headerLine3 = "---";

            // show file dialog once button clicked
            if (this.selectFileDialog.ShowDialog() == DialogResult.OK)
            {
                // read in text file selected
                txtFile = this.selectFileDialog.FileName;

                // get path
                dirLocation = Path.GetFullPath(selectFileDialog.FileName);

                // show selected file and path in label
                lblSelectedFile.Text = txtFile;

                // make label visible
                lblSelectedFile.Visible = true;

                // read all lines into 1d str arr
                string[] lines = File.ReadAllLines(txtFile);

                // populate label w arr
                // clear label beforehand
                lblResults.Text = "";

                // header
                lblResults.Text = string.Format("{0}{1}{2}\n", header1.PadRight(PadSpace), header2.PadRight(PadSpace), header3.PadRight(PadSpace));
                lblResults.Text += string.Format("{0}{1}{2}\n", headerLine1.PadRight(PadSpace), headerLine2.PadRight(PadSpace), headerLine3.PadRight(PadSpace));
                foreach (string line in lines)
                {
                    // split lines into arr
                    string[] inventoryList = line.Split(",");

                    for (int i = 0; i < inventoryList.Length; i++)
                    {
                        lblResults.Text += inventoryList[i].PadRight(PadSpace);
                    }
                    // newline
                    lblResults.Text += "\n";
                }
                // make label visible 
                lblResults.Visible = true;
            }
        }
    }
}

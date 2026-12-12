/*
 * Somi Seol
 * CST-150
 * Activity 2
 * 20261213
 */

namespace CST_150_Activity_2
{
    public partial class FrmSeconds : Form
    {
        public FrmSeconds()
        {
            InitializeComponent();
            lblResults.Visible = false;  // label starts invisible
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ManageSecondsEventHandler(object sender, EventArgs e)
        {
            // declare & init
            int seconds = 0;

            // constants
            const int SecondsInMinutes = 60;
            const int SecondsInHours = 3600;
            const int SecondsInDays = 86400;

            lblResults.Visible = false;  // label invisible
            lblResults.ForeColor = Color.Black;  // default color black

            if (int.TryParse(txtUserEntry.Text, out seconds))
            {
                if (seconds >= SecondsInMinutes)
                {
                    lblResults.Text = string.Format("There are {0:#,#} minute(s) in {1:#,#} seconds.\n", seconds / SecondsInMinutes, seconds);
                    lblResults.Visible = true;

                    if (seconds >= SecondsInHours)
                    {
                        lblResults.Text += string.Format("Threre are {0:#,#} hours in {1:#,#} seconds.\n", seconds / SecondsInHours, seconds);
                        lblResults.Visible = true;

                        if (seconds >= SecondsInDays)
                        {
                            lblResults.Text += string.Format("Threre are {0:#,#} days in {1:#,#} seconds.\n", seconds / SecondsInDays, seconds);
                            lblResults.Visible = true;
                        }
                    }
                }
                else
                {
                    lblResults.Text = "Please enter an integer larger than 59";
                    lblResults.ForeColor = Color.Red;
                    lblResults.Visible = true;

                    
                }
            }
            else  // executed if user did not input int
            {
                lblResults.Text = "Please enter an int to continue...";
                lblResults.ForeColor = Color.Red;
                lblResults.Visible = true;
            }
        }
    }
}

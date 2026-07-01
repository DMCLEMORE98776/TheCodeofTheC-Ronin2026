using System.Drawing.Text;
using System.Runtime.CompilerServices;

namespace TheCodeofTheC_Ronin2026Sim
{ // this is the start of the namespace
    public partial class mainForm : Form
    { // this is the start of the class



        public mainForm()
        { // this is the start of the mainForm or the "home page".
            InitializeComponent();
            
            btnBack.Visible = false;

        }

        private void LoadPage(UserControl Page)
        {
            pnlContainer.Controls.Clear(); //Wipe old page
            Page.Dock = DockStyle.Fill; // This stretches the new page
            pnlContainer.Controls.Add(Page); // This shows the page

            
        }

        // this will start the sim from the beginning
        private void btnStart_Click(object sender, EventArgs e)
        {
            LoadPage(new RoninStart());

            btnStart.Visible = false;
            btnContinue.Visible = false;
            btnOptions.Visible = false;
            btnCredits.Visible = false;
            btnExit.Visible = false;
            btnBack.Visible = false;
        }

        // this will continue where we left off if we save and exit the game
        private void btnContinue_Click(object sender, EventArgs e)
        {
            // LoadPage(new RoninContinue());

            btnStart.Visible = false;
            btnContinue.Visible = false;
            btnOptions.Visible = false;
            btnCredits.Visible = false;
            btnExit.Visible = false;
            btnBack.Visible = false;

        }

        // this calls a cosmetic options page - simply for aesthics! :)
        private void btnOptions_Click(object sender, EventArgs e)
        {
            // LoadPage(new RoninOptions());

            btnBack.Visible = true;

            // changes the background image to the options page
            this.BackgroundImage = Properties.Resources.RoninOptions;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            btnStart.Visible = false;
            btnContinue.Visible = false;
            btnOptions.Visible = false;
            btnCredits.Visible = false;
            btnExit.Visible = false;

        }

        // this loads the credits page. 
        private void btnCredits_Click(object sender, EventArgs e)
        {
            // LoadPage(new RoninCredits());
            btnBack.Visible = true;

            // changes the background image to the credits page
            this.BackgroundImage = Properties.Resources.RoninCredits;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            btnStart.Visible = false;
            btnContinue.Visible = false;
            btnOptions.Visible = false;
            btnCredits.Visible = false;
            btnExit.Visible = false;


        }

        // this exits the game
        private void btnExit_Click(object sender, EventArgs e)
        {
            // place code here that saves and closes the game.
            Application.Exit();
        }
        private void pnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        // a simple way to get back to the main menu - this will restart the application and return to the main menu.
        private void btnBack_Click(object sender, EventArgs e)
        {
            // this resets the application - it will restart the application and return to the main menu.
            Application.Restart();

            btnBack.Visible = false; btnExit.Visible = false;
        }
    } // this is the close of the class

} // this is the close of the namespace
 
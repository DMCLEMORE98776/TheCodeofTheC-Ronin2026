using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheCodeofTheC_Ronin2026Sim
{
    public partial class RoninFreelance : UserControl
    {
        public RoninFreelance()
        {
            InitializeComponent();
        }

        private void RoninFreelance_Load(object sender, EventArgs e)
        {
            // LoadPage(new RoninFreelance());
            // this is where you can add functionality for when the Freelance page is loaded

            // i need the stats to update from whatever action comes after train/debug/freelance button is pushed.
            // we accomplish this by using the GlobalData class to store our variables and then updating the labels with the new values.
            // updating stats from previous user controls
            UpdateStats();
            // GlobalData.gskill = 15;
            // commenting out lables for now, as they are not updating correctly. I will need to figure out how to update them after the button is pressed.
            lblSkill.Text = "Skill:" + GlobalData.gskill.ToString();
            // GlobalData.gXP = 10;
            lblXP.Text = "XP:" + GlobalData.gXP.ToString();
            // GlobalData.gmoney = 25;
            lblMoney.Text = "Money:" + GlobalData.gmoney.ToString();

            // lblSkill.Text = skill.ToString();
            // lblXP.Text = XP.ToString();
            // lblMoney.Text = money.ToString();

            lblStart.Text = "Very wise, young coder. \n Good fortune will fine those who seek it. \n The more you practice, the more you improve, \n " +
             "the more you improve, the more you make! \n ";

            btnContinue.Visible = false;

        }

        private void LoadPage(UserControl Page)
        { // the panel controls
            pnlContainer.Controls.Clear(); //Wipe old page
            Page.Dock = DockStyle.Fill; // This stretches the new page
            pnlContainer.Controls.Add(Page); // This shows the page
        }

        private void UpdateStats()
        {

            lblSkill.Text = $"Skill: {GlobalData.gskill}";
            lblXP.Text = $"XP: {GlobalData.gXP}";
            lblMoney.Text = $"Money: {GlobalData.gmoney}";
        }

        private void lblStart_Click(object sender, EventArgs e)
        {
            // This is where you can add functionality for when the Start label is clicked
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            // LoadPage(new RoninContinue());
        }

        private void lblMoney_Click(object sender, EventArgs e)
        {
            // This is where you can add functionality for when the Money label is clicked
        }

        private void lblXP_Click(object sender, EventArgs e)
        {
            // This is where you can add functionality for when the XP label is clicked
        }

        private void lblSkill_Click(object sender, EventArgs e)
        {
            // This is where you can add functionality for when the Skill label is clicked
        }

        private void btnFreelance_Click(object sender, EventArgs e)
        {
            // This is where you can add functionality for when the Freelance button is clicked
            // if the user presses this button again, we will update the label
            lblStart.Text =
                "Sensei Says: Very good, but remember to spend wisely. \n Do not be too greedy for money,\n " +
                "you could lose yourself.";

            GlobalData.gmoney = GlobalData.gmoney + 50;
            UpdateStats();
        }

        private void btnTrain_Click(object sender, EventArgs e)
        {
            // This is where you can add functionality for when the Train button is clicked

            LoadPage(new RoninTrain());

            GlobalData.gskill = GlobalData.gskill + 10;
            UpdateStats();

            btnTrain.Visible = false;
            btnDebug.Visible = false;
            btnFreelance.Visible = false;
            btnContinue.Visible = false;
            lblStart.Visible = false;
            lblSkill.Visible = false;
            lblXP.Visible = false;
            lblMoney.Visible = false;
            lblStart.Visible = false;

        }

        private void btnDebug_Click(object sender, EventArgs e)
        {
            // This is where you can add functionality for when the Debug button is clicked

            LoadPage(new RoninDebug());

            GlobalData.gXP = +20;
            UpdateStats();

            btnTrain.Visible = false;
            btnDebug.Visible = false;
            btnFreelance.Visible = false;
            btnContinue.Visible = false;
            lblSkill.Visible = false;
            lblXP.Visible = false;
            lblMoney.Visible = false;
            lblStart.Visible = false;
        }

        private void pnlContainer_Paint(object sender, PaintEventArgs e)
        {
            // This is where you can add functionality for when the Container panel is painted
        }

    }
}

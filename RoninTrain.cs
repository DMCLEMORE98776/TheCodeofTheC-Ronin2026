using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheCodeofTheC_Ronin2026Sim
{
    public partial class RoninTrain : UserControl
    {
        public RoninTrain()
        {
            InitializeComponent();
        }
        // I want these int to emulate what is already established.


        private void RoninTrain_Load(object sender, EventArgs e)
        {
            // i need the stats to update from whatever action comes after train/debug/freelance button is pushed.
            // we accomplish this by using the GlobalData class to store our variables and then updating the labels with the new values.
            GlobalData.gskill = 15;
            // commenting out lables for now, as they are not updating correctly. I will need to figure out how to update them after the button is pressed.
            lblSkill.Text = "Skill:" + GlobalData.gskill.ToString();
            GlobalData.gXP = 10;
            lblXP.Text = "XP:" + GlobalData.gXP.ToString();
            GlobalData.gmoney = 25;
            lblMoney.Text = "Money:" + GlobalData.gmoney.ToString();

            // lblSkill.Text = skill.ToString();
            // lblXP.Text = XP.ToString();
            // lblMoney.Text = money.ToString();

            lblStart.Text = "Very good, young coder. \n The best way to strengthen your coding is to study. \n Become familiar with your teachings. \n " +
             "Every term, every definition, every point of knowledge is synominous to power! \n " +
             "Study hard, so you can show yourself knowledgeable!";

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

        private void btnDebug_Click_1(object sender, EventArgs e)
        {
            LoadPage(new RoninDebug());

            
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

        private void btnTrain_Click(object sender, EventArgs e)
        {
            // if the user presses this button again, we will update the label
            lblStart.Text =
                "Sensei Says: You are persistent in your training. \n Do not overwork yourself however, \n " +
                "for there is much more to be done.";

            GlobalData.gskill = GlobalData.gskill +10;
            UpdateStats();

        }

        private void btnFreelance_Click(object sender, EventArgs e)
        {
            LoadPage(new RoninFreelance());

           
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
    }
}

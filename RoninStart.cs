using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace TheCodeofTheC_Ronin2026Sim
{ // this is the beginning on the namespace
    public partial class RoninStart : UserControl
    { // this is the beginning of the class
        public RoninStart()
        {
            InitializeComponent();
        }
        // these are my starting variables for the game
        // instead of using regular int variables, I will use the GlobalData class to store my variables so that they can be accessed from any userControl in the project.
        // public int skill = 0;
        // public int XP = 0;
        // public int money = 0;


        //this is the beginning of the start page  - every scenario will run from here
        private void RoninStart_Load(object sender, EventArgs e)
        {
            // these link the variables to their labels
            GlobalData.gskill = 5;
            lblSkill.Text = "Skill:" + GlobalData.gskill.ToString();
            GlobalData.gXP = 10;
            lblXP.Text = "XP:" + GlobalData.gXP.ToString();
            GlobalData.gmoney = 25;
            lblMoney.Text = "Money:" + GlobalData.gmoney.ToString();
            // this is the opening text for the start screen

            lblStart.Text = "Welcome, young coder. \n This is the beginning of your journey as a samurai software developer. \n" +
             "Here in this dojo we will train to sharpen our minds and spirits. \n " +
             "Your actions have an impact on your path, so choose wisely!";


            // btnBack.visible = false;
        }
        // the panel includes all info: btns, lbls, etc - can be copied and pasted to other userControls
        private void LoadPage(UserControl Page)
        { // the panel controls
            pnlContainer.Controls.Clear(); //Wipe old page
            Page.Dock = DockStyle.Fill; // This stretches the new page
            pnlContainer.Controls.Add(Page); // This shows the page
        }
        // this is your method to update your variables
        private void UpdateStats()
        {

             lblSkill.Text = $"Skill: {GlobalData.gskill}";
             lblXP.Text = $"XP: {GlobalData.gXP}";
             lblMoney.Text = $"Money: {GlobalData.gmoney}";



        }

        // this is your method for the dialog box label - or your opening text
        private void lblStart_Click(object sender, EventArgs e)
        {
            //lblStart.Text = "Welcome, young coder. This is the beginning of your journey as a samurai software developer. \n" +
            // "Here in this dojo we will train to sharpen our minds and spirits. \n " +
            // "Your actions have an impact on your path, so choose wisely!";
        }

        // this btn will run the "training" scenario - thus increasing skill by 10
        // we want to make sure that when we switch pages, we hide all the buttons.
        // each page will have their own buttons to continue the story, but we want to make sure that the user can't click on the other buttons while in a scenario.
        private void btnTrain_Click(object sender, EventArgs e)
        {
            LoadPage(new RoninTrain());

            GlobalData.gskill = +10;
            UpdateStats();

            btnTrain.Visible = false;
            btnDebug.Visible = false;
            btnFreelance.Visible = false;
            btnContinue.Visible = false;
            lblStart.Visible = false;
            lblSkill.Visible = false;
            lblXP.Visible = false;
            lblMoney.Visible = false;
        }

        private void btnDebug_Click(object sender, EventArgs e)
        {
            LoadPage(new RoninDebug());

            GlobalData.gXP = +20;
            UpdateStats();

            btnTrain.Visible = false;
            btnDebug.Visible = false;
            btnFreelance.Visible = false;
            btnContinue.Visible = false;
            lblStart.Visible = false;
            lblSkill.Visible = false;
            lblXP.Visible = false;
            lblMoney.Visible = false;
        }

        private void btnFreelance_Click(object sender, EventArgs e)
        {
            LoadPage(new RoninFreelance());

            GlobalData.gmoney = +50;
            UpdateStats();

            btnTrain.Visible = false;
            btnDebug.Visible = false;
            btnFreelance.Visible = false;
            btnContinue.Visible = false;
            lblStart.Visible = false;
            lblSkill.Visible = false;
            lblXP.Visible = false;
            lblMoney.Visible = false;
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            lblStart.Text = "Select one of the options below to start your journey! Good Luck!";
        }

        private void lblXP_Click(object sender, EventArgs e)
        {

        }

        private void lblSkill_Click(object sender, EventArgs e)
        {
        }
    } // this is the end of the class
} // this is the end of the namespace

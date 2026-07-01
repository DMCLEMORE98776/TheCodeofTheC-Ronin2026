namespace TheCodeofTheC_Ronin2026Sim
{
    partial class RoninFreelance
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMoney = new Label();
            lblXP = new Label();
            lblSkill = new Label();
            btnContinue = new Button();
            lblStart = new Label();
            btnFreelance = new Button();
            btnDebug = new Button();
            btnTrain = new Button();
            pnlContainer = new Panel();
            pnlContainer.SuspendLayout();
            SuspendLayout();
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.BackColor = Color.DarkSeaGreen;
            lblMoney.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            lblMoney.ForeColor = Color.DarkGreen;
            lblMoney.Location = new Point(61, 435);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(69, 21);
            lblMoney.TabIndex = 21;
            lblMoney.Text = "Money:";
            lblMoney.Click += lblMoney_Click;
            // 
            // lblXP
            // 
            lblXP.AutoSize = true;
            lblXP.BackColor = Color.DarkSeaGreen;
            lblXP.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            lblXP.ForeColor = Color.DarkGreen;
            lblXP.Location = new Point(61, 407);
            lblXP.Name = "lblXP";
            lblXP.Size = new Size(37, 21);
            lblXP.TabIndex = 20;
            lblXP.Text = "XP:";
            lblXP.Click += lblXP_Click;
            // 
            // lblSkill
            // 
            lblSkill.AutoSize = true;
            lblSkill.BackColor = Color.DarkSeaGreen;
            lblSkill.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            lblSkill.ForeColor = Color.DarkGreen;
            lblSkill.Location = new Point(61, 380);
            lblSkill.Name = "lblSkill";
            lblSkill.Size = new Size(49, 21);
            lblSkill.TabIndex = 19;
            lblSkill.Text = "Skill:";
            lblSkill.Click += lblSkill_Click;
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.DarkSeaGreen;
            btnContinue.FlatStyle = FlatStyle.Popup;
            btnContinue.Location = new Point(534, 134);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(75, 23);
            btnContinue.TabIndex = 18;
            btnContinue.Text = "Continue";
            btnContinue.UseVisualStyleBackColor = false;
            btnContinue.Click += btnContinue_Click;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.BackColor = Color.Transparent;
            lblStart.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStart.ForeColor = Color.DarkSeaGreen;
            lblStart.Location = new Point(93, 51);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(86, 18);
            lblStart.TabIndex = 17;
            lblStart.Text = "Sensei Says:";
            lblStart.Click += lblStart_Click;
            // 
            // btnFreelance
            // 
            btnFreelance.BackColor = Color.Transparent;
            btnFreelance.Cursor = Cursors.Hand;
            btnFreelance.FlatStyle = FlatStyle.Popup;
            btnFreelance.Location = new Point(464, 465);
            btnFreelance.Name = "btnFreelance";
            btnFreelance.Size = new Size(188, 80);
            btnFreelance.TabIndex = 16;
            btnFreelance.UseVisualStyleBackColor = false;
            btnFreelance.Click += btnFreelance_Click;
            // 
            // btnDebug
            // 
            btnDebug.BackColor = Color.Transparent;
            btnDebug.Cursor = Cursors.Hand;
            btnDebug.FlatStyle = FlatStyle.Popup;
            btnDebug.Location = new Point(261, 465);
            btnDebug.Name = "btnDebug";
            btnDebug.Size = new Size(187, 80);
            btnDebug.TabIndex = 15;
            btnDebug.UseVisualStyleBackColor = false;
            btnDebug.Click += btnDebug_Click;
            // 
            // btnTrain
            // 
            btnTrain.BackColor = Color.Transparent;
            btnTrain.Cursor = Cursors.Hand;
            btnTrain.FlatStyle = FlatStyle.Popup;
            btnTrain.Location = new Point(57, 465);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(188, 80);
            btnTrain.TabIndex = 14;
            btnTrain.UseVisualStyleBackColor = false;
            btnTrain.Click += btnTrain_Click;
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.Transparent;
            pnlContainer.Controls.Add(btnContinue);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(711, 570);
            pnlContainer.TabIndex = 22;
            pnlContainer.Paint += pnlContainer_Paint;
            // 
            // RoninFreelance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.C_Ronin_Market1;
            BackgroundImageLayout = ImageLayout.Center;
            Controls.Add(lblMoney);
            Controls.Add(lblXP);
            Controls.Add(lblSkill);
            Controls.Add(lblStart);
            Controls.Add(btnFreelance);
            Controls.Add(btnDebug);
            Controls.Add(btnTrain);
            Controls.Add(pnlContainer);
            DoubleBuffered = true;
            Name = "RoninFreelance";
            Size = new Size(711, 570);
            Load += RoninFreelance_Load;
            pnlContainer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMoney;
        private Label lblXP;
        private Label lblSkill;
        private Button btnContinue;
        private Label lblStart;
        private Button btnFreelance;
        private Button btnDebug;
        private Button btnTrain;
        private Panel pnlContainer;
    }
}

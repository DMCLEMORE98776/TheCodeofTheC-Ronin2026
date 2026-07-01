namespace TheCodeofTheC_Ronin2026Sim
{
    partial class RoninStart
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
            btnTrain = new Button();
            btnDebug = new Button();
            btnFreelance = new Button();
            lblStart = new Label();
            btnContinue = new Button();
            lblSkill = new Label();
            lblXP = new Label();
            lblMoney = new Label();
            pnlContainer = new Panel();
            pnlContainer.SuspendLayout();
            SuspendLayout();
            // 
            // btnTrain
            // 
            btnTrain.BackColor = Color.Transparent;
            btnTrain.Cursor = Cursors.Hand;
            btnTrain.FlatStyle = FlatStyle.Popup;
            btnTrain.Location = new Point(57, 487);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(188, 80);
            btnTrain.TabIndex = 0;
            btnTrain.UseVisualStyleBackColor = false;
            btnTrain.Click += btnTrain_Click;
            // 
            // btnDebug
            // 
            btnDebug.BackColor = Color.Transparent;
            btnDebug.Cursor = Cursors.Hand;
            btnDebug.FlatStyle = FlatStyle.Popup;
            btnDebug.Location = new Point(267, 488);
            btnDebug.Name = "btnDebug";
            btnDebug.Size = new Size(190, 80);
            btnDebug.TabIndex = 1;
            btnDebug.UseVisualStyleBackColor = false;
            btnDebug.Click += btnDebug_Click;
            // 
            // btnFreelance
            // 
            btnFreelance.BackColor = Color.Transparent;
            btnFreelance.Cursor = Cursors.Hand;
            btnFreelance.FlatStyle = FlatStyle.Popup;
            btnFreelance.Location = new Point(473, 486);
            btnFreelance.Name = "btnFreelance";
            btnFreelance.Size = new Size(186, 80);
            btnFreelance.TabIndex = 2;
            btnFreelance.UseVisualStyleBackColor = false;
            btnFreelance.Click += btnFreelance_Click;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.BackColor = Color.Transparent;
            lblStart.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStart.ForeColor = Color.DarkSeaGreen;
            lblStart.Location = new Point(107, 54);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(81, 18);
            lblStart.TabIndex = 3;
            lblStart.Text = "Sensei Says";
            lblStart.TextAlign = ContentAlignment.MiddleCenter;
            lblStart.Click += lblStart_Click;
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.DarkSeaGreen;
            btnContinue.FlatStyle = FlatStyle.Popup;
            btnContinue.Location = new Point(548, 151);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(75, 23);
            btnContinue.TabIndex = 4;
            btnContinue.Text = "Continue";
            btnContinue.UseVisualStyleBackColor = false;
            btnContinue.Click += btnContinue_Click;
            // 
            // lblSkill
            // 
            lblSkill.AutoSize = true;
            lblSkill.BackColor = Color.DarkSeaGreen;
            lblSkill.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            lblSkill.ForeColor = Color.DarkGreen;
            lblSkill.Location = new Point(64, 398);
            lblSkill.Name = "lblSkill";
            lblSkill.Size = new Size(47, 20);
            lblSkill.TabIndex = 5;
            lblSkill.Text = "Skill:";
            lblSkill.Click += lblSkill_Click;
            // 
            // lblXP
            // 
            lblXP.AutoSize = true;
            lblXP.BackColor = Color.DarkSeaGreen;
            lblXP.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            lblXP.ForeColor = Color.DarkGreen;
            lblXP.Location = new Point(64, 425);
            lblXP.Name = "lblXP";
            lblXP.Size = new Size(35, 20);
            lblXP.TabIndex = 6;
            lblXP.Text = "XP:";
            lblXP.Click += lblXP_Click;
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.BackColor = Color.DarkSeaGreen;
            lblMoney.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            lblMoney.ForeColor = Color.DarkGreen;
            lblMoney.Location = new Point(64, 453);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(64, 20);
            lblMoney.TabIndex = 7;
            lblMoney.Text = "Money:";
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.Transparent;
            pnlContainer.Controls.Add(btnContinue);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(721, 579);
            pnlContainer.TabIndex = 8;
            // 
            // RoninStart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.C_Ronin_Start1;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(lblMoney);
            Controls.Add(lblXP);
            Controls.Add(lblSkill);
            Controls.Add(lblStart);
            Controls.Add(btnFreelance);
            Controls.Add(btnDebug);
            Controls.Add(btnTrain);
            Controls.Add(pnlContainer);
            DoubleBuffered = true;
            Name = "RoninStart";
            Size = new Size(721, 579);
            Load += RoninStart_Load;
            pnlContainer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTrain;
        private Button btnDebug;
        private Button btnFreelance;
        private Label lblStart;
        private Button btnContinue;
        private Label lblSkill;
        private Label lblXP;
        private Label lblMoney;
        private Panel pnlContainer;
    }
}

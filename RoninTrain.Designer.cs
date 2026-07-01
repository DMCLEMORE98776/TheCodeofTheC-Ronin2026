namespace TheCodeofTheC_Ronin2026Sim
{
    partial class RoninTrain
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
            lblMoney = new Label();
            lblXP = new Label();
            lblSkill = new Label();
            btnContinue = new Button();
            lblStart = new Label();
            pnlContainer = new Panel();
            pnlContainer.SuspendLayout();
            SuspendLayout();
            // 
            // btnTrain
            // 
            btnTrain.BackColor = Color.Transparent;
            btnTrain.FlatStyle = FlatStyle.Popup;
            btnTrain.Location = new Point(57, 465);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(188, 80);
            btnTrain.TabIndex = 1;
            btnTrain.UseVisualStyleBackColor = false;
            btnTrain.Click += btnTrain_Click;
            // 
            // btnDebug
            // 
            btnDebug.BackColor = Color.Transparent;
            btnDebug.FlatStyle = FlatStyle.Popup;
            btnDebug.Location = new Point(261, 465);
            btnDebug.Name = "btnDebug";
            btnDebug.Size = new Size(188, 80);
            btnDebug.TabIndex = 2;
            btnDebug.UseVisualStyleBackColor = false;
            btnDebug.Click += btnDebug_Click_1;
            // 
            // btnFreelance
            // 
            btnFreelance.BackColor = Color.Transparent;
            btnFreelance.FlatStyle = FlatStyle.Popup;
            btnFreelance.Location = new Point(465, 465);
            btnFreelance.Name = "btnFreelance";
            btnFreelance.Size = new Size(188, 80);
            btnFreelance.TabIndex = 3;
            btnFreelance.UseVisualStyleBackColor = false;
            btnFreelance.Click += btnFreelance_Click;
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.BackColor = Color.DarkSeaGreen;
            lblMoney.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            lblMoney.ForeColor = Color.DarkGreen;
            lblMoney.Location = new Point(61, 439);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(69, 21);
            lblMoney.TabIndex = 12;
            lblMoney.Text = "Money:";
            // 
            // lblXP
            // 
            lblXP.AutoSize = true;
            lblXP.BackColor = Color.DarkSeaGreen;
            lblXP.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            lblXP.ForeColor = Color.DarkGreen;
            lblXP.Location = new Point(61, 411);
            lblXP.Name = "lblXP";
            lblXP.Size = new Size(37, 21);
            lblXP.TabIndex = 11;
            lblXP.Text = "XP:";
            // 
            // lblSkill
            // 
            lblSkill.AutoSize = true;
            lblSkill.BackColor = Color.DarkSeaGreen;
            lblSkill.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic);
            lblSkill.ForeColor = Color.DarkGreen;
            lblSkill.Location = new Point(61, 384);
            lblSkill.Name = "lblSkill";
            lblSkill.Size = new Size(49, 21);
            lblSkill.TabIndex = 10;
            lblSkill.Text = "Skill:";
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.DarkSeaGreen;
            btnContinue.FlatStyle = FlatStyle.Popup;
            btnContinue.Location = new Point(538, 139);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(75, 23);
            btnContinue.TabIndex = 9;
            btnContinue.Text = "Continue";
            btnContinue.UseVisualStyleBackColor = false;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.BackColor = Color.Transparent;
            lblStart.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStart.ForeColor = Color.DarkSeaGreen;
            lblStart.Location = new Point(103, 54);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(86, 18);
            lblStart.TabIndex = 8;
            lblStart.Text = "Sensei Says:";
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.Transparent;
            pnlContainer.Controls.Add(btnContinue);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(710, 572);
            pnlContainer.TabIndex = 13;
            // 
            // RoninTrain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.C_Ronin_Train;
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
            Name = "RoninTrain";
            Size = new Size(710, 572);
            Load += RoninTrain_Load;
            pnlContainer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTrain;
        private Button btnDebug;
        private Button btnFreelance;
        private Label lblMoney;
        private Label lblXP;
        private Label lblSkill;
        private Button btnContinue;
        private Label lblStart;
        private Panel pnlContainer;
    }
}

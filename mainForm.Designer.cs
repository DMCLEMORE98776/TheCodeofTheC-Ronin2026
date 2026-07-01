namespace TheCodeofTheC_Ronin2026Sim
{
    partial class mainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnStart = new Button();
            btnContinue = new Button();
            btnCredits = new Button();
            btnExit = new Button();
            btnOptions = new Button();
            pnlContainer = new Panel();
            btnBack = new Button();
            pnlContainer.SuspendLayout();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Transparent;
            btnStart.Cursor = Cursors.Hand;
            btnStart.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnStart.FlatStyle = FlatStyle.Popup;
            btnStart.Location = new Point(316, 369);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(163, 23);
            btnStart.TabIndex = 0;
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.Transparent;
            btnContinue.Cursor = Cursors.Hand;
            btnContinue.Enabled = false;
            btnContinue.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnContinue.FlatStyle = FlatStyle.Popup;
            btnContinue.Location = new Point(323, 397);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(149, 23);
            btnContinue.TabIndex = 1;
            btnContinue.UseVisualStyleBackColor = false;
            btnContinue.Click += btnContinue_Click;
            // 
            // btnCredits
            // 
            btnCredits.BackColor = Color.Transparent;
            btnCredits.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnCredits.FlatStyle = FlatStyle.Popup;
            btnCredits.Location = new Point(323, 450);
            btnCredits.Name = "btnCredits";
            btnCredits.Size = new Size(149, 23);
            btnCredits.TabIndex = 2;
            btnCredits.UseVisualStyleBackColor = false;
            btnCredits.Click += btnCredits_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Transparent;
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnExit.FlatStyle = FlatStyle.Popup;
            btnExit.Location = new Point(323, 475);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(149, 23);
            btnExit.TabIndex = 3;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnOptions
            // 
            btnOptions.BackColor = Color.Transparent;
            btnOptions.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnOptions.FlatStyle = FlatStyle.Popup;
            btnOptions.Location = new Point(323, 423);
            btnOptions.Name = "btnOptions";
            btnOptions.Size = new Size(149, 23);
            btnOptions.TabIndex = 4;
            btnOptions.UseVisualStyleBackColor = false;
            btnOptions.Click += btnOptions_Click;
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.Transparent;
            pnlContainer.Controls.Add(btnBack);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(775, 519);
            pnlContainer.TabIndex = 5;
            pnlContainer.Paint += pnlContainer_Paint;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(98, 23);
            btnBack.TabIndex = 0;
            btnBack.Text = "Main Menu";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // mainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.C_Ronin_Home1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(775, 519);
            Controls.Add(btnOptions);
            Controls.Add(btnExit);
            Controls.Add(btnCredits);
            Controls.Add(btnContinue);
            Controls.Add(btnStart);
            Controls.Add(pnlContainer);
            DoubleBuffered = true;
            Name = "mainForm";
            Text = "The Code of The C# Ronin!";
            pnlContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnStart;
        private Button btnContinue;
        private Button btnCredits;
        private Button btnExit;
        private Button btnOptions;
        private Panel pnlContainer;
        private Button btnBack;
    }
}

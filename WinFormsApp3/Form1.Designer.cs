namespace WinFormsApp3
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnStartGame = new Button();
            btnQuitGame = new Button();
            lblTitel = new Label();
            lblCreatorName = new Label();
            btnOpenHelp = new Button();
            lblhelpPage = new Label();
            btnHelpContinue = new Button();
            SuspendLayout();
            // 
            // btnStartGame
            // 
            btnStartGame.BackColor = Color.LightBlue;
            btnStartGame.Cursor = Cursors.Hand;
            btnStartGame.Font = new Font("Calibri", 18F);
            btnStartGame.Location = new Point(273, 252);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(217, 78);
            btnStartGame.TabIndex = 0;
            btnStartGame.Text = "Spiel starten";
            btnStartGame.UseVisualStyleBackColor = false;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // btnQuitGame
            // 
            btnQuitGame.BackColor = Color.LightBlue;
            btnQuitGame.Cursor = Cursors.Hand;
            btnQuitGame.Font = new Font("Calibri", 14F);
            btnQuitGame.Location = new Point(273, 348);
            btnQuitGame.Name = "btnQuitGame";
            btnQuitGame.Size = new Size(217, 74);
            btnQuitGame.TabIndex = 1;
            btnQuitGame.Text = "Beenden";
            btnQuitGame.UseVisualStyleBackColor = false;
            btnQuitGame.Click += btnQuitGame_Click;
            // 
            // lblTitel
            // 
            lblTitel.Font = new Font("Calibri", 33F);
            lblTitel.Location = new Point(166, 136);
            lblTitel.Name = "lblTitel";
            lblTitel.Size = new Size(445, 75);
            lblTitel.TabIndex = 2;
            lblTitel.Text = "Infinite Tic Tac Toe";
            // 
            // lblCreatorName
            // 
            lblCreatorName.Font = new Font("Calibri", 15F);
            lblCreatorName.Location = new Point(166, 107);
            lblCreatorName.Name = "lblCreatorName";
            lblCreatorName.Size = new Size(229, 38);
            lblCreatorName.TabIndex = 3;
            lblCreatorName.Text = "Miguel Cabañero's";
            // 
            // btnOpenHelp
            // 
            btnOpenHelp.BackColor = Color.LightBlue;
            btnOpenHelp.Cursor = Cursors.Help;
            btnOpenHelp.Font = new Font("Calibri", 14F);
            btnOpenHelp.Location = new Point(628, 385);
            btnOpenHelp.Name = "btnOpenHelp";
            btnOpenHelp.Size = new Size(127, 53);
            btnOpenHelp.TabIndex = 4;
            btnOpenHelp.Text = "Hilfe";
            btnOpenHelp.UseVisualStyleBackColor = false;
            btnOpenHelp.Click += OpenHelp;
            // 
            // lblhelpPage
            // 
            lblhelpPage.BackColor = Color.White;
            lblhelpPage.BorderStyle = BorderStyle.FixedSingle;
            lblhelpPage.Font = new Font("Calibri", 9F);
            lblhelpPage.Location = new Point(132, 30);
            lblhelpPage.Name = "lblhelpPage";
            lblhelpPage.Size = new Size(490, 370);
            lblhelpPage.TabIndex = 6;
            lblhelpPage.Text = resources.GetString("lblhelpPage.Text");
            lblhelpPage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnHelpContinue
            // 
            btnHelpContinue.BackColor = Color.LightBlue;
            btnHelpContinue.Cursor = Cursors.Help;
            btnHelpContinue.Font = new Font("Calibri", 14F);
            btnHelpContinue.Location = new Point(628, 385);
            btnHelpContinue.Name = "btnHelpContinue";
            btnHelpContinue.Size = new Size(127, 53);
            btnHelpContinue.TabIndex = 7;
            btnHelpContinue.Text = "Weiter";
            btnHelpContinue.UseVisualStyleBackColor = false;
            btnHelpContinue.Click += CloseHelp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(767, 450);
            Controls.Add(btnHelpContinue);
            Controls.Add(lblhelpPage);
            Controls.Add(btnOpenHelp);
            Controls.Add(lblCreatorName);
            Controls.Add(lblTitel);
            Controls.Add(btnQuitGame);
            Controls.Add(btnStartGame);
            MaximizeBox = false;
            Name = "Form1";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StartScreen";
            ResumeLayout(false);
        }

        #endregion

        private Button btnStartGame;
        private Button btnQuitGame;
        private Label lblTitel;
        private Label lblCreatorName;
        private Button btnOpenHelp;
        private Label label1;
        private Label lblhelpPage;
        private Button btnHelpContinue;
    }
}

namespace WinFormsApp3
{
    partial class GameScreen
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnA1 = new Button();
            btnA2 = new Button();
            btnA3 = new Button();
            btnB3 = new Button();
            btnB2 = new Button();
            btnB1 = new Button();
            btnC3 = new Button();
            btnC2 = new Button();
            btnC1 = new Button();
            lblGameInfo = new Label();
            btnMainMenu = new Button();
            btnQuitGame = new Button();
            txtSpieler1 = new TextBox();
            lblSpielerName = new Label();
            btnEingabeSp1 = new Button();
            btnEingabeSp2 = new Button();
            txtSpieler2 = new TextBox();
            btnRestartGame = new Button();
            lblNameSpieler1 = new Label();
            lblNameSpieler2 = new Label();
            lblGewinnSP1 = new Label();
            lblGewinnSP2 = new Label();
            SuspendLayout();
            // 
            // btnA1
            // 
            btnA1.BackColor = Color.White;
            btnA1.Font = new Font("Calibri", 50F);
            btnA1.Location = new Point(189, 121);
            btnA1.Name = "btnA1";
            btnA1.Size = new Size(130, 130);
            btnA1.TabIndex = 0;
            btnA1.UseVisualStyleBackColor = false;
            btnA1.Click += button_Click;
            // 
            // btnA2
            // 
            btnA2.BackColor = Color.White;
            btnA2.Font = new Font("Calibri", 50F);
            btnA2.Location = new Point(325, 121);
            btnA2.Name = "btnA2";
            btnA2.Size = new Size(130, 130);
            btnA2.TabIndex = 1;
            btnA2.UseVisualStyleBackColor = false;
            btnA2.Click += button_Click;
            // 
            // btnA3
            // 
            btnA3.BackColor = Color.White;
            btnA3.Font = new Font("Calibri", 50F);
            btnA3.ForeColor = SystemColors.ControlText;
            btnA3.Location = new Point(461, 121);
            btnA3.Name = "btnA3";
            btnA3.Size = new Size(130, 130);
            btnA3.TabIndex = 2;
            btnA3.UseVisualStyleBackColor = false;
            btnA3.Click += button_Click;
            // 
            // btnB3
            // 
            btnB3.BackColor = Color.White;
            btnB3.Font = new Font("Calibri", 50F);
            btnB3.Location = new Point(461, 257);
            btnB3.Name = "btnB3";
            btnB3.Size = new Size(130, 130);
            btnB3.TabIndex = 5;
            btnB3.UseVisualStyleBackColor = false;
            btnB3.Click += button_Click;
            // 
            // btnB2
            // 
            btnB2.BackColor = Color.White;
            btnB2.Font = new Font("Calibri", 50F);
            btnB2.Location = new Point(325, 257);
            btnB2.Name = "btnB2";
            btnB2.Size = new Size(130, 130);
            btnB2.TabIndex = 4;
            btnB2.UseVisualStyleBackColor = false;
            btnB2.Click += button_Click;
            // 
            // btnB1
            // 
            btnB1.BackColor = Color.White;
            btnB1.Font = new Font("Calibri", 50F);
            btnB1.Location = new Point(189, 257);
            btnB1.Name = "btnB1";
            btnB1.Size = new Size(130, 130);
            btnB1.TabIndex = 3;
            btnB1.UseVisualStyleBackColor = false;
            btnB1.Click += button_Click;
            // 
            // btnC3
            // 
            btnC3.BackColor = Color.White;
            btnC3.Font = new Font("Calibri", 50F);
            btnC3.Location = new Point(461, 393);
            btnC3.Name = "btnC3";
            btnC3.Size = new Size(130, 130);
            btnC3.TabIndex = 8;
            btnC3.UseVisualStyleBackColor = false;
            btnC3.Click += button_Click;
            // 
            // btnC2
            // 
            btnC2.BackColor = Color.White;
            btnC2.Font = new Font("Calibri", 50F);
            btnC2.Location = new Point(325, 393);
            btnC2.Name = "btnC2";
            btnC2.Size = new Size(130, 130);
            btnC2.TabIndex = 7;
            btnC2.UseVisualStyleBackColor = false;
            btnC2.Click += button_Click;
            // 
            // btnC1
            // 
            btnC1.BackColor = Color.White;
            btnC1.Font = new Font("Calibri", 50F);
            btnC1.Location = new Point(189, 393);
            btnC1.Name = "btnC1";
            btnC1.Size = new Size(130, 130);
            btnC1.TabIndex = 6;
            btnC1.UseVisualStyleBackColor = false;
            btnC1.Click += button_Click;
            // 
            // lblGameInfo
            // 
            lblGameInfo.Font = new Font("Calibri", 30F);
            lblGameInfo.Location = new Point(-9, 32);
            lblGameInfo.Name = "lblGameInfo";
            lblGameInfo.Size = new Size(799, 61);
            lblGameInfo.TabIndex = 9;
            lblGameInfo.Text = "\"Spieler\" ist dran:";
            lblGameInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMainMenu
            // 
            btnMainMenu.Cursor = Cursors.Hand;
            btnMainMenu.Font = new Font("Calibri", 13F);
            btnMainMenu.Location = new Point(625, 382);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(133, 61);
            btnMainMenu.TabIndex = 10;
            btnMainMenu.Text = "Hauptmenü";
            btnMainMenu.UseVisualStyleBackColor = true;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // btnQuitGame
            // 
            btnQuitGame.Cursor = Cursors.Hand;
            btnQuitGame.Font = new Font("Calibri", 15F);
            btnQuitGame.Location = new Point(22, 404);
            btnQuitGame.Name = "btnQuitGame";
            btnQuitGame.Size = new Size(133, 61);
            btnQuitGame.TabIndex = 11;
            btnQuitGame.Text = "Beenden";
            btnQuitGame.UseVisualStyleBackColor = true;
            btnQuitGame.Click += btnQuitGame_Click;
            // 
            // txtSpieler1
            // 
            txtSpieler1.Location = new Point(291, 257);
            txtSpieler1.MaxLength = 10;
            txtSpieler1.Name = "txtSpieler1";
            txtSpieler1.Size = new Size(206, 27);
            txtSpieler1.TabIndex = 12;
            // 
            // lblSpielerName
            // 
            lblSpielerName.Font = new Font("Calibri", 14F);
            lblSpielerName.Location = new Point(291, 204);
            lblSpielerName.Name = "lblSpielerName";
            lblSpielerName.Size = new Size(206, 50);
            lblSpielerName.TabIndex = 13;
            lblSpielerName.Text = "Name für Spieler 1:";
            lblSpielerName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEingabeSp1
            // 
            btnEingabeSp1.Font = new Font("Calibri", 11F);
            btnEingabeSp1.Location = new Point(338, 308);
            btnEingabeSp1.Name = "btnEingabeSp1";
            btnEingabeSp1.Size = new Size(103, 40);
            btnEingabeSp1.TabIndex = 14;
            btnEingabeSp1.Text = "Eingeben";
            btnEingabeSp1.UseVisualStyleBackColor = true;
            btnEingabeSp1.Click += btnEingabeSp1_Click;
            // 
            // btnEingabeSp2
            // 
            btnEingabeSp2.Font = new Font("Calibri", 11F);
            btnEingabeSp2.Location = new Point(338, 308);
            btnEingabeSp2.Name = "btnEingabeSp2";
            btnEingabeSp2.Size = new Size(103, 40);
            btnEingabeSp2.TabIndex = 16;
            btnEingabeSp2.Text = "Eingeben";
            btnEingabeSp2.UseVisualStyleBackColor = true;
            btnEingabeSp2.Click += btnEingabeSp2_Click_1;
            // 
            // txtSpieler2
            // 
            txtSpieler2.Location = new Point(291, 257);
            txtSpieler2.MaxLength = 10;
            txtSpieler2.Name = "txtSpieler2";
            txtSpieler2.Size = new Size(206, 27);
            txtSpieler2.TabIndex = 15;
            // 
            // btnRestartGame
            // 
            btnRestartGame.Cursor = Cursors.Hand;
            btnRestartGame.Font = new Font("Calibri", 13F);
            btnRestartGame.Location = new Point(625, 449);
            btnRestartGame.Name = "btnRestartGame";
            btnRestartGame.Size = new Size(133, 61);
            btnRestartGame.TabIndex = 17;
            btnRestartGame.Text = "Neustarten";
            btnRestartGame.UseVisualStyleBackColor = true;
            btnRestartGame.Click += GameReset;
            // 
            // lblNameSpieler1
            // 
            lblNameSpieler1.BackColor = Color.White;
            lblNameSpieler1.BorderStyle = BorderStyle.Fixed3D;
            lblNameSpieler1.Font = new Font("Calibri", 15F);
            lblNameSpieler1.Location = new Point(22, 238);
            lblNameSpieler1.Name = "lblNameSpieler1";
            lblNameSpieler1.Size = new Size(133, 46);
            lblNameSpieler1.TabIndex = 18;
            lblNameSpieler1.Text = "Spieler 1";
            lblNameSpieler1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNameSpieler2
            // 
            lblNameSpieler2.BackColor = Color.White;
            lblNameSpieler2.BorderStyle = BorderStyle.Fixed3D;
            lblNameSpieler2.Font = new Font("Calibri", 15F);
            lblNameSpieler2.Location = new Point(625, 238);
            lblNameSpieler2.Name = "lblNameSpieler2";
            lblNameSpieler2.Size = new Size(133, 46);
            lblNameSpieler2.TabIndex = 19;
            lblNameSpieler2.Text = "Spieler 2";
            lblNameSpieler2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGewinnSP1
            // 
            lblGewinnSP1.BackColor = Color.White;
            lblGewinnSP1.Font = new Font("Calibri", 11F);
            lblGewinnSP1.Location = new Point(22, 284);
            lblGewinnSP1.Name = "lblGewinnSP1";
            lblGewinnSP1.Size = new Size(133, 28);
            lblGewinnSP1.TabIndex = 20;
            lblGewinnSP1.Text = "Score: 0";
            lblGewinnSP1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGewinnSP2
            // 
            lblGewinnSP2.BackColor = Color.White;
            lblGewinnSP2.Font = new Font("Calibri", 11F);
            lblGewinnSP2.Location = new Point(625, 284);
            lblGewinnSP2.Name = "lblGewinnSP2";
            lblGewinnSP2.Size = new Size(133, 28);
            lblGewinnSP2.TabIndex = 21;
            lblGewinnSP2.Text = "Score: 0";
            lblGewinnSP2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GameScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(781, 540);
            Controls.Add(lblGewinnSP2);
            Controls.Add(lblGewinnSP1);
            Controls.Add(lblNameSpieler2);
            Controls.Add(lblNameSpieler1);
            Controls.Add(btnRestartGame);
            Controls.Add(btnEingabeSp2);
            Controls.Add(txtSpieler2);
            Controls.Add(btnEingabeSp1);
            Controls.Add(lblSpielerName);
            Controls.Add(txtSpieler1);
            Controls.Add(btnQuitGame);
            Controls.Add(btnMainMenu);
            Controls.Add(lblGameInfo);
            Controls.Add(btnC3);
            Controls.Add(btnC2);
            Controls.Add(btnC1);
            Controls.Add(btnB3);
            Controls.Add(btnB2);
            Controls.Add(btnB1);
            Controls.Add(btnA3);
            Controls.Add(btnA2);
            Controls.Add(btnA1);
            MaximizeBox = false;
            Name = "GameScreen";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GameScreen";
            FormClosed += ProgrammBeenden;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnA1;
        private Button btnA2;
        private Button btnA3;
        private Button btnB3;
        private Button btnB2;
        private Button btnB1;
        private Button btnC3;
        private Button btnC2;
        private Button btnC1;
        private Label lblGameInfo;
        private Button btnMainMenu;
        private Button btnQuitGame;
        private TextBox txtSpieler1;
        private Label lblSpielerName;
        private Button btnEingabeSp1;
        private Button btnEingabeSp2;
        private TextBox txtSpieler2;
        private Button btnRestartGame;
        private Label lblNameSpieler1;
        private Label lblNameSpieler2;
        private Label lblGewinnSP1;
        private Label lblGewinnSP2;
    }
}
namespace WinFormsApp3
{
    public partial class GameScreen : Form
    {
        bool turn = true; //Variabel, um aktiver Spieler zu wählen.
        int turn_count = 0; //Variabel für Anzahl Spielzüge

        public GameScreen()
        {
            InitializeComponent();


            // versteckt alle Elemente, welche nicht verwendet werden am Anfang
            btnMainMenu.Visible = false; 
            btnQuitGame.Visible = false;
            btnRestartGame.Visible = false;
            lblGameInfo.Visible = false;
            lblGewinnSP1.Visible = false;
            lblGewinnSP2.Visible = false;
            lblNameSpieler1.Visible = false;
            lblNameSpieler2.Visible = false;
            btnA1.Visible = false;
            btnA2.Visible = false;
            btnA3.Visible = false;
            btnB1.Visible = false;
            btnB2.Visible = false;
            btnB3.Visible = false;
            btnC1.Visible = false;
            btnC2.Visible = false;
            btnC3.Visible = false;
            txtSpieler2.Visible = false;
            btnEingabeSp2.Visible = false;


        }

        private string Sp1Name; //Name Spieler 1
        private string Sp2Name; //Name Spieler 2
        private int WinCountSp1; //Anzahl Gewinne Spieler 1
        private int WinCountSp2; //Anzahl Gewinne Spieler 2



        // Liste, sodass man festhalten kann, welcher Knopf der ältester ist
        List<Button> lastTurn = new List<Button>(); 



        // Platzierung von Zeichen
        private void button_Click(object sender, EventArgs e) 
        {
            Button b = (Button)sender;
            if (turn)  // kontrolle ob Zeichen "X" oder "O" ist
                b.Text = "X";
            else
                b.Text = "O";

            lastTurn.Add(b);
            turn = !turn;
            b.Enabled = false;
            Turn_counter(); //Methode für Spielzüge

            ChangeLastButton(); //Methode für Zeichenauflösung

            CheckWinner(); //Methode für Gewinnbedingungen
        }


        //Methode für Zeichenauflösung
        private void ChangeLastButton() 
        {
            if (lastTurn.Count > 6) // bei 7. Zug
            {
                Button warning2 = lastTurn[2];
                warning2.BackColor = Color.White;
                Button secondoldest = lastTurn[1];
                secondoldest.BackColor = Color.White;
                Button oldestTurn = lastTurn[0]; // Ältester Zug
                oldestTurn.Text = ""; // Setze das Textfeld zurück
                oldestTurn.BackColor = Color.White;
                oldestTurn.Enabled = true; // Schalte den Button wieder ein
                lastTurn.RemoveAt(0); // Entferne den ältesten Zug aus der Liste
            }

            if (lastTurn.Count == 6) //bei 6. Zug
            {
                Button warning = lastTurn[0];
                warning.BackColor = Color.Snow; // ältester Zug wird rot
            }
        }


        //Methode für Gewinnbedingungen
        private void CheckWinner() 
        {
            bool active_winner = false;

            //Horizontal Win
            if ((btnA1.Text == btnA2.Text) && (btnA2.Text == btnA3.Text) && (!btnA1.Enabled))
                active_winner = true;
            if ((btnB1.Text == btnB2.Text) && (btnB2.Text == btnB3.Text) && (!btnB1.Enabled))
                active_winner = true;
            if ((btnC1.Text == btnC2.Text) && (btnC2.Text == btnC3.Text) && (!btnC1.Enabled))
                active_winner = true;

            //Vertical Win
            if ((btnA1.Text == btnB1.Text) && (btnB1.Text == btnC1.Text) && (!btnA1.Enabled))
                active_winner = true;
            if ((btnA2.Text == btnB2.Text) && (btnB2.Text == btnC2.Text) && (!btnA2.Enabled))
                active_winner = true;
            if ((btnA3.Text == btnB3.Text) && (btnB3.Text == btnC3.Text) && (!btnA3.Enabled))
                active_winner = true;

            // Diagonal Win
            if ((btnA1.Text == btnB2.Text) && (btnB2.Text == btnC3.Text) && (!btnA1.Enabled))
                active_winner = true;
            if ((btnA3.Text == btnB2.Text) && (btnB2.Text == btnC1.Text) && (!btnA3.Enabled))
                active_winner = true;


            if (active_winner == true) // ist ein aktiver Gewinner vorhanden?
            {
                if (turn_count % 2 == 0) //Spieler 2
                {
                    lblGameInfo.Text = Sp2Name + " hat gewonnen";
                    WinCountSp2++; //Score wird um 1 erhöht
                }

                else
                {                       // Spieler 1
                    lblGameInfo.Text = Sp1Name + " hat gewonnen";
                    WinCountSp1++; //Score wird um 1 erhöht
                }

                btnA1.Enabled = false; // alle Spielknöpfe werden deaktiviert
                btnA2.Enabled = false;
                btnA3.Enabled = false;
                btnB1.Enabled = false;
                btnB2.Enabled = false;
                btnB3.Enabled = false;
                btnC1.Enabled = false;
                btnC2.Enabled = false;
                btnC3.Enabled = false;
                btnMainMenu.Visible = true;
                btnQuitGame.Visible = true;
                btnRestartGame.Visible = true;
                lblGewinnSP1.Text = ("Score: " + WinCountSp1); // Score wird geändert
                lblGewinnSP2.Text = ("Score: " + WinCountSp2);
            }
        }


        //Methode für Spielzüge
        private void Turn_counter() 
        {
            turn_count++; // erhöht anzahl Züge um 1

            if (turn)
                lblGameInfo.Text = (Sp1Name + " ist dran"); // Zeigt welcher Spieler dran ist
            else
                lblGameInfo.Text = (Sp2Name + " ist dran");
        }


        // schliesst Programm wenn Knopf gedrückt wird
        private void btnQuitGame_Click(object sender, EventArgs e) 
        {
            Application.Exit();
        }


        //Öffnet Hauptmenü wenn Gamescreen geschlossen wird
        private void btnMainMenu_Click(object sender, EventArgs e) 
        {
            Form1? form1Window = Application.OpenForms["Form1"] as Form1;
            if (form1Window != null)
            {
                form1Window.Show();
                this.Close();
            }
        }


        // deaktiviert UI für Nameneingabe von Spieler 1
        private void btnEingabeSp1_Click(object sender, EventArgs e) 
        {
            btnEingabeSp1.Visible = false;
            txtSpieler1.Visible = false;

            btnEingabeSp2.Visible = true;
            txtSpieler2.Visible = true;

            lblSpielerName.Text = "Name für Spieler 2:";

            if (txtSpieler1.Text == "") // verhindert namenloser Spieler
            {
                Sp1Name = "Spieler 1";
            }
            else
            {
                Sp1Name = txtSpieler1.Text;  // setzt eingegebener String als Spielername
            }
        }


        // deaktiviert UI für Nameneingabe Spieler 2
        private void btnEingabeSp2_Click_1(object sender, EventArgs e)
        {
            btnEingabeSp2.Visible = false; 
            txtSpieler2.Visible = false;
            lblGameInfo.Visible = true;
            lblNameSpieler1.Visible = true; // aktiviert GUI
            lblNameSpieler2.Visible = true;
            lblGewinnSP1.Visible = true;
            lblGewinnSP2.Visible = true;
            btnA1.Visible = true; // aktiviert alle Knöpfe für Spielfeld
            btnA2.Visible = true;
            btnA3.Visible = true;
            btnB1.Visible = true;
            btnB2.Visible = true;
            btnB3.Visible = true;
            btnC1.Visible = true;
            btnC2.Visible = true;
            btnC3.Visible = true;

            if (txtSpieler2.Text == "") // verhindert namenloser Spieler
            {
                Sp2Name = "Spieler 2";
            }
            else
            {
                Sp2Name = txtSpieler2.Text; // setzt eingegebener String als Spielername
            }

            lblSpielerName.Visible = false;
            lblGameInfo.Text = (Sp1Name + " ist dran");

            lblNameSpieler1.Text = Sp1Name;
            lblNameSpieler2.Text = Sp2Name;
        }

        private void ProgrammBeenden(object sender, FormClosedEventArgs e)
        {
            Form1 form1Window = Application.OpenForms["Form1"] as Form1;
            if (form1Window != null)
            {
                form1Window.Show();
            }
        }


        // Setzt alles zurück und aktiviert Spielknöpfe wieder
        private void GameReset(object sender, EventArgs e)  
        {
            turn = !turn;
            btnA1.Enabled = true; //Knöpfe werden zurückgesetzt
            btnA1.Text = "";
            btnA2.Enabled = true;
            btnA2.Text = "";
            btnA3.Enabled = true;
            btnA3.Text = "";
            btnB1.Enabled = true;
            btnB1.Text = "";
            btnB2.Enabled = true;
            btnB2.Text = "";
            btnB3.Enabled = true;
            btnB3.Text = "";
            btnC1.Enabled = true;
            btnC1.Text = "";
            btnC2.Enabled = true;
            btnC2.Text = "";
            btnC3.Enabled = true;
            btnC3.Text = "";

            Button secondoldest = lastTurn[0];
            secondoldest.BackColor = Color.White; //setzt Farbe wieder zürück

            lastTurn.Clear(); //löscht Inhalt von der Liste
            turn_count = 0;

            btnQuitGame.Visible = false; //deaktiviert Endscreen Knöpfe
            btnMainMenu.Visible = false;
            btnRestartGame.Visible = false;


            if (turn)
            {
                lblGameInfo.Text = (Sp1Name + " ist dran");

            }
            else
            {
                lblGameInfo.Text = (Sp2Name + " ist dran");
            }
        }
    }
}

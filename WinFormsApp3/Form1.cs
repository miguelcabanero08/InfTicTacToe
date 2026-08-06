namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblhelpPage.Visible = false;
            btnHelpContinue.Visible = false;
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            GameScreen gameWindow = new GameScreen();
            gameWindow.Show();
            this.Hide();
        }

        private void btnQuitGame_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenHelp(object sender, EventArgs e)
        {
            btnQuitGame.Visible = false;
            btnStartGame.Visible = false;
            lblCreatorName.Visible = false;
            lblTitel.Visible = false;
            lblhelpPage.Visible = true;
            btnOpenHelp.Visible = false;
            btnHelpContinue.Visible = true;
        }

        private void CloseHelp(object sender, EventArgs e)
        {
            lblhelpPage.Visible=false;
            btnHelpContinue.Visible=false;
            btnOpenHelp.Visible = true;
            btnQuitGame.Visible = true;
            btnStartGame.Visible=true;
            lblCreatorName.Visible=true;
            lblTitel.Visible=true;
        }
    }
}

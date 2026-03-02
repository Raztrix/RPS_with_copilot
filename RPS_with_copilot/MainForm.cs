using System.Drawing;
using System.Windows.Forms;

namespace RPS_with_copilot
{
    public class MainForm : Form
    {
        private readonly Button btnRock;
        private readonly Button btnPaper;
        private readonly Button btnScissors;
        private readonly Button btnReset;

        private readonly Label lblComputerChoice;
        private readonly Label lblRoundResult;

        private readonly Label lblPlayerScore;
        private readonly Label lblComputerScore;
        private readonly Label lblTies;

        private int playerScore;
        private int computerScore;
        private int ties;

        private readonly Random rng = new Random();

        public MainForm()
        {
            BackColor = Color.FromArgb(240, 240, 245);
            Text = "Rock Paper Scissors";
            
            // Make window responsive to screen size
            AutoScaleMode = AutoScaleMode.Dpi;
            var screenSize = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1024, 768);
            int formWidth = Math.Min(600, screenSize.Width - 50);
            int formHeight = Math.Min(400, screenSize.Height - 100);
            ClientSize = new Size(formWidth, formHeight);
            
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(400, 300);
            KeyPreview = true; // to capture R/P/S/Q keys
            StartPosition = FormStartPosition.CenterScreen;

            // Layout with flexible sizing
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), ColumnCount = 2, RowCount = 5, AutoSize = false };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 15));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10));

            // Buttons with enhanced styling and responsive fonts
            btnRock = new Button { Text = "R - Rock", Dock = DockStyle.Fill, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold), BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, AutoEllipsis = true };
            btnRock.FlatAppearance.BorderSize = 0;
            btnPaper = new Button { Text = "P - Paper", Dock = DockStyle.Fill, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold), BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, AutoEllipsis = true };
            btnPaper.FlatAppearance.BorderSize = 0;
            btnScissors = new Button { Text = "S - Scissors", Dock = DockStyle.Fill, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold), BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, AutoEllipsis = true };
            btnScissors.FlatAppearance.BorderSize = 0;
            btnReset = new Button { Text = "Reset", Dock = DockStyle.Fill, Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold), BackColor = Color.FromArgb(200, 100, 100), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, AutoEllipsis = true };
            btnReset.FlatAppearance.BorderSize = 0;

            btnRock.Click += (s, e) => PlayRound(Choice.Rock);
            btnPaper.Click += (s, e) => PlayRound(Choice.Paper);
            btnScissors.Click += (s, e) => PlayRound(Choice.Scissors);
            btnReset.Click += (s, e) => ResetScores();

            // Labels with enhanced styling and responsive sizing
            lblComputerChoice = new Label { Text = "Computer chose: -", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold), BackColor = Color.FromArgb(200, 220, 240), Padding = new Padding(10), AutoEllipsis = true };
            lblRoundResult = new Label { Text = "Result: -", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold), BackColor = Color.LightGray, ForeColor = Color.Black, Padding = new Padding(10), AutoEllipsis = true };

            lblPlayerScore = new Label { Text = "Player: 0", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold), BackColor = Color.FromArgb(144, 238, 144), Padding = new Padding(5) };
            lblComputerScore = new Label { Text = "Computer: 0", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold), BackColor = Color.FromArgb(255, 160, 160), Padding = new Padding(5) };
            lblTies = new Label { Text = "Ties: 0", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold), BackColor = Color.FromArgb(255, 255, 150), Padding = new Padding(5) };

            // Arrange controls in the layout
            mainLayout.Controls.Add(btnRock, 0, 0);
            mainLayout.Controls.Add(btnPaper, 1, 0);
            mainLayout.SetColumnSpan(btnScissors, 2);
            mainLayout.Controls.Add(btnScissors, 0, 1);

            var infoPanel = new TableLayoutPanel { ColumnCount = 1, RowCount = 2, Dock = DockStyle.Fill };
            infoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            infoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            infoPanel.Controls.Add(lblComputerChoice, 0, 0);
            infoPanel.Controls.Add(lblRoundResult, 0, 1);
            mainLayout.Controls.Add(infoPanel, 0, 2);
            mainLayout.SetColumnSpan(infoPanel, 2);

            var scorePanel = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, Dock = DockStyle.Fill };
            scorePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            scorePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            scorePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            scorePanel.Controls.Add(lblPlayerScore, 0, 0);
            scorePanel.Controls.Add(lblComputerScore, 1, 0);
            scorePanel.Controls.Add(lblTies, 2, 0);

            mainLayout.Controls.Add(scorePanel, 0, 3);
            mainLayout.Controls.Add(btnReset, 1, 3);

            Controls.Add(mainLayout);

            // Keyboard handling
            KeyDown += MainForm_KeyDown;
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R) { btnRock.PerformClick(); e.Handled = true; }
            else if (e.KeyCode == Keys.P) { btnPaper.PerformClick(); e.Handled = true; }
            else if (e.KeyCode == Keys.S) { btnScissors.PerformClick(); e.Handled = true; }
            else if (e.KeyCode == Keys.Q) { Close(); e.Handled = true; }
        }

        private void PlayRound(Choice playerChoice)
        {
            Choice computerChoice = GameLogic.GetComputerChoice(rng);
            RoundResult result = GameLogic.DetermineWinner(playerChoice, computerChoice);

            lblComputerChoice.Text = "Computer chose: " + GameLogic.ChoiceName(computerChoice);
            
            switch (result)
            {
                case RoundResult.PlayerWins:
                    lblRoundResult.Text = "You win! 🎉";
                    lblRoundResult.BackColor = Color.FromArgb(144, 238, 144); // Light green
                    lblRoundResult.ForeColor = Color.DarkGreen;
                    playerScore++;
                    break;
                case RoundResult.ComputerWins:
                    lblRoundResult.Text = "Computer wins! 🤖";
                    lblRoundResult.BackColor = Color.FromArgb(255, 160, 160); // Light red
                    lblRoundResult.ForeColor = Color.DarkRed;
                    computerScore++;
                    break;
                case RoundResult.Tie:
                    lblRoundResult.Text = "It's a tie! 🤝";
                    lblRoundResult.BackColor = Color.FromArgb(255, 255, 150); // Light yellow
                    lblRoundResult.ForeColor = Color.DarkGoldenrod;
                    ties++;
                    break;
            }

            UpdateScoreLabels();
        }

        private void UpdateScoreLabels()
        {
            lblPlayerScore.Text = $"Player: {playerScore}";
            lblComputerScore.Text = $"Computer: {computerScore}";
            lblTies.Text = $"Ties: {ties}";
        }

        private void ResetScores()
        {
            playerScore = 0;
            computerScore = 0;
            ties = 0;
            lblComputerChoice.Text = "Computer chose: -";
            lblRoundResult.Text = "Result: -";
            lblRoundResult.BackColor = Color.LightGray;
            lblRoundResult.ForeColor = Color.Black;
            UpdateScoreLabels();
        }
    }
}


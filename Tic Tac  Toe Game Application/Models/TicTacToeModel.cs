namespace Tic_Tac__Toe_Game_Application.Models
{
    public class TicTacToeModel
    {
        public string RoomId { get; set; } // To track which game we are in
        public string[] Board { get; set; } = new string[9];
        public string CurrentPlayer { get; set; } = "X";
        public string Winner { get; set; }

        // --- PLAYER IDENTITY ---
        public string PlayerXName { get; set; }
        public string PlayerOName { get; set; }

        // --- SESSION STATS (Current Match History) ---
        public int GamesPlayed { get; set; }
        public int XWins { get; set; }
        public int OWins { get; set; }
        public int Draws { get; set; }

        public TicTacToeModel()
        {
            for (int i = 0; i < 9; i++)
                Board[i] = "";
        }

        public bool MakeMove(int index, string player)
        {
            if (index < 0 || index > 8 || Winner != null || player != CurrentPlayer || !string.IsNullOrEmpty(Board[index]))
                return false;

            Board[index] = player;

            if (CheckWinner())
            {
                GamesPlayed++;
                if (Winner == "X") XWins++;
                else if (Winner == "O") OWins++;
            }
            else if (!Board.Contains(""))
            {
                Winner = "Draw";
                GamesPlayed++;
                Draws++;
            }
            else
            {
                CurrentPlayer = CurrentPlayer == "X" ? "O" : "X";
            }
            return true;
        }

        private bool CheckWinner()
        {
            int[,] winPatterns = {
                {0,1,2},{3,4,5},{6,7,8},
                {0,3,6},{1,4,7},{2,5,8},
                {0,4,8},{2,4,6}
            };

            for (int i = 0; i < 8; i++)
            {
                if (!string.IsNullOrEmpty(Board[winPatterns[i, 0]]) &&
                    Board[winPatterns[i, 0]] == Board[winPatterns[i, 1]] &&
                    Board[winPatterns[i, 1]] == Board[winPatterns[i, 2]])
                {
                    Winner = Board[winPatterns[i, 0]];
                    return true;
                }
            }
            return false;
        }

        public void ResetBoard()
        {
            for (int i = 0; i < 9; i++) Board[i] = "";
            Winner = null;
            CurrentPlayer = "X";
        }
    }
}
using System.ComponentModel.DataAnnotations;

namespace Tic_Tac__Toe_Game_Application.Models
{
    public class PlayerInfoModel
    {
        [Key]
        public string Name { get; set; }

        public int MatchesPlayed { get; set; } = 0;

        public int Wins { get; set; } = 0;

        public int Loses { get; set; } = 0;

        public int Draws { get; set; } = 0;
    }
}

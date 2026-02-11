using Microsoft.EntityFrameworkCore;

namespace Tic_Tac__Toe_Game_Application.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PlayerInfoModel> Players { get; set; } // Table for PlayerInfoModel
    }
}

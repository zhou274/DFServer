using GameServer.Models;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Data;

public class GameDbContext : DbContext
{
    public DbSet<Player> Players { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=game.db");
}

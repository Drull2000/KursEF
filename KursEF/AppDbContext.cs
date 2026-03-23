using KursEF.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<MemberSession> MemberSessions => Set<MemberSession>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=boardgames.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Game
        modelBuilder.Entity<Game>()
            .Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Game>()
            .HasCheckConstraint("CK_Game_Players", "MinPlayers > 0 AND MaxPlayers > 0 AND MinPlayers <= MaxPlayers");

        // One-to-many Game -> Sessions
        modelBuilder.Entity<Session>()
            .HasOne(s => s.Game)
            .WithMany(g => g.Sessions)
            .HasForeignKey(s => s.GameId);

        // Many-to-many через MemberSession
        modelBuilder.Entity<MemberSession>()
            .HasOne(ms => ms.Member)
            .WithMany(m => m.MemberSessions)
            .HasForeignKey(ms => ms.MemberId);

        modelBuilder.Entity<MemberSession>()
            .HasOne(ms => ms.Session)
            .WithMany(s => s.MemberSessions)
            .HasForeignKey(ms => ms.SessionId);
    }
}
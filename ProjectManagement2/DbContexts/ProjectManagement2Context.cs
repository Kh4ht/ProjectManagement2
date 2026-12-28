using Microsoft.EntityFrameworkCore;
using ProjectManagement2.Enums;
using ProjectManagement2.Models;

namespace ProjectManagement2.DbContexts;

public class ProjectManagement2Context(DbContextOptions<ProjectManagement2Context> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Board> Boards { get; set; }
    public DbSet<BoardMember> BoardMembers { get; set; }
    public DbSet<BoardInvitation> BoardInvitations { get; set; }
    public DbSet<BoardList> BoardLists { get; set; }
    public DbSet<Card> Cards { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // TODO: delete all cards when deleting their list.
        // TODO: delete all lists when deleting their board.

        modelBuilder.Entity<User>(e =>
        {
            e.HasData(
                new User
                {
                    Id = 1,
                    IsAdmin = true,
                    Username = "admin",
                    HashedPassword = "$2a$11$gksRyZF7F.jrjD4uS48PGOicUVy1peh2kyueYd5gQWqo6GQrzMHcm",
                    CreatedAt = new DateTime(2026, 12, 28, 0, 13, 50, 441),
                }
            );
            
            e.HasIndex(x => x.Username)
                .IsUnique();
            
            e.HasIndex(x => x.Email)
                .IsUnique()
                .HasFilter("[Email] IS NOT NULL");
        });

        modelBuilder.Entity<Board>(e =>
        {
            e.HasOne(x => x.CreatedBy)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            
            // Unique board name - scoped per creator
            e.HasIndex(x => new {x.CreatedById, x.Name})
                .IsUnique();
        });

        modelBuilder.Entity<BoardMember>(e =>
        {
            // One membership per user per board
            e.HasIndex(x => new { x.BoardId, x.UserId })
                .IsUnique();
            
            // At most one owner per board
            e.HasIndex(x => x.BoardId)
                .IsUnique()
                .HasFilter($"[Role] = {(int)BoardRole.Owner}");
        });

        modelBuilder.Entity<BoardInvitation>(e =>
        {
            // Only ONE pending invitation per user per board
            e.HasIndex(x => new { x.BoardId, x.InvitedUserId })
                .IsUnique()
                .HasFilter($"[Status] = {(int)BoardInvitationStatus.Pending}");
            
            // Fast lookup for the invitee's inbox
            e.HasIndex(x => new { x.InvitedUserId, x.Status });

            // SQL Server rejects two cascade paths from Users
            e.HasOne(x => x.InvitedBy)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BoardList>().HasIndex(x => new { x.BoardId, x.Position });

        modelBuilder.Entity<Card>(e =>
        {
            e.HasIndex(x => new { x.BoardListId, x.Position });
            
            e.HasOne(x => x.CreatedBy)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
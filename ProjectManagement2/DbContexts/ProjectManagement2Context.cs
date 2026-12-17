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
    public DbSet<ListCard> ListCards { get; set; }
    public DbSet<CardAssignee> CardAssignees { get; set; }
    public DbSet<Label> Labels { get; set; }
    public DbSet<CardLabel> CardLabels { get; set; }
    public DbSet<Checklist> Checklists { get; set; }
    public DbSet<ChecklistItem> ChecklistItems { get; set; }
    public DbSet<CardComment> CardComments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(x => x.Username)
                .IsUnique();
            
            e.HasIndex(x => x.Email)
                .IsUnique()
                .HasFilter("[Email] IS NOT NULL");
        });

        modelBuilder.Entity<Board>()
            .HasOne(x => x.CreatedBy)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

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

        modelBuilder.Entity<ListCard>(e =>
        {
            e.HasIndex(x => new { x.BoardListId, x.Position });
            
            e.HasOne(x => x.CreatedBy)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CardAssignee>(e => e.HasKey(x => new { x.CardId, x.UserId }));

        modelBuilder.Entity<CardLabel>(e =>
        {
            e.HasKey(x => new { x.CardId, x.LabelId });
            
            // Board -> Label and Board -> List -> Card would both cascade here
            e.HasOne(x => x.Label)
                .WithMany()
                .OnDelete(DeleteBehavior.ClientCascade);
        });

        modelBuilder.Entity<CardComment>(e =>
        {
            e.HasOne(x => x.Author)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
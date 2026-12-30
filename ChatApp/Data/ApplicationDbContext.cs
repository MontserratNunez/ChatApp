using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using ChatApp.Data.Entities;

namespace ChatApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ChatRoom> ChatRooms {get; set;}
    public DbSet<Invitation> Invitations {get; set;}
    public DbSet<Message> Messages {get; set;}
    public DbSet<RoomMember> RoomMembers {get; set;}
    public DbSet<MessageReaction> MessageReactions { get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}

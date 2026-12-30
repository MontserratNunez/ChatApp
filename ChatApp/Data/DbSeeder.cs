using ChatApp.Data.Entities;
using ChatApp.Data.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Data;

public static class DbSeeder
{
    // Solo para desarrollo: los usuarios de prueba comparten esta contraseña
    private const string TestPassword = "Prueba123!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        var ana = await CreateUserAsync(userManager, "Ana", "ana@test.local");
        var juan = await CreateUserAsync(userManager, "Juan", "juan@test.local");

        var sala = await db.ChatRooms
            .FirstOrDefaultAsync(r => r.Type == RoomType.Public && r.Name == "General");

        if (sala is null)
        {
            sala = new ChatRoom
            {
                Id = Guid.NewGuid(),
                Name = "General",
                Type = RoomType.Public,
                CreatedById = ana.Id,
                CreatedAt = DateTimeOffset.UtcNow
            };

            db.ChatRooms.Add(sala);
        }

        await AddMemberAsync(db, sala.Id, ana.Id, RoomRole.Owner);
        await AddMemberAsync(db, sala.Id, juan.Id, RoomRole.Member);

        // Guarda la sala y los miembros en una sola operacion
        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> userManager, string displayName, string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = displayName,
                CreatedAt = DateTimeOffset.UtcNow
            };

            var result = await userManager.CreateAsync(user, TestPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        return user;
    }

    private static async Task AddMemberAsync(
        ApplicationDbContext db, Guid roomId, string userId, RoomRole role)
    {
        var exists = await db.RoomMembers
            .AnyAsync(m => m.RoomId == roomId && m.UserId == userId);

        if (!exists)
        {
            db.RoomMembers.Add(new RoomMember
            {
                RoomId = roomId,
                UserId = userId,
                Role = role,
                JoinedAt = DateTimeOffset.UtcNow
            });
        }
    }
}

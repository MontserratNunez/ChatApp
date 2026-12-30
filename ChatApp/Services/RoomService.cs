using ChatApp.Client.Contracts.Rooms;
using ChatApp.Data;
using ChatApp.Data.Entities;
using ChatApp.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services;

public class RoomService(ApplicationDbContext db)
{
    // Salas publicas y salas de las que el usuario ya es miembro
    public async Task<List<RoomDto>> GetRoomsAsync(string userId, CancellationToken cancellationToken)
    {
        return await db.ChatRooms
            .AsNoTracking()
            .Where(r => r.Type == RoomType.Public
                || db.RoomMembers.Any(m => m.RoomId == r.Id && m.UserId == userId))
            .OrderBy(r => r.Name)
            .Select(r => new RoomDto(
                r.Id,
                r.Name ?? "",
                r.Type.ToString(),
                db.RoomMembers.Count(m => m.RoomId == r.Id),
                db.RoomMembers.Any(m => m.RoomId == r.Id && m.UserId == userId)))
            .ToListAsync(cancellationToken);
    }

    // Por ahora solo se crean salas publicas; los grupos llegan en la fase 5
    public async Task<RoomDto> CreateAsync(string userId, string name, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var room = new ChatRoom
        {
            Id = Guid.NewGuid(),
            Name = name,
            Type = RoomType.Public,
            CreatedById = userId,
            CreatedAt = now
        };

        db.ChatRooms.Add(room);
        db.RoomMembers.Add(new RoomMember
        {
            RoomId = room.Id,
            UserId = userId,
            Role = RoomRole.Owner,
            JoinedAt = now
        });

        await db.SaveChangesAsync(cancellationToken);

        return new RoomDto(room.Id, name, room.Type.ToString(), MemberCount: 1, IsMember: true);
    }

    // Devuelve false si la sala no existe o no es publica
    public async Task<bool> JoinAsync(string userId, Guid roomId, CancellationToken cancellationToken)
    {
        var isPublic = await db.ChatRooms
            .AnyAsync(r => r.Id == roomId && r.Type == RoomType.Public, cancellationToken);

        if (!isPublic)
        {
            return false;
        }

        var isMember = await db.RoomMembers
            .AnyAsync(m => m.RoomId == roomId && m.UserId == userId, cancellationToken);

        if (!isMember)
        {
            db.RoomMembers.Add(new RoomMember
            {
                RoomId = roomId,
                UserId = userId,
                Role = RoomRole.Member,
                JoinedAt = DateTimeOffset.UtcNow
            });

            await db.SaveChangesAsync(cancellationToken);
        }

        return true;
    }
}

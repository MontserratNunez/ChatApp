using ChatApp.Data.Enums;

namespace ChatApp.Data.Entities;

public class ChatRoom
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public required RoomType Type { get; set; }
    public string? DirectKey { get; set; }
    public required string CreatedById {get; set;}
    public DateTimeOffset CreatedAt {get; set;}
}


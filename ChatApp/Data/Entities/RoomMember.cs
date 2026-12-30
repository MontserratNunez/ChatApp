using ChatApp.Data.Enums;

namespace ChatApp.Data.Entities;

public class RoomMember
{
    public Guid RoomId { get; set; }
    public string UserId { get; set; }
    public RoomRole Role { get; set; }
    public DateTimeOffset JoinedAt {get; set;}
    public long? LastReadMessageId {get; set;}
}


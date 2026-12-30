namespace ChatApp.Client.Contracts.Rooms;

public record RoomDto(Guid Id, string Name, string Type, int MemberCount, bool IsMember);

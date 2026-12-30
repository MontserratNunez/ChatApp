namespace ChatApp.Data.Entities
{
    public class Invitation
    {
        public Guid Id {get; set;}
        public Guid RoomId {get; set;}
        public ChatRoom Room {get; set;}
        public string TokenHash {get; set;}
        public string CreatedById {get; set;}
        public DateTimeOffset ExpiresAt {get; set;}
        public int MaxUses {get; set;}
        public int UsedCount {get; set;}
    }
}
namespace ChatApp.Data.Entities
{
    public class Message
    {
        public long Id {get; set;}
        public Guid RoomId {get; set;}
        public ChatRoom Room {get; set;}
        public string SenderId {get; set;}
        public string Content {get; set;}
        public DateTimeOffset SentAt {get; set;}
        public DateTimeOffset? EditedAt {get; set;}
        public DateTimeOffset? DeletedAt {get; set;}
        public long? ReplyToMessageId {get; set;}
        public Guid ClientMessageId {get; set;}
    }
}
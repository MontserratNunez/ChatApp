namespace ChatApp.Data.Entities
{
    public class MessageReaction
    {
        public long MessageId {get; set;}
        public Message Message {get; set;}
        public string UserId {get; set;}
        public string Emoji {get; set;}
        public DateTimeOffset CreatedAt {get; set;}
    }
}
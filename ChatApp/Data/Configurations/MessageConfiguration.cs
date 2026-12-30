using ChatApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Data.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("Messages");

            builder.HasKey(a => a.Id);

            builder.HasIndex(a => new {a.RoomId, a.Id});

            builder.Property(a => a.Content)
                .HasMaxLength(2000)
                .IsRequired();

            builder.HasIndex(a => new {a.ClientMessageId, a.SenderId})
                .IsUnique();

            builder.Property(a => a.SenderId)
                .IsRequired();

            builder.HasOne(a => a.Room)
                .WithMany()
                .HasForeignKey(a => a.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(a => a.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Message>()
                .WithMany()
                .HasForeignKey(a => a.ReplyToMessageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.SentAt)
                .IsRequired();
        }
    }
}

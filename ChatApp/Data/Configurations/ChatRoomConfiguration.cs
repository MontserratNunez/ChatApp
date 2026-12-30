using ChatApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Data.Configurations
{
    public class ChatRoomConfiguration : IEntityTypeConfiguration<ChatRoom>
    {
        public void Configure(EntityTypeBuilder<ChatRoom> builder)
        {
            builder.ToTable("ChatRooms");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name)
                .HasMaxLength(80);

            builder.Property(a => a.Type)
                .IsRequired();

            builder.Property(a => a.DirectKey)
                .HasMaxLength(100);

            builder.HasIndex(a => a.DirectKey)
                .IsUnique()
                .HasFilter("[DirectKey] IS NOT NULL");

            builder.Property(a => a.CreatedById)
                .IsRequired();

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(a => a.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.CreatedAt)
                .IsRequired();
        }
    }
}

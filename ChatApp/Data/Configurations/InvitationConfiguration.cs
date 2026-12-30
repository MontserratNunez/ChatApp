using ChatApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Data.Configurations
{
    public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
    {
        public void Configure(EntityTypeBuilder<Invitation> builder)
        {
            builder.ToTable("Invitations");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.TokenHash)
                .HasMaxLength(64)   // SHA-256 en hexadecimal
                .IsRequired();

            builder.HasIndex(a => a.TokenHash)
                .IsUnique();

            builder.Property(a => a.CreatedById)
                .IsRequired();

            builder.Property(a => a.ExpiresAt)
                .IsRequired();

            builder.Property(a => a.MaxUses)
                .IsRequired();

            builder.Property(a => a.UsedCount)
                .IsRequired();

            builder.HasOne(a => a.Room)
                .WithMany()
                .HasForeignKey(a => a.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(a => a.CreatedById)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

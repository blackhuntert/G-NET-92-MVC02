using Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Name)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(m => m.Email)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasIndex(m => m.Email)
                   .IsUnique();

            builder.Property(m => m.Phone)
                   .HasMaxLength(11)
                   .IsRequired();

            builder.HasIndex(m => m.Phone)
                   .IsUnique();

            builder.Property(m => m.Gender)
                   .HasMaxLength(10)
                   .IsRequired();

            builder.Property(m => m.JoinDate)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
using Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    public class BorrowingConfiguration : IEntityTypeConfiguration<Borrowing>
    {
        public void Configure(EntityTypeBuilder<Borrowing> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.BorrowDate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(b => b.Status)
                   .HasMaxLength(20)
                   .IsRequired();

            // Relationships
            builder.HasOne(b => b.Member)
                   .WithMany(m => m.Borrowings)
                   .HasForeignKey(b => b.MemberId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Book)
                   .WithMany(bk => bk.Borrowings)
                   .HasForeignKey(b => b.BookId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
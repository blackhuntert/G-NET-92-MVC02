using Library_Management_System.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(b => b.Author)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(b => b.ISBN)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.HasIndex(b => b.ISBN)
                   .IsUnique();

            builder.Property(b => b.Quantity)
                   .IsRequired();

            builder.Property(b => b.AvailableQuantity)
                   .IsRequired();

            builder.Property(b => b.IsActive)
                   .HasDefaultValue(true);

            
            builder.HasOne(b => b.Category)
                   .WithMany(c => c.Books)
                   .HasForeignKey(b => b.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
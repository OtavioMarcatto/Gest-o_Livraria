using System;
using library_services.src.Models;
using Microsoft.EntityFrameworkCore;

namespace library_services.src.Context;

public class BookContext(DbContextOptions<BookContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
    public DbSet<GenderTypes> Genders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("book");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Author).HasMaxLength(150);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");

            entity
                .HasOne(b => b.Gender)
                .WithMany()
                .HasForeignKey(b => b.Gender)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<GenderTypes>(entity =>
        {
            entity.ToTable("gender_types");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Name).IsUnique();
        });
    }
}

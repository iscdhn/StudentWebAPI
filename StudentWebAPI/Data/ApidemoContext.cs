using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StudentWebAPI.Data;

public partial class ApidemoContext : DbContext
{
    public ApidemoContext()
    {
    }

    public ApidemoContext(DbContextOptions<ApidemoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Roll).HasName("pk_roll");

            entity.ToTable("student");

            entity.Property(e => e.Roll)
                .ValueGeneratedNever()
                .HasColumnName("roll");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Gender)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("gender");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

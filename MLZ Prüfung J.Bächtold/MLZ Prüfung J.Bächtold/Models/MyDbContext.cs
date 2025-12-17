using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MLZ_Prüfung_J.Bächtold.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Stundenplan> Stundenplans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=StundenplanDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Stundenplan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Stundenp__3214EC07B24A02FA");

            entity.ToTable("Stundenplan");

            entity.Property(e => e.Klasse).HasMaxLength(20);
            entity.Property(e => e.Lehrer).HasMaxLength(50);
            entity.Property(e => e.Schulzimmer).HasMaxLength(10);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

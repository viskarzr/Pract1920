using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Pract1920.ModelsBD;

public partial class BildingCompContext : DbContext
{
    public BildingCompContext()
    {
    }

    public BildingCompContext(DbContextOptions<BildingCompContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AmountWork> AmountWorks { get; set; }

    public virtual DbSet<Bilding> Bildings { get; set; }

    public virtual DbSet<FinishBilding> FinishBildings { get; set; }

    public virtual DbSet<PricingWork> PricingWorks { get; set; }

    public virtual DbSet<TypeWork> TypeWorks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Lab17-05\\SQLEXPRESS; Database=BildingComp; User=исп-31; Password=1234567890; Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AmountWork>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AmountWork");

            entity.Property(e => e.AmountWork1)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("AmountWork");
        });

        modelBuilder.Entity<Bilding>(entity =>
        {
            entity.HasKey(e => e.IdBild);

            entity.ToTable("Bilding");

            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.DateStart).HasColumnType("datetime");
            entity.Property(e => e.Locality).HasMaxLength(50);
            entity.Property(e => e.NameBild).HasMaxLength(50);
        });

        modelBuilder.Entity<FinishBilding>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FinishBilding");

            entity.Property(e => e.DateFinished).HasColumnType("datetime");
        });

        modelBuilder.Entity<PricingWork>(entity =>
        {
            entity.HasKey(e => e.IdWork);

            entity.ToTable("PricingWork");

            entity.Property(e => e.NameWork).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<TypeWork>(entity =>
        {
            entity.HasKey(e => e.IdType);

            entity.ToTable("TypeWork");

            entity.Property(e => e.NameType).HasMaxLength(100);
            entity.Property(e => e.UnitOf).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

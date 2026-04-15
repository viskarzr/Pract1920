using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Pract1920.ModelsDB;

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

    public virtual DbSet<CityCount> CityCounts { get; set; }

    public virtual DbSet<FinishBilding> FinishBildings { get; set; }

    public virtual DbSet<MaxPriceWork> MaxPriceWorks { get; set; }

    public virtual DbSet<MonthsOfBild> MonthsOfBilds { get; set; }

    public virtual DbSet<OneWorkTypeObjectsWith> OneWorkTypeObjectsWiths { get; set; }

    public virtual DbSet<PricingWork> PricingWorks { get; set; }

    public virtual DbSet<TotalWorkPrice> TotalWorkPrices { get; set; }

    public virtual DbSet<TypeWork> TypeWorks { get; set; }

    public virtual DbSet<WorksQuarter> WorksQuarters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=LAPTOP-8DPHJN5P\\SQLEXPRESS; Database=BildingComp; user=sa; password=1234567890; Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AmountWork>(entity =>
        {
            entity.HasKey(e => e.IdAmount).HasName("PK_AmountWork_1");

            entity.ToTable("AmountWork", tb => tb.HasComment("Объем работ"));

            entity.Property(e => e.AmountWork1)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("AmountWork");

            entity.HasOne(d => d.Bild).WithMany(p => p.AmountWorks)
                .HasForeignKey(d => d.BildId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmountWork_Bilding1");

            entity.HasOne(d => d.Work).WithMany(p => p.AmountWorks)
                .HasForeignKey(d => d.WorkId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmountWork_PricingWork1");
        });

        modelBuilder.Entity<Bilding>(entity =>
        {
            entity.HasKey(e => e.IdBild);

            entity.ToTable("Bilding", tb => tb.HasComment("Строительные объекты"));

            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.DateStart).HasColumnType("datetime");
            entity.Property(e => e.Locality).HasMaxLength(50);
            entity.Property(e => e.NameBild).HasMaxLength(50);
        });

        modelBuilder.Entity<CityCount>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CityCount");

            entity.Property(e => e.Город).HasMaxLength(50);
        });

        modelBuilder.Entity<FinishBilding>(entity =>
        {
            entity.HasKey(e => e.IdFinish);

            entity.ToTable("FinishBilding", tb => tb.HasComment("Окончание работ"));

            entity.HasIndex(e => e.BildId, "IX_FinishBilding").IsUnique();

            entity.Property(e => e.IdFinish)
                .ValueGeneratedNever()
                .HasColumnName("idFinish");
            entity.Property(e => e.DateFinished).HasColumnType("datetime");

            entity.HasOne(d => d.Bild).WithOne(p => p.FinishBilding)
                .HasForeignKey<FinishBilding>(d => d.BildId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FinishBilding_Bilding1");
        });

        modelBuilder.Entity<MaxPriceWork>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("MaxPriceWorks");

            entity.Property(e => e.NameWork).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<MonthsOfBild>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("MonthsOfBild");

            entity.Property(e => e.NameBild).HasMaxLength(50);
        });

        modelBuilder.Entity<OneWorkTypeObjectsWith>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("OneWorkTypeObjectsWith");

            entity.Property(e => e.NameBild).HasMaxLength(50);
            entity.Property(e => e.NameType).HasMaxLength(100);
            entity.Property(e => e.NameWork).HasMaxLength(50);
        });

        modelBuilder.Entity<PricingWork>(entity =>
        {
            entity.HasKey(e => e.IdWork);

            entity.ToTable("PricingWork", tb => tb.HasComment("Расценки"));

            entity.Property(e => e.NameWork).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Type).WithMany(p => p.PricingWorks)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PricingWork_TypeWork");
        });

        modelBuilder.Entity<TotalWorkPrice>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TotalWorkPrice");

            entity.Property(e => e.ВидРаботы)
                .HasMaxLength(100)
                .HasColumnName("Вид работы");
            entity.Property(e => e.ИтоговаяСтоимость)
                .HasColumnType("decimal(38, 4)")
                .HasColumnName("Итоговая Стоимость");
        });

        modelBuilder.Entity<TypeWork>(entity =>
        {
            entity.HasKey(e => e.IdType);

            entity.ToTable("TypeWork", tb => tb.HasComment("Типы работ"));

            entity.Property(e => e.NameType).HasMaxLength(100);
            entity.Property(e => e.UnitOf).HasMaxLength(20);
        });

        modelBuilder.Entity<WorksQuarter>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("WorksQuarter");

            entity.Property(e => e.DateFinished).HasColumnType("datetime");
            entity.Property(e => e.NameBild).HasMaxLength(50);
            entity.Property(e => e.NameWork).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

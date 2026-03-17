using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ToyShop.Model;

namespace ToyShop.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EdIzm> EdIzms { get; set; }

    public virtual DbSet<PynktVidach> PynktVidaches { get; set; }

    public virtual DbSet<RolePol> RolePols { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Zakaz> Zakazs { get; set; }

    public virtual DbSet<ZakazItem> ZakazItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-STORMDR\\SQLEXPRESS;Database=ToyShop;User id=DESKTOP-STORMDR\\ajdar;Trusted_Connection=true; TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EdIzm>(entity =>
        {
            entity.HasKey(e => e.EdIzmer);

            entity.ToTable("EdIzm");

            entity.Property(e => e.EdIzmer)
                .HasMaxLength(5)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PynktVidach>(entity =>
        {
            entity.HasKey(e => e.IdAdress);

            entity.ToTable("PynktVidach");

            entity.Property(e => e.IdAdress).ValueGeneratedNever();
            entity.Property(e => e.Gorod)
                .HasMaxLength(55)
                .IsUnicode(false);
            entity.Property(e => e.Ylisa)
                .HasMaxLength(55)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RolePol>(entity =>
        {
            entity.HasKey(e => e.Role);

            entity.Property(e => e.Role)
                .HasMaxLength(55)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Articul);

            entity.ToTable("Tovar");

            entity.Property(e => e.Articul)
                .HasMaxLength(55)
                .IsUnicode(false);
            entity.Property(e => e.EdIzmer)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.FotoTov)
                .HasMaxLength(55)
                .IsUnicode(false);
            entity.Property(e => e.KetgorTovar)
                .HasMaxLength(55)
                .IsUnicode(false);
            entity.Property(e => e.NaimenTovar)
                .HasMaxLength(155)
                .IsUnicode(false);
            entity.Property(e => e.OpisanieTovar).IsUnicode(false);
            entity.Property(e => e.Postavsik)
                .HasMaxLength(55)
                .IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Proizvoditel)
                .HasMaxLength(55)
                .IsUnicode(false);

            entity.HasOne(d => d.EdIzmerNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.EdIzmer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_EdIzm");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Login);

            entity.ToTable("User");

            entity.Property(e => e.Login)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Fio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(55)
                .IsUnicode(false);

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Role)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_RolePols");
        });

        modelBuilder.Entity<Zakaz>(entity =>
        {
            entity.HasKey(e => e.NomerZakaza);

            entity.ToTable("Zakaz");

            entity.Property(e => e.NomerZakaza).ValueGeneratedNever();
            entity.Property(e => e.LoginKlient)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.AdressNavigation).WithMany(p => p.Zakazs)
                .HasForeignKey(d => d.Adress)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Zakaz_PynktVidach");

            entity.HasOne(d => d.LoginKlientNavigation).WithMany(p => p.Zakazs)
                .HasForeignKey(d => d.LoginKlient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Zakaz_User");
        });

        modelBuilder.Entity<ZakazItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ZakazItem");

            entity.Property(e => e.Articul)
                .HasMaxLength(55)
                .IsUnicode(false);

            entity.HasOne(d => d.ArticulNavigation).WithMany()
                .HasForeignKey(d => d.Articul)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ZakazItem_Tovar");

            entity.HasOne(d => d.IdZakNavigation).WithMany()
                .HasForeignKey(d => d.IdZak)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ZakazItem_Zakaz");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

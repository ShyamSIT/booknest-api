using System;
using System.Collections.Generic;
using BookNest.Domain.Model.DbModel;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Domain.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Users> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=ep-snowy-haze-a8l6hzy7-pooler.eastus2.azure.neon.tech;Database=neondb;Username=neondb_owner;Password=npg_kiA9OGMCU2cI;SSL Mode=VerifyFull;Channel Binding=Require;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Users>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Authprovider)
                .HasMaxLength(250)
                .HasColumnName("authprovider");
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .HasColumnName("email");
            entity.Property(e => e.Emailverificationotp).HasColumnName("emailverificationotp");
            entity.Property(e => e.Emailverificationotpexpiry)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("emailverificationotpexpiry");
            entity.Property(e => e.Isemailverified)
                .HasDefaultValue(false)
                .HasColumnName("isemailverified");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(250)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Passwordresettoken)
                .HasMaxLength(500)
                .HasColumnName("passwordresettoken");
            entity.Property(e => e.Passwordresettokenexpiry)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("passwordresettokenexpiry");
            entity.Property(e => e.Provideruserid)
                .HasMaxLength(250)
                .HasColumnName("provideruserid");
            entity.Property(e => e.Refreshtoken)
                .HasMaxLength(500)
                .HasColumnName("refreshtoken");
            entity.Property(e => e.Refreshtokenexpiry)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("refreshtokenexpiry");
            entity.Property(e => e.Username)
                .HasMaxLength(250)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

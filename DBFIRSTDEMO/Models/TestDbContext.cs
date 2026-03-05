using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DBFIRSTDEMO.Models;

public partial class TestDbContext : DbContext //constructor 
{
    public TestDbContext()
    {
    }

    public TestDbContext(DbContextOptions<TestDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<Staff> Staffs { get; set; }
    public virtual DbSet<StudentMark> StudentMarks { get; set; }
    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public virtual DbSet<Attendance> Attendances { get; set; }
    public virtual DbSet<Country> Countries { get; set; }
    public virtual DbSet<State> States { get; set; }
    public virtual DbSet<City> Cities { get; set; }
    public virtual DbSet<User> Users { get; set; }
   protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Roll)
                  .HasName("PK__Student__DA15U21AF8E5A9");

            entity.ToTable("Student");

            entity.Property(e => e.Roll)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                  .HasMaxLength(50)                
                  .IsUnicode(false);

            entity.Property(e => e.StuGender)
                  .HasMaxLength(50)
                  .IsUnicode(false);

            entity.Property(e => e.DOB)
                  .HasColumnType("date")
                  .IsRequired(false);

            entity.Property(e => e.CountryId)
                  .HasColumnName("CountryId");

            entity.Property(e => e.StateId)
                  .HasColumnName("StateId");

            entity.HasOne(d => d.Country)
                .WithMany()
                .HasForeignKey(d => d.CountryId)
                .IsRequired(false);

            entity.HasOne(d => d.State)//tells the c# how to navigate with the tables
                .WithMany()
                .HasForeignKey(d => d.StateId)
                .IsRequired(false);

            /
            entity.Ignore(e => e.Age);
        });
    


    OnModelCreatingPartial(modelBuilder);
        
        modelBuilder.Entity<Staff>(entity =>
        {
            entity.ToTable("Staff");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Countries");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.ToTable("States");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("Cities");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.ToTable("Attendance");
            entity.HasOne(d => d.Student)
                  .WithMany()
                  .HasForeignKey(d => d.StudentRoll)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Role).HasMaxLength(50);
        });
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;
using HelpDesk.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Data.Context;

public partial class HelpDeskDbContext : DbContext
{
    public HelpDeskDbContext()
    {
    }

    public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<Subdivision> Subdivisions { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<TicketStatusHistory> TicketStatusHistories { get; set; }

    public virtual DbSet<TicketsPriority> TicketsPriorities { get; set; }

    public virtual DbSet<TicketsStatus> TicketsStatuses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=IS_23_2_zayvki;Username=postgres;Password=postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Comments_pkey");

            entity.HasOne(d => d.IdAuthorNavigation).WithMany(p => p.Comments)
                .HasForeignKey(d => d.IdAuthor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Comments_IdAuthor_fkey");

            entity.HasOne(d => d.IdTicketNavigation).WithMany(p => p.Comments)
                .HasForeignKey(d => d.IdTicket)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Comments_IdTicket_fkey");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Employees_pkey");

            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Patronymic).HasMaxLength(50);
            entity.Property(e => e.Surname).HasMaxLength(50);

            entity.HasOne(d => d.IdJobTitleNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.IdJobTitle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Employees_IdJobTitle_fkey");

            entity.HasOne(d => d.IdSubdivisionNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.IdSubdivision)
                .HasConstraintName("Employees_IdSubdivision_fkey");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Equipment_pkey");

            entity.HasIndex(e => e.InventoryNumber, "Equipment_InventoryNumber_key").IsUnique();

            entity.Property(e => e.InventoryNumber).HasMaxLength(50);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.Name).HasMaxLength(150);

            entity.HasOne(d => d.IdSubdivisionNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.IdSubdivision)
                .HasConstraintName("Equipment_IdSubdivision_fkey");
        });

        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("JobTitle_pkey");

            entity.ToTable("JobTitle");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Subdivision>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Subdivision_pkey");

            entity.ToTable("Subdivision");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Tickets_pkey");

            entity.HasIndex(e => e.CreatedAt, "idx_tickets_created_at");

            entity.HasIndex(e => e.IdExecutor, "idx_tickets_executor");

            entity.HasIndex(e => e.IdPriority, "idx_tickets_priority");

            entity.HasIndex(e => e.IdStatus, "idx_tickets_status");

            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Heading).HasMaxLength(200);
            entity.Property(e => e.IdStatus).HasDefaultValue(1);

            entity.HasOne(d => d.IdAuthorNavigation).WithMany(p => p.TicketIdAuthorNavigations)
                .HasForeignKey(d => d.IdAuthor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Tickets_IdAuthor_fkey");

            entity.HasOne(d => d.IdEquipmentNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Tickets_IdEquipment_fkey");

            entity.HasOne(d => d.IdExecutorNavigation).WithMany(p => p.TicketIdExecutorNavigations)
                .HasForeignKey(d => d.IdExecutor)
                .HasConstraintName("Tickets_IdExecutor_fkey");

            entity.HasOne(d => d.IdPriorityNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdPriority)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Tickets_IdPriority_fkey");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Tickets_IdStatus_fkey");
        });

        modelBuilder.Entity<TicketStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("TicketStatusHistory_pkey");

            entity.ToTable("TicketStatusHistory");

            entity.HasOne(d => d.IdChangedByNavigation).WithMany(p => p.TicketStatusHistories)
                .HasForeignKey(d => d.IdChangedBy)
                .HasConstraintName("TicketStatusHistory_IdChangedBy_fkey");

            entity.HasOne(d => d.IdFromStatusNavigation).WithMany(p => p.TicketStatusHistoryIdFromStatusNavigations)
                .HasForeignKey(d => d.IdFromStatus)
                .HasConstraintName("TicketStatusHistory_IdFromStatus_fkey");

            entity.HasOne(d => d.IdTicketNavigation).WithMany(p => p.TicketStatusHistories)
                .HasForeignKey(d => d.IdTicket)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TicketStatusHistory_IdTicket_fkey");

            entity.HasOne(d => d.IdToStatusNavigation).WithMany(p => p.TicketStatusHistoryIdToStatusNavigations)
                .HasForeignKey(d => d.IdToStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TicketStatusHistory_IdToStatus_fkey");
        });

        modelBuilder.Entity<TicketsPriority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("TicketsPriorities_pkey");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TicketsStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("TicketsStatus_pkey");

            entity.ToTable("TicketsStatus");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ITProject.Models;

public partial class ItDbContext : DbContext
{
    public ItDbContext()
    {
    }

    public ItDbContext(DbContextOptions<ItDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<RoleInProject> RoleInProjects { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserInProject> UserInProjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=it_db;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("positions_pkey");

            entity.ToTable("positions");

            entity.HasIndex(e => e.PositionName, "positions_position_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PositionName)
                .HasMaxLength(100)
                .HasColumnName("position_name");
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("priorities_pkey");

            entity.ToTable("priorities");

            entity.HasIndex(e => e.PrioritetName, "priorities_prioritet_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PrioritetName)
                .HasMaxLength(50)
                .HasColumnName("prioritet_name");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_pkey");

            entity.ToTable("projects");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfStart).HasColumnName("date_of_start");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.ProjectName)
                .HasMaxLength(200)
                .HasColumnName("project_name");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("projects_id_user_fkey");
        });

        modelBuilder.Entity<RoleInProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_in_projects_pkey");

            entity.ToTable("role_in_projects");

            entity.HasIndex(e => e.RoleName, "role_in_projects_role_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("statuses_pkey");

            entity.ToTable("statuses");

            entity.HasIndex(e => e.StatusName, "statuses_status_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tasks_pkey");

            entity.ToTable("tasks");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfCreate).HasColumnName("date_of_create");
            entity.Property(e => e.DateOfEnd).HasColumnName("date_of_end");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IdPrioritet).HasColumnName("id_prioritet");
            entity.Property(e => e.IdStatus).HasColumnName("id_status");
            entity.Property(e => e.IdUserInProject).HasColumnName("id_user_in_project");
            entity.Property(e => e.NameTask)
                .HasMaxLength(200)
                .HasColumnName("name_task");

            entity.HasOne(d => d.IdPrioritetNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdPrioritet)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("tasks_id_prioritet_fkey");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("tasks_id_status_fkey");

            entity.HasOne(d => d.IdUserInProjectNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdUserInProject)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("tasks_id_user_in_project_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("full_name");
            entity.Property(e => e.IdPosition).HasColumnName("id_position");
            entity.Property(e => e.Pass)
                .HasMaxLength(100)
                .HasColumnName("pass");

            entity.HasOne(d => d.IdPositionNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdPosition)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_id_position_fkey");
        });

        modelBuilder.Entity<UserInProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_in_projects_pkey");

            entity.ToTable("user_in_projects");

            entity.HasIndex(e => new { e.IdUser, e.IdProject }, "user_in_projects_id_user_id_project_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdProject).HasColumnName("id_project");
            entity.Property(e => e.IdRoleInProject).HasColumnName("id_role_in_project");
            entity.Property(e => e.IdUser).HasColumnName("id_user");

            entity.HasOne(d => d.IdProjectNavigation).WithMany(p => p.UserInProjects)
                .HasForeignKey(d => d.IdProject)
                .HasConstraintName("user_in_projects_id_project_fkey");

            entity.HasOne(d => d.IdRoleInProjectNavigation).WithMany(p => p.UserInProjects)
                .HasForeignKey(d => d.IdRoleInProject)
                .HasConstraintName("user_in_projects_id_role_in_project_fkey");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.UserInProjects)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("user_in_projects_id_user_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

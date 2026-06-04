using Domain.Entities;
using Domain.Entities.Setup;
using Domain.Entities.Syncs;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<CutOff> CutOffs => Set<CutOff>();
        public DbSet<RecordList> RecordLists => Set<RecordList>();
        public DbSet<Record> Records => Set<Record>();
        public DbSet<Deduction> Deductions => Set<Deduction>();
        public DbSet<Sedar> Sedars => Set<Sedar>();
        public DbSet<PendingAccount> PendingAccounts => Set<PendingAccount>();
        public DbSet<History> Histories => Set<History>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Deduction>()
                .HasOne(d => d.Record)
                .WithMany(r => r.Deductions)
                .HasForeignKey(d => d.RecordId)
                .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<RecordList>()
            //    .HasIndex(x => new { x.ConsolidatorId, x.CutOffId })
            //    .IsUnique();

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);
            // -------------------------------------------------------------------
        }
    }
}

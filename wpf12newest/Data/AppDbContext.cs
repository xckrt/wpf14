using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using wpf12newest.Models;

namespace wpf12newest.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<InterestGroup> InterestGroups { get; set; }
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-6NO5SNF\\SQLEXPRESS;Initial Catalog=users;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserInterestGroup>()
            .HasKey(cs => new { cs.UserId, cs.InterestGroupId });

            modelBuilder.Entity<UserInterestGroup>()
            .HasOne(cs => cs.User)
            .WithMany(s => s.UserInterestGroups)
            .HasForeignKey(cs => cs.UserId);
            
            modelBuilder.Entity<UserInterestGroup>()
            .HasOne(cs => cs.InterestGroup)
            .WithMany(c => c.Memberships)
            .HasForeignKey(cs => cs.InterestGroupId);

            modelBuilder.Entity<InterestGroup>()
            .HasIndex(g => g.Title)
            .IsUnique();

            modelBuilder.Entity<User>()
            .HasOne(u => u.UserProfile)
            .WithOne(up => up.User)
            .HasForeignKey<UserProfile>(up => up.UserId)
            .IsRequired(false);
       
            modelBuilder.Entity<Role>()
                .HasMany(g => g.Users)
                .WithOne(t => t.Role)
                .HasForeignKey(t => t.RoleId);

            modelBuilder.Entity<UserProfile>()
                .Property(up => up.AvatarUrl)
                .IsRequired(false);

            modelBuilder.Entity<UserProfile>()
                .Property(up => up.Bio)
                .IsRequired(false);
        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<IdentityUser>(options)
    {
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Pledge> Pledges => Set<Pledge>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Project>()
                .Property(project => project.Status)
                .HasConversion<string>();

            builder.Entity<Project>()
                .HasOne(project => project.Owner)
                .WithMany()
                .HasForeignKey(project => project.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Project>()
                .HasMany(project => project.Pledges)
                .WithOne(pledge => pledge.Project)
                .HasForeignKey(pledge => pledge.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Project>()
                .HasMany(project => project.SkillsNeeded)
                .WithMany(skill => skill.Projects)
                .UsingEntity<Dictionary<string, object>>(
                    "ProjectSkills",
                    right => right.HasOne<Skill>()
                        .WithMany()
                        .HasForeignKey("SkillId")
                        .OnDelete(DeleteBehavior.Restrict),
                    left => left.HasOne<Project>()
                        .WithMany()
                        .HasForeignKey("ProjectId")
                        .OnDelete(DeleteBehavior.Cascade),
                    join =>
                    {
                        join.ToTable("ProjectSkills");
                        join.HasKey("ProjectId", "SkillId");
                    });

            builder.Entity<Skill>()
                .HasIndex(skill => skill.Name)
                .IsUnique();

            builder.Entity<Pledge>()
                .HasOne(pledge => pledge.User)
                .WithMany()
                .HasForeignKey(pledge => pledge.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Pledge>()
                .HasOne(pledge => pledge.Skill)
                .WithMany()
                .HasForeignKey(pledge => pledge.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

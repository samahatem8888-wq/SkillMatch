using Microsoft.EntityFrameworkCore;
using SkillMatch.Domain;

namespace SkillMatch.DataAccess
{
    public class SkillMatchContext : DbContext
    {
        public SkillMatchContext(DbContextOptions<SkillMatchContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Cv> Cvs { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<UserSkill> UserSkills { get; set; }
        public DbSet<CareerPath> CareerPaths { get; set; }
        public DbSet<CareerPathSkill> CareerPathSkills { get; set; }
        public DbSet<Internship> Internships { get; set; }
        public DbSet<InternshipSkill> InternshipSkills { get; set; }
        public DbSet<Roadmap> Roadmaps { get; set; }
        public DbSet<RoadmapStep> RoadmapSteps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users").HasKey(u => u.UserId);
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().Property(u => u.Name).HasMaxLength(80).IsRequired();
            modelBuilder.Entity<User>().Property(u => u.Email).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<User>().Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
            modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

            modelBuilder.Entity<Cv>().ToTable("CVs").HasKey(c => c.CvId);
            modelBuilder.Entity<Cv>().Property(c => c.FileName).HasMaxLength(200).IsRequired();
            modelBuilder.Entity<Cv>().Property(c => c.FileReference).HasMaxLength(260).IsRequired();
            modelBuilder.Entity<Cv>().HasOne(c => c.User).WithMany(u => u.Cvs).HasForeignKey(c => c.UserId);
            modelBuilder.Entity<Cv>().HasIndex(c => c.UserId).IsUnique().HasFilter("[IsCurrent] = 1");

            modelBuilder.Entity<Skill>().ToTable("Skills").HasKey(s => s.SkillId);
            modelBuilder.Entity<Skill>().HasIndex(s => s.SkillName).IsUnique();
            modelBuilder.Entity<Skill>().Property(s => s.SkillName).HasMaxLength(80).IsRequired();
            modelBuilder.Entity<Skill>().Property(s => s.Description).HasMaxLength(300);

            modelBuilder.Entity<UserSkill>().ToTable("UserSkills").HasKey(us => new { us.UserId, us.SkillId });
            modelBuilder.Entity<UserSkill>().Property(us => us.ProficiencyLevel).HasMaxLength(40).IsRequired();
            modelBuilder.Entity<UserSkill>().HasOne(us => us.User).WithMany(u => u.UserSkills).HasForeignKey(us => us.UserId);
            modelBuilder.Entity<UserSkill>().HasOne(us => us.Skill).WithMany().HasForeignKey(us => us.SkillId);

            modelBuilder.Entity<CareerPath>().ToTable("CareerPaths").HasKey(c => c.CareerId);
            modelBuilder.Entity<CareerPath>().Property(c => c.CareerName).HasMaxLength(80).IsRequired();
            modelBuilder.Entity<CareerPath>().Property(c => c.Description).HasMaxLength(400);

            modelBuilder.Entity<CareerPathSkill>().ToTable("CareerPathSkills").HasKey(x => new { x.CareerId, x.SkillId });
            modelBuilder.Entity<CareerPathSkill>().HasOne(x => x.CareerPath).WithMany(c => c.CareerPathSkills).HasForeignKey(x => x.CareerId);
            modelBuilder.Entity<CareerPathSkill>().HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId);

            modelBuilder.Entity<Internship>().ToTable("Internships").HasKey(i => i.InternshipId);
            modelBuilder.Entity<Internship>().Property(i => i.Title).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Internship>().Property(i => i.CompanyName).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Internship>().Property(i => i.Description).HasMaxLength(1000).IsRequired();

            modelBuilder.Entity<InternshipSkill>().ToTable("InternshipSkills").HasKey(x => new { x.InternshipId, x.SkillId });
            modelBuilder.Entity<InternshipSkill>().HasOne(x => x.Internship).WithMany(i => i.InternshipSkills).HasForeignKey(x => x.InternshipId);
            modelBuilder.Entity<InternshipSkill>().HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId);

            modelBuilder.Entity<Roadmap>().ToTable("Roadmaps").HasKey(r => r.RoadmapId);
            modelBuilder.Entity<Roadmap>().HasOne(r => r.User).WithMany(u => u.Roadmaps).HasForeignKey(r => r.UserId);
            modelBuilder.Entity<Roadmap>().HasOne(r => r.CareerPath).WithMany().HasForeignKey(r => r.CareerId);

            modelBuilder.Entity<RoadmapStep>().ToTable("RoadmapSteps").HasKey(s => s.StepId);
            modelBuilder.Entity<RoadmapStep>().Property(s => s.StepTitle).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<RoadmapStep>().Property(s => s.Description).HasMaxLength(400);
            modelBuilder.Entity<RoadmapStep>().HasOne(s => s.Roadmap).WithMany(r => r.Steps).HasForeignKey(s => s.RoadmapId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<RoadmapStep>().HasOne(s => s.Skill).WithMany().HasForeignKey(s => s.SkillId);
            modelBuilder.Entity<RoadmapStep>().HasIndex(s => new { s.RoadmapId, s.StepOrder }).IsUnique();
        }
    }
}

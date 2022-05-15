using Helpers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hanyco.Coop.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AcademicOrientation> AcademicOrientation { get; set; }
        public DbSet<ApplicantAcquaintances> Acquaintance { get; set; }
        public DbSet<ApplicantInfo> ApplicantInfo { get; set; }
        public DbSet<ApplicantStatus> ApplicantStatus { get; set; }
        public DbSet<ApplicationUser> ApplicationUser { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<EducationInfo> EducationInfo { get; set; }
        public DbSet<FamilyInformation> FamilyInformation { get; set; }
        public DbSet<FieldOfStudy> FieldOfStudy { get; set; }
        public DbSet<LanguageSkill> LanguageSkill { get; set; }
        public DbSet<Skills> Skills { get; set; }
        public DbSet<State> State { get; set; }
        public DbSet<WorkExperience> WorkExperience { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("dbo");

            modelBuilder.Entity<ApplicantStatus>().HasData(new ApplicantStatus[]
           {
                new ApplicantStatus
                {
                    Id = 1,
                    Title = "استخدام نشده",
                    IsSystemic = true
                },
                new ApplicantStatus
                {
                    Id = 2,
                    Title = "آرشیو",
                    IsSystemic = true
                },
                new ApplicantStatus
                {
                    Id = 3,
                    Title = "استخدام شده",
                    IsSystemic = true
                }
           });

            modelBuilder.Entity<ApplicantInfo>().HasOne(i => i.City).WithMany(a => a.ApplicantInfos).OnDelete(DeleteBehavior.NoAction);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            if (!builder.IsConfigured)
            {
                builder.UseSqlServer(ConfigurationManager.AppSetting["ConnectionStrings:DefaultConnection"]);
            }

            base.OnConfiguring(builder);
        }
    }
}

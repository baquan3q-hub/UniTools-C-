using UniTools.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace UniTools.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<GpaProfile> GpaProfiles { get; set; }

        public DbSet<PlannedCourse> PlannedCourses { get; set; }

        public DbSet<StudyNote> StudyNotes { get; set; }

        public DbSet<TrainingCriterion> TrainingCriteria { get; set; }

        public DbSet<TrainingSemester> TrainingSemesters { get; set; }
    }
}
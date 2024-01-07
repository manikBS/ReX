using Microsoft.EntityFrameworkCore;

namespace ReXReportBuilder.DatabaseLayer
{
    public class ReportDbContext : DbContext
    {
        protected readonly IConfiguration _configurationValues;
        public ReportDbContext(IConfiguration configuration)
        {
            _configurationValues = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseNpgsql(_configurationValues["databaseConnStr"]);
        }

        public DbSet<ReportDetails> ReportDetails { get; set; }
        public DbSet<Teams> Teams { get; set; }
        public DbSet<User> User{ get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            try
            {
                modelBuilder.Entity<ReportDetails>(entity =>
                {
                    entity.HasOne(rd => rd.User)
                    .WithMany()
                    .HasForeignKey(rd => rd.UserId);
                });

                modelBuilder.Entity<User>(entity =>
                {
                    entity.HasMany(u => u.UserParticipatedTeams)
                    .WithOne()
                    .HasForeignKey("UserId")
                    .HasConstraintName("FK_User_Teams");
                });
                modelBuilder.Entity<Teams>(entity =>
                {
                    entity.HasKey(t => t.TeamsId);

                    entity.HasMany(t => t.Users)
                    .WithOne()
                    .HasForeignKey("TeamsId")
                    .HasConstraintName("FK_Teams_User");
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

    }
}

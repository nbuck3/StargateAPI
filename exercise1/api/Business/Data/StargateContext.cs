using Microsoft.EntityFrameworkCore;
using System.Data;

namespace StargateAPI.Business.Data
{
    public class StargateContext : DbContext
    {
        public IDbConnection Connection => Database.GetDbConnection();
        public DbSet<Person> People { get; set; }
        public DbSet<AstronautDetail> AstronautDetails { get; set; }
        public DbSet<AstronautDuty> AstronautDuties { get; set; }
        public DbSet<Log> Log { get; set; }

        public StargateContext(DbContextOptions<StargateContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StargateContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public async Task SeedDataAsync()
        {
            if (!People.Any())
            {
                People.AddRange(
                    new Person { Id = 1, Name = "John Doe" },
                    new Person { Id = 2, Name = "Jane Doe" }
                );
                await SaveChangesAsync();
            }

            if (!AstronautDetails.Any())
            {
                AstronautDetails.Add(
                    new AstronautDetail
                    {
                        Id = 1,
                        PersonId = 1,
                        CurrentRank = "1LT",
                        CurrentDutyTitle = "Commander",
                        CareerStartDate = DateTime.Now
                    }
                );
                await SaveChangesAsync();
            }

            if (!AstronautDuties.Any())
            {
                AstronautDuties.Add(
                    new AstronautDuty
                    {
                        Id = 1,
                        PersonId = 1,
                        DutyStartDate = DateTime.Now,
                        DutyTitle = "Commander",
                        Rank = "1LT"
                    }
                );
                await SaveChangesAsync();
            }
        }
    }
}

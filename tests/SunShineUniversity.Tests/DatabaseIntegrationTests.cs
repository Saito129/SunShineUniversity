using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using SunShineUniversity.Domain.Entities;
using SunShineUniversity.Infrastructure.Data;

namespace SunShineUniversity.Tests
{
    /// <summary>
    /// Integration tests verifying EF Core 10 database connection,
    /// relational table structures, and entity queries against LocalDB.
    /// </summary>
    public class DatabaseIntegrationTests
    {
        private const string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=SunShineUniversityDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

        private ApplicationDbContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new ApplicationDbContext(optionsBuilder.Options);
        }

        [Fact]
        public async Task Database_CanConnect_AndQueryCoreEntities()
        {
            using var context = CreateDbContext();

            // Act & Assert connection
            bool canConnect = await context.Database.CanConnectAsync();
            Assert.True(canConnect, "SQL Server LocalDB instance 'MSSQLLocalDB' must be reachable.");

            // Verify core tables exist and are queryable
            var departments = await context.Departments.ToListAsync();
            Assert.NotNull(departments);

            var programmes = await context.Programmes.ToListAsync();
            Assert.NotNull(programmes);

            var courses = await context.Courses.ToListAsync();
            Assert.NotNull(courses);

            var offerings = await context.CourseOfferings.ToListAsync();
            Assert.NotNull(offerings);

            var persons = await context.Persons.ToListAsync();
            Assert.NotNull(persons);
        }
    }
}

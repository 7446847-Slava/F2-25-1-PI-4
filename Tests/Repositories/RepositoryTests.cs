using System.Linq;
using System.Threading.Tasks;
using DAL;
using DAL.Entities;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tests.Repositories
{
    public class RepositoryTests
    {
        private ElectronicScheduleDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ElectronicScheduleDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            return new ElectronicScheduleDbContext(options);
        }

        [Fact]
        public async Task AddAsync_ShouldAddEntityToDatabase()
        {
            using var context = GetInMemoryDbContext();
            var repository = new Repository<Group>(context);
            var newGroup = new Group { Id = 1, Name = "Test Group" };

            await repository.AddAsync(newGroup);
            await context.SaveChangesAsync();

            var groupInDb = await context.Groups.FirstOrDefaultAsync(g => g.Id == 1);
            Assert.NotNull(groupInDb);
            Assert.Equal("Test Group", groupInDb.Name);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllEntities()
        {
            using var context = GetInMemoryDbContext();
            
            await context.Groups.AddRangeAsync(
                new Group { Id = 1, Name = "Group A" },
                new Group { Id = 2, Name = "Group B" }
            );
            await context.SaveChangesAsync();

            var repository = new Repository<Group>(context);

            var result = await repository.GetAllAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectEntity()
        {
            using var context = GetInMemoryDbContext();
            await context.Groups.AddAsync(new Group { Id = 10, Name = "Target Group" });
            await context.SaveChangesAsync();

            var repository = new Repository<Group>(context);

            var result = await repository.GetByIdAsync(10);

            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
            Assert.Equal("Target Group", result.Name);
        }

        [Fact]
        public void Delete_ShouldRemoveEntityFromDatabase()
        {
            using var context = GetInMemoryDbContext();
            var groupToDelete = new Group { Id = 5, Name = "Delete Me" };
            
            context.Groups.Add(groupToDelete);
            context.SaveChanges();

            var repository = new Repository<Group>(context);

            repository.Delete(groupToDelete);
            context.SaveChanges();

            var deletedGroup = context.Groups.FirstOrDefault(g => g.Id == 5);
            Assert.Null(deletedGroup);
        }
    }
}
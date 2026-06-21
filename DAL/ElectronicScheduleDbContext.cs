using Microsoft.EntityFrameworkCore;
using DAL.Entities;

namespace DAL
{
    public class ElectronicScheduleDbContext : DbContext
    {
        public ElectronicScheduleDbContext(DbContextOptions<ElectronicScheduleDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Auditorium> Auditoriums { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Discipline> Disciplines { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<ScheduleItem> ScheduleItems { get; set; }

    }
}
using Castle.Core.Resource;
using Microsoft.EntityFrameworkCore;
using WH.Models;

namespace WH.API.Context
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
        public DbSet<Location> Locations { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<Setting> Settings { get; set; } = null!;
        public DbSet<AccessToken> AccessTokens { get; set; } = null!;
        //public DbSet<Area> Areas { get; set; } = null!;
        public DbSet<Warehouse> Warehouses { get; set; } = null!;
        public DbSet<Unit>Units { get; set; } = null!;
        public DbSet<Status>Statuses { get; set; } = null!;
        public DbSet<Employee>Employees { get; set; } = null!;
        public DbSet<Receive> Receives { get; set; } = null!;
        public DbSet<Issue> Issues { get; set; } = null!;
        public DbSet<Stock> Stocks { get; set; } = null!;
        public DbSet<WoControll> WoControls { get; set; }


    }
}

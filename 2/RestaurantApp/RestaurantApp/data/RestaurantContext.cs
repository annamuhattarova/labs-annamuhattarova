using Microsoft.EntityFrameworkCore;

namespace RestaurantApp.data
{
    public class RestaurantContext : DbContext
    {
        private const string ConnectionString = "Data Source=restaurant.db";

        public DbSet<Bludo> Bluda { get; set; }
        public DbSet<Sotrudnik> Sotrudniki { get; set; }
        public DbSet<Zakaz> Zakazy { get; set; }
        public DbSet<SostavZakaza> SostavZakaza { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite(ConnectionString);
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using PRISM.Models;

namespace PRISM.Models
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Users> users { get; set; } = null!;
        public DbSet<Subscriptions> subscriptions { get; set; } = null!;
        public DbSet<Services> services { get; set; } = null!;

        public ApplicationContext()
        {
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {//Dsn=PostgreSQL35W;database=Prismdb;server=89.169.53.247;port=5433;uid=postgres;sslmode=disable;readonly=0;protocol=7.4;
            optionsBuilder.UseNpgsql("Host=89.169.53.247;Port=5433;Database=Prismdb;Username=postgres;Password=q20081004Iq&");
        }
    }
}

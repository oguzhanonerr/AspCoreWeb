using AspCore.Models;
using Microsoft.EntityFrameworkCore;
namespace AspCore.Context
{
    public class WebContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-DAR0U3V\\SQLEXPRESS;database=AspCoreKabak;Integrated Security=True;TrustServerCertificate=True");
        }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Info> Infos { get; set; }
        public DbSet<Services> Services { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Maps> Maps { get; set; }
    }
}

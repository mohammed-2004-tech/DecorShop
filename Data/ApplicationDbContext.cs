using DecorShop.Models;
using Microsoft.EntityFrameworkCore;

namespace DecorShop.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<PhotoAlbum> PhotoAlbum { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<OurClients> OurClients { get; set; }
        public DbSet<OurWorks> OurWorks { get; set; }
        public DbSet<ContactUsDes> ContactUsDes { get; set; }
        public DbSet<Subscriber> Subscriber { get; set; }
        public DbSet<NumbersSuction> NumbersSuction { get; set; }

    }
}

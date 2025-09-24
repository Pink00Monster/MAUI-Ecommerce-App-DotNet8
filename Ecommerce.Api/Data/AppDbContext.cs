using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using Ecommerce.Library.Models;

namespace Ecommerce.Api.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<Product> Products { get; set; }

    }
}

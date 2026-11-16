using ECommerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ECommerce.Data
{
    // Mock Database
    public class AppDataContext: DbContext
    {
        public AppDataContext(
            DbContextOptions<AppDataContext> 
            options)
           : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}

using ECommerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ECommerce.Data
{
    // Veri tabanını, tabloları, tablolar arasındaki ilişkileri
    // Eklediğimiz, yönettiğimiz çok önemli bir class
    public class AppDataContext: DbContext
    {
        public AppDataContext(
            DbContextOptions<AppDataContext> 
            options)
           : base(options)
        {
        }

        // DB set ile yazdığımız her şey bir tablodur.
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
    }
}

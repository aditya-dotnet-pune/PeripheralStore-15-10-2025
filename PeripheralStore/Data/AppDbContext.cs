using Microsoft.EntityFrameworkCore;
using PeripheralStore.Models;
using System.Collections.Generic;

namespace PeripheralStore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Peripheral> Peripherals { get; set; }
    }
}

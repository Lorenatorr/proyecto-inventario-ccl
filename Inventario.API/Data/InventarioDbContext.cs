using Microsoft.EntityFrameworkCore;
using Inventario.API.Models;

namespace Inventario.API.Data
{
    public class InventarioDbContext : DbContext
    {
        public InventarioDbContext(DbContextOptions<InventarioDbContext> options) : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}

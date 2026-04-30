using Microsoft.EntityFrameworkCore;
using WebParcial.Models;

namespace WebParcial.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Libreria> Librerias => Set<Libreria>();
        public DbSet<Libro> Libros => Set<Libro>();
    }
}

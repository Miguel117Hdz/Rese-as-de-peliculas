using Microsoft.EntityFrameworkCore;
using Resenas.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Resenas.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Resena> Resenas { get; set; }
        public DbSet<Reporte> Reportes { get; set; }
        public DbSet<Test> Tests { get; set; }
    }
}

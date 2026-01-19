using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PropiedadesBlazorServer.Modelos;

namespace PropiedadesBlazorServer.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        //Agrgar modelos
        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Propiedad> Propiedad { get; set; }
        public DbSet<ImagenPropiedad> ImagenPropiedad { get; set; }
    }

}

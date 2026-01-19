using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PropiedadesBlazorServer.Components.Account.Pages.Manage;
using PropiedadesBlazorServer.Data;

namespace PropiedadesBlazorServer.Servicios
{
    public class BdInicializar : IBdInicializador
    {
        private readonly ApplicationDbContext _bd;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public BdInicializar(ApplicationDbContext bd, 
            UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager)
        {
            _bd = bd;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public void Inicializar()
        {
            try
            {
                if(_bd.Database.GetPendingMigrations().Count() > 0)
                {
                    _bd.Database.Migrate();
                }
            }
            catch (Exception)
            {

                
            }

            if (_bd.Roles.Any(x => x.Name == Configuraciones.Rol_Administrador)) return;

            _roleManager.CreateAsync(new IdentityRole(Configuraciones.Rol_Administrador)).GetAwaiter().GetResult();
            _roleManager.CreateAsync(new IdentityRole(Configuraciones.Rol_Publicador)).GetAwaiter().GetResult();

            _userManager.CreateAsync(new ApplicationUser
            {
                UserName = "Administrador@gmail.com",
                Email = "Administrador@gmail.com",
                EmailConfirmed = true,

            }, "Admin123*").GetAwaiter().GetResult();

            ApplicationUser user = _bd.Users.FirstOrDefault(u => u.Email == "Administrador@gmail.com");
            _userManager.AddToRoleAsync(user, Configuraciones.Rol_Administrador).GetAwaiter().GetResult();
        }
    }
}

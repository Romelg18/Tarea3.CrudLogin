using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Tarea3.CrudLogin.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Entidad de ejemplo para el CRUD
        public DbSet<Pet> Pets => Set<Pet>();
    }

    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Breed { get; set; } = "";
        public int Age { get; set; }
    }
}

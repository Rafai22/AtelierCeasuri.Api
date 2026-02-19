using AtelierCeasuri.Api.Modele;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AtelierCeasuri.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clienti { get; set; }
        public DbSet<Ceas> Ceasuri { get; set; }
        public DbSet<Angajat> Angajati { get; set; }
        public DbSet<Reparatie> Reparatii { get; set; }
        public DbSet<Operatie> Operatii { get; set; }
    }
}

// Data/ApplicationDbContext.cs
using FL.PRACTIPAGO.Api.services;
using Microsoft.EntityFrameworkCore;
using static FL.PRACTIPAGO.Api.Repositories.PagoRepository;

namespace FL.PRACTIPAGO.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // DbSets para los resultados de los SPs
        public DbSet<ClienteResult> ClienteResults { get; set; }
        public DbSet<ContratoResult> ContratoResults { get; set; }
        public DbSet<LoginResult> LoginResults { get; set; }
        //public DbSet<CuotaResult> CuotaResults { get; set; }
        //public DbSet<ReciboCabeceraResult> ReciboCabeceraResults { get; set; }
        //public DbSet<ReciboDetalleResult> ReciboDetalleResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar que estas entidades no tienen tabla
            modelBuilder.Entity<ClienteResult>().HasNoKey();
            modelBuilder.Entity<ContratoResult>().HasNoKey();
            modelBuilder.Entity<LoginResult>().HasNoKey();
            /*modelBuilder.Entity<CuotaResult>().HasNoKey();
            modelBuilder.Entity<ReciboCabeceraResult>().HasNoKey();
            modelBuilder.Entity<ReciboDetalleResult>().HasNoKey();
            */
            base.OnModelCreating(modelBuilder);
        }
    }
}





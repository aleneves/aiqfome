using aiqfome.Domain.Models;
using aiqfome.Infra.Maps;
using Microsoft.EntityFrameworkCore;

namespace aiqfome.Infra.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
    

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ClienteMap());
        }
    }
}

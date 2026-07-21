using System.Data.Entity;
using CadInvierno.Models;

namespace CadInvierno
{
    public class InviernoContext : DbContext
    {
        public InviernoContext() : base("name=InviernoEntities")
        {
            Database.SetInitializer<InviernoContext>(null);
        }

        public DbSet<Canal> Canal { get; set; }
        public DbSet<Programa> Programa { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Canal>().ToTable("Canal");
            modelBuilder.Entity<Programa>().ToTable("Programa");

            modelBuilder.Entity<Canal>()
                .HasMany(c => c.Programas)
                .WithRequired(p => p.Canal)
                .HasForeignKey(p => p.idCanal)
                .WillCascadeOnDelete(false);
        }
    }
}

using L3_WMS_Models;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.DBContext
{
    
   
        public class L3_WMSDBContext : DbContext
        {
            public L3_WMSDBContext(DbContextOptions<L3_WMSDBContext> options) : base(options)
            {
            }

            // Tabla Users
            public DbSet<Usuario> Usuarios { get; set; }
            public DbSet<Area> Areas { get; set; }
            public DbSet<Rol> Roles { get; set; }
            public DbSet<Compania> Companias { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                //base.OnModelCreating(modelBuilder);

                //// Configuración de la tabla User
                //modelBuilder.Entity<Usuario>(entity =>
                //{
                //    entity.ToTable("Usuarios");
                                      

                //    // Relaciones con subcatálogos
                //    entity.HasOne(u => u.Area);
                //    entity.HasOne(u => u.Rol);
                //    entity.HasOne(u => u.Compania);
                //});

                //// Configuración de subcatálogos
                //modelBuilder.Entity<Area>(entity =>
                //{
                   
                //    entity.HasKey(a => a.Id);
                //    entity.Property(a => a.Nombre).IsRequired().HasMaxLength(100);
                //});

                //modelBuilder.Entity<Rol>(entity =>
                //{
                //    entity.HasKey(r => r.Id);
                //    entity.Property(r => r.Nombre).IsRequired().HasMaxLength(100);
                //});

                //modelBuilder.Entity<Compania>(entity =>
                //{
                //    entity.HasKey(c => c.Id);
                //    entity.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
                //});
            }
        }
   
}

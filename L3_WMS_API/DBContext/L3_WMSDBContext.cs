using L3_WMS_Models;
using L3_WMS_Models.PasswordManagement;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.DBContext
{
    public class L3_WMSDBContext : DbContext
    {

        // All Table References go here:

        // Tabla Users
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Compania> Compania { get; set; } = default!;

        // Role Related Tables
        public DbSet<Role> Roles { get; set; }
        public DbSet<Privilege> Privileges { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        public L3_WMSDBContext(DbContextOptions<L3_WMSDBContext> options) : base(options)
        {
        }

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

            ////A Role can have many AccessModules
            //modelBuilder.Entity<Role>()
            //    .HasMany(r => r.AccessModules)
            //    .WithOne(am => am.Role)
            //    .HasForeignKey(am => am.RoleId);



            // Muchos a Muchos entre roles y privilegios V1
            //modelBuilder.Entity<RolePrivilege>()
            //    .HasOne(rp => rp.Role)
            //    .WithMany(r => r.RolePrivileges)
            //    .HasForeignKey(rp => rp.RoleId);

            //modelBuilder.Entity<RolePrivilege>()
            //    .HasOne(rp => rp.Privilege)
            //    .WithMany(p => p.RolePrivileges)
            //    .HasForeignKey(rp => rp.PrivilegeId);

            //modelBuilder.Entity<Role>()
            //    .HasMany(r => r.RolePrivileges)
            //    .WithOne(r => r.Role)
            //    .HasForeignKey(r => r.RoleId)
            //    .IsRequired();

            modelBuilder.Entity<Role>()
                .HasMany(r => r.Privileges)
                .WithMany(p => p.Roles);


            modelBuilder.Entity<Usuario>()
            .Property(e => e.Creado)
            .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<PasswordResetToken>()
                .HasNoKey();
        }
       
    }
   
}

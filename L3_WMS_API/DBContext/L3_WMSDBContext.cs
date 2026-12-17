using L3_WMS_Models;
using L3_WMS_Models.Notifications;
using L3_WMS_Models.PasswordManagement;
using L3_WMS_Models.WorkFlowManagement;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Drawing;
using System.Reflection.Emit;
using System.Security.Cryptography.Xml;

namespace L3_WMS_API.DBContext
{
    public class L3_WMSDBContext : DbContext
    {

        // All Table References go here:

        // Tabla Users
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Compania> Compania { get; set; } = default!;
        public DbSet<Almacen> Almacenes { get; set; } = default!;

        public DbSet<Transportista> Transportistas { get; set; } = default!;
        public DbSet<Operador> Operadores { get; set; } = default!;
        public DbSet<Vehiculo> Vehiculos { get; set; } = default!;
        public DbSet<Folio> Folios { get; set; } = default!;
        // Role Related Tables
        public DbSet<Role> Roles { get; set; }
        public DbSet<Privilege> Privileges { get; set; }
        // Productos y esquema Propertiable
        public DbSet<Producto> Productos { get; set; } = default!;
        public DbSet<Clasificacion> Clasificaciones { get; set; } = default!;
        public DbSet<PropiedadInfo> PropiedadesInfo { get; set; } = default!;
        // ItemEstado table
        public DbSet<ItemEstado> ItemEstados { get; set; } = default!;

        // Embalaje table
        public DbSet<Embalaje> Embalajes { get; set; } = default!;

        public DbSet<InventarioItem> InventarioItems { get; set; } = default!;
        public DbSet<InventoryItemTransaction> InventoryItemTransactions { get; set; } = default!;
        public DbSet<InventoryBatchFile> InventoryBatchFiles { get; set; } = default!;


        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<NotificationTokenSession> NotificationTokenSessions { get; set; }
        public DbSet<Tarja> Tarjas { get; set; } = default!;
        public DbSet<UploadedFile> UploadedFiles { get; set; }
        public DbSet<Embarque> Embarques { get; set; } = default!;
        public DbSet<Identificador> Identificadores { get; set; } = default!;
        public DbSet<TarjaTipoOperacion> TarjaTipoOperaciones { get; set; } = default!;
        public DbSet<TarjaComments> TarjaComments { get; set; } = default!;
        public DbSet<Espacio> Espacios { get; set; } = default!;
        public DbSet<Settings> Settings { get; set; } = default!;

        public L3_WMSDBContext(DbContextOptions<L3_WMSDBContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);

         
            modelBuilder.Entity<Role>()
                .HasMany(r => r.Privileges)
                .WithOne()
                .HasForeignKey(p => p.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

         
            modelBuilder.Entity<Usuario>()
            .Property(e => e.Creado)
            .HasDefaultValueSql("GETDATE()");



            modelBuilder.Entity<Producto>()
              .HasMany(p => p.Propiedades)
              .WithOne(pi => (Producto)pi.Entity)
              .HasForeignKey(pi => pi.EntityId);


            modelBuilder.Entity<Producto>()
              .HasMany(p => p.Valores)
              .WithOne(pi => (Producto)pi.Entity)
              .HasForeignKey(pi => pi.EntityId);


            modelBuilder.Entity<Producto>()
           .HasMany(p => p.Clasificaciones)
           .WithMany(pi => pi.Productos);


            modelBuilder.Entity<Almacen>()
                .HasOne(c => c.Compania)
             ;

            modelBuilder.Entity<Espacio>()
                .HasIndex(e => new { e.BahiaNumero, e.RackNumero });

            modelBuilder.Entity<Localizacion>()
                .HasOne(l => l.Espacio)
                .WithMany()
                .HasForeignKey(l => l.EspacioId)
                .IsRequired(false);

            modelBuilder.Entity<InventarioItem>()
                .HasOne(ci => ci.Identificador)
                .WithOne(i => i.InventoryItem)
                .HasForeignKey<InventarioItem>(ci => ci.IdentificadorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<InventarioItem>()
                .HasOne(ci => ci.Espacio)
                .WithMany()
                .HasForeignKey(ci => ci.EspacioId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InventarioItem>()
                .HasOne<Estancia>(i => i.Estancia)
                .WithOne(e => e.InventoryItem)
                .HasForeignKey<Estancia>(e => e.InventoryId)
                .IsRequired();

            modelBuilder.Entity<InventarioItem>()
             .HasOne<Compania>(i => i.Compania);


            //modelBuilder.Entity<InventarioItem>()
            //    .HasOne(i => i.Clasificacion)
            //    .WithMany()
            //    .HasForeignKey(i => i.ClasificacionId)
            //    .IsRequired(false)
            //    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Estancia>()
                .HasOne<ItemEstado>(i => i.Estado);






            modelBuilder.Entity<Identificador>()
                .HasOne<Embalaje>(i => i.Embalaje);



            modelBuilder.Entity<Estancia>()
            .Property(e => e.Tiempo)
            .HasComputedColumnSql("DATEDIFF(day, [FechaIngreso], [FechaEgreso])", stored: false);




            modelBuilder.Entity<Transportista>()
    .HasMany(t => t.Operadores)
    .WithOne(o => o.Transportista)
    .HasForeignKey(o => o.TransportistaId);


            modelBuilder.Entity<Transportista>()
    .HasMany(t => t.Vehiculos)
    .WithOne(v => v.Transportista)
    .HasForeignKey(v => v.TransportistaId)
 ;



            modelBuilder.Entity<NotificationTokenSession>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId);

            // Tarja relationships
            modelBuilder.Entity<Tarja>()
                .HasOne(t => t.Transportista)
                .WithMany()
                .HasForeignKey(t => t.TransportistaId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tarja>()
                .HasOne(t => t.Producto)
                .WithMany()
                .HasForeignKey(t => t.ProductoId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tarja>()
                .HasOne(t => t.Clasificacion)
                .WithMany()
                .HasForeignKey(t => t.ClasificacionId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tarja>()
                .HasOne(t => t.TarjaTipoOperacion)
                .WithMany()
                .HasForeignKey(t => t.TarjaTipoOperacionId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tarja>()
                .Property(t => t.Creada)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<TarjaComments>()
                .HasOne(c => c.Tarja)
                .WithMany(t => t.Comentarios)
                .HasForeignKey(c => c.TarjaId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TarjaComments>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tarja>()                    
                .HasMany(t => t.StageAudits)            
                .WithOne()
                .HasForeignKey(sa => sa.EnitityKey)
                .OnDelete(DeleteBehavior.Cascade);

           

            modelBuilder.Entity<UploadedFile>()
                .HasOne(t => t.Tarja)
                .WithMany(f => f.Documentos)
                .HasForeignKey(t => t.TarjaId)
                .IsRequired();


            //modelBuilder.Entity<Tarja>()
            //   .HasMany(t=>t.Embarques)
            //    .WithOne(e=>(Tarja)e.Parent!)
            //    .HasForeignKey(e=>e.ParentId)
            //    .OnDelete(DeleteBehavior.Cascade);






            //modelBuilder.Entity<Embarque>()
            //    .HasMany(c => c.CargoItems)
            //    .WithOne(c => c.Embarque)
            //    .HasForeignKey(e => e.EmbarqueId)
            //    .OnDelete(DeleteBehavior.Cascade);


            //modelBuilder.Entity<CargoItem>()
            //    .HasOne(ci=> ci.Identificador)
            //    .WithOne(i=>(CargoItem)i.Parent!)
            //    .OnDelete(DeleteBehavior.Cascade);


            //modelBuilder.Entity<CargoItem>()
            //    .HasOne(ci => ci.Localizacion)
            //    .WithOne(i => (CargoItem)i.Parent!)
            //    .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<CargoItem>()
                .HasOne(ci => ci.Estado)
                .WithMany()
                .HasForeignKey(ci => ci.EstadoId)
                .IsRequired();

            modelBuilder.Entity<CargoItem>()
                .HasOne(ci => ci.InventoryItemTransaction)
                .WithMany()
                .HasForeignKey(ci => ci.InventoryItemTransactionId)
                .OnDelete(DeleteBehavior.NoAction);
                


        }
    }
}

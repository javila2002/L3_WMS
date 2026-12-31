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
        public DbSet<InventarioItemTransaction> InventoryItemTransactions { get; set; } = default!;
        public DbSet<InventoryBatchFile> InventoryBatchFiles { get; set; } = default!;


        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<NotificationTokenSession> NotificationTokenSessions { get; set; }
        public DbSet<Tarja> Tarjas { get; set; } = default!;
        public DbSet<UploadedFile> UploadedFiles { get; set; }
        public DbSet<Embarque> Embarques { get; set; } = default!;
        public DbSet<Identificador> Identificadores { get; set; } = default!;
        public DbSet<TarjaTipoOperacion> TarjaTipoOperaciones { get; set; } = default!;
        public DbSet<TarjaComments> TarjaComments { get; set; } = default!;
        public DbSet<TarjaSolicitud> TarjaSolicitudes { get; set; } = default!;
        public DbSet<TarjaSolicitudEmbarque> TarjaSolicitudEmbarques { get; set; } = default!;
        public DbSet<Espacio> Espacios { get; set; } = default!;
        public DbSet<Lote> Lotes { get; set; } = default!;
        public DbSet<DeliveryContext> DeliveryContexts { get; set; } = default!;
        public DbSet<Settings> Settings { get; set; } = default!;

        public DbSet<DeliveryContextInventarioItem> DeliveryContextInventarioItems { get; set; } = default!;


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

            modelBuilder.Entity<Identificador>()
                .HasOne(i => i.InventarioItem)
                .WithMany()
                .HasForeignKey(i => i.InventarioItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Almacen>()
                .HasMany(a => a.Espacios)
                .WithOne(e => e.Almacen)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tarja>()
                .HasMany(t => t.Deliverables)
                .WithOne(d => d.Tarja)
                .HasForeignKey(d => d.TarjaId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DeliveryContext>()
                .HasOne(d => d.Embarque)
                .WithMany()
                .HasForeignKey(d => d.EmbarqueId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DeliveryContext>()
                .HasMany(d => d.LoteList)
                .WithOne(l => l.DeliveryContext)
                .HasForeignKey(l => l.DeliveryContextId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DeliveryContextLote>()
                .HasOne(l => l.Lote)
                .WithMany()
                .HasForeignKey(l => l.LoteId)
                .IsRequired(false);

            modelBuilder.Entity<DeliveryContextLote>()
                .HasMany(l => l.DeliveryContextInventarioItems)
                .WithOne(i => i.DeliveryContextLote)
                .HasForeignKey(i => i.DeliveryContextLoteId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DeliveryContextInventarioItem>()
                .HasOne(i => i.InventarioItem)
                .WithMany()
                .HasForeignKey(i => i.InventarioItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InventarioItem>()
                .HasOne(ci => ci.Localizacion)
                .WithOne()
                .HasForeignKey<InventarioItem>(ci => ci.LocalizacionId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Tarja>()
                .HasMany(t => t.Deliverables)
                .WithOne(d => d.Tarja)
                .HasForeignKey(d => d.TarjaId)
                .OnDelete(DeleteBehavior.Cascade);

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

            modelBuilder.Entity<InventarioItem>()
                .HasOne(i => i.CargoItem).WithMany().HasForeignKey(i => i.CargoItemId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InventarioItem>()
                .HasOne(i => i.Tarja).WithMany().HasForeignKey(i => i.TarjaId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Identificador>()
                .HasOne(i => i.Embarque).WithMany().HasForeignKey(i => i.EmbarqueId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Identificador>()
                .HasOne(i => i.Lote).WithMany().HasForeignKey(i => i.LoteId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Lote>()
                .HasOne(l => l.Embarque).WithMany(e => e.Lotes).HasForeignKey(l => l.EmbarqueId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CargoItem>()
                .HasOne(c => c.Lote).WithMany(l => l.CargoItems).HasForeignKey(c => c.LoteId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Estancia>()
            .Property(e => e.Tiempo)
            .HasComputedColumnSql("DATEDIFF(day, [FechaIngreso], [FechaEgreso])", stored: false);

            modelBuilder.Entity<InventarioItem>()
                .HasMany(i => i.Transacciones).WithOne(t => t.InventarioItem).HasForeignKey(t => t.InventarioItemId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);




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

            modelBuilder.Entity<TarjaSolicitud>().HasOne(s => s.Clasificacion).WithMany().HasForeignKey(s => s.ClasificacionId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TarjaSolicitud>().HasOne(s => s.Producto).WithMany().HasForeignKey(s => s.ProductoId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TarjaSolicitud>().HasOne(s => s.Compania).WithMany().HasForeignKey(s => s.CompaniaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TarjaSolicitud>().HasOne(s => s.Vehiculo).WithMany().HasForeignKey(s => s.VehiculoId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TarjaSolicitud>().HasOne(s => s.CreadaPor).WithMany().HasForeignKey(s => s.CreadaPorId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TarjaSolicitud>().HasOne(s => s.Tarja).WithMany().HasForeignKey(s => s.TarjaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TarjaSolicitud>().HasMany(s => s.Embarques).WithOne(e => e.TarjaSolicitud).HasForeignKey(e => e.TarjaSolicitudId).OnDelete(DeleteBehavior.Cascade);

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

            modelBuilder.Entity<UploadedFile>()
                .HasOne(t => t.Tarja)
                .WithMany(f => f.Documentos)
                .HasForeignKey(t => t.TarjaId)
                .IsRequired();


            modelBuilder.Entity<CargoItem>()
                .HasOne(ci => ci.Estado)
                .WithMany()
                .HasForeignKey(ci => ci.EstadoId)
                .IsRequired();

            modelBuilder.Entity<CargoItem>()
                .HasOne(i => i.Identificador)
                .WithMany()
                .HasForeignKey(i => i.IdentificadorId)  
                .IsRequired(false);



          modelBuilder.Entity<DeliveryContextLote>()
                .HasMany(l => l.DeliveryContextInventarioItems)
                .WithOne(i => i.DeliveryContextLote)
                .HasForeignKey(i => i.DeliveryContextLoteId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<DeliveryContextInventarioItem>()
                .HasOne(i => i.InventarioItem)
                .WithOne()
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);




        }
    }
}

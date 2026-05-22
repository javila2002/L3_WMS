using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Espacio : Entity
    {
        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override string Nombre
        {
            get
            {
                var almacen = Almacen?.Nombre ?? string.Empty;
                var bahia = Bahia?.Nombre ?? string.Empty;
                var rack = Rack?.Nombre ?? string.Empty;

                return string.Join(" - ", new[] { almacen, bahia, rack }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }
            set { }
        }

        [NotMapped]
        public override string? EnitityType { get; set; } = "ESPACIO";

        public Almacen? Almacen { get; set; }
        public Bahia? Bahia { get; set; }
        public Rack? Rack { get; set; }
            
        public EspacioEstado Estado { get; set; } = EspacioEstado.Disponible;


        #region "Definición de quien esta usando el espacio puede ser un Inventory Item o un CargoItem "
        public int? PearId { get; set; } = null!;

        private string? pearName = string.Empty;
        
        public string? PearName
        {
            get => Pear?.EnitityType! ?? pearName!;
            set => pearName = value;
        }

        [NotMapped]
        public Entity? Pear { get; set; } = null!;
        #endregion



    }

    public enum EspacioEstado
    {
        Ocupado,
        Reservado,
        Disponible
    }
}
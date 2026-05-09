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

        public int? LocalizacionId { get; set; }
        public Localizacion? Localizacion { get; set; }




        #region "Definición del padre puede ser un Inventory Item o un CargoItem "
        public int ParentId { get; set; }

        private string parentName = string.Empty;
        public string ParentName
        {
            get => Parent?.EnitityType ?? parentName;
            set => parentName = value;
        }

        [NotMapped]
        public Entity? Parent { get; set; }
        #endregion
    }

    public enum EspacioEstado
    {
        Ocupado,
        Reservado,
        Disponible
    }
}
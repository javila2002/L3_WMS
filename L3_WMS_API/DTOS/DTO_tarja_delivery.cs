using L3_WMS_Models;

namespace L3_WMS_API.DTOS
{
    public class DTO_tarja_delivery
    {
        public int? Id { get; set; }

        public int TarjaTipoOperacionId { get; set; }
        public int? CreadaPorId { get; set; }
        public int TransportistaId { get; set; }
        public int OperadorId { get; set; }
        public int VehiculoId { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraTermino { get; set; }
        public int ProductoId { get; set; }
        public int ClasificacionId { get; set; }
        public int? CompaniaId { get; set; }
        public string Sello { get; set; } = string.Empty;
        public int CantidadBultos { get; set; }
        public float PesoTotal { get; set; }
        public string OrdenCompra { get; set; } = string.Empty;
        public string Contenedor { get; set; } = string.Empty;
        public TarjaEstados Status { get; set; } = TarjaEstados.Inicializando;

        public List<DeliveryContextDto> Deliverables { get; set; } = new();

        public Tarja ToTarja()
        {
            return new Tarja
            {
                Id = Id,
                TarjaTipoOperacionId = TarjaTipoOperacionId,
                CreadaPorId = CreadaPorId,
                TransportistaId = TransportistaId,
                OperadorId = OperadorId,
                VehiculoId = VehiculoId,
                FechaHoraInicio = FechaHoraInicio,
                FechaHoraTermino = FechaHoraTermino,
                ProductoId = ProductoId,
                ClasificacionId = ClasificacionId,
                CompaniaId = CompaniaId,
                Sello = Sello,
                CantidadBultos = CantidadBultos,
                PesoTotal = PesoTotal,
                OrdenCompra = OrdenCompra,
                Contenedor = Contenedor,
                Status = Status,
                Embarques = new List<Embarque>(),
                Deliverables = Deliverables.Select(d => d.ToDeliveryContext()).ToList()
            };
        }
    }

    public class DeliveryContextDto
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int EmbarqueId { get; set; }
        public List<DeliveryContextLoteDto> LoteList { get; set; } = new();

        public DeliveryContext ToDeliveryContext()
        {
            return new DeliveryContext
            {
                Id = Id,
                Nombre = Nombre,
                EmbarqueId = EmbarqueId,
                LoteList = LoteList.Select(l => l.ToDeliveryContextLote()).ToList()
            };
        }
    }

    public class DeliveryContextLoteDto
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int? LoteId { get; set; }
        public List<InventarioItemIdDto> InventarioItems { get; set; } = new();

        public DeliveryContextLote ToDeliveryContextLote()
        {
            return new DeliveryContextLote
            {
                Id = Id,
                Nombre = Nombre,
                LoteId = LoteId,
                InventarioItemIds = InventarioItems.Select(i => i.Id).ToList()
            };
        }
    }

    public class InventarioItemIdDto
    {
        public int Id { get; set; }
    }
}

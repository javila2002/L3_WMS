using L3_WMS_Models;

namespace L3_WMS_API.DTOS
{
    public class TarjaDto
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

        public List<EmbarqueDto> Embarques { get; set; } = new();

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
                Embarques = Embarques.Select(e => e.ToEmbarque()).ToList()
            };
        }
    }

    public class EmbarqueDto
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string IdEmbarque { get; set; } = string.Empty;

        public List<LoteDto> Lotes { get; set; } = new();

        public Embarque ToEmbarque()
        {
            return new Embarque
            {
                Id = Id,
                Nombre = Nombre,
                IdEmbarque = IdEmbarque,
                Lotes = Lotes.Select(l => l.ToLote()).ToList()
            };
        }
    }

    public class LoteDto
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public List<CargoItemDto> CargoItems { get; set; } = new();

        public Lote ToLote()
        {
            return new Lote
            {
                Id = Id,
                Nombre = Nombre,
                CargoItems = CargoItems.Select(c => c.ToCargoItem()).ToList()
            };
        }
    }

    public class CargoItemDto
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int? EstadoId { get; set; }
        public Localizacion? Localizacion { get; set; }
        public Identificador? Identificador { get; set; }

        public CargoItem ToCargoItem()
        {
            return new CargoItem
            {
                Id = Id,
                Nombre = Nombre,
                EstadoId = EstadoId,
                Localizacion = Localizacion,
                Identificador = Identificador
            };
        }
    }
}

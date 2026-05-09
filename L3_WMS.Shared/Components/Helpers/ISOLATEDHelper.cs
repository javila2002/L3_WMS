using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Components.Helpers
{

    public class Condominio
    {
        public int Id { get; set; } = 0;
        public string? Descripcion { get; set; } = "Los Alamos";
        public bool Activo { get; set; } = true;

        public List<Departamento> Departamentos { get; set; } = new List<Departamento>();

        public static Condominio CondominioLosAlamos { get; } = CreateCondominioLosAlamos();

        private static Condominio CreateCondominioLosAlamos()
        {
            var residentes = BuildResidentes(90);
            var departamentos = BuildDepartamentos(residentes);

            return new Condominio
            {
                Id = 5,
                Descripcion = "Condominio Los Alamos",
                Activo = true,
                Departamentos = departamentos
            };
        }

        private static List<Residente> BuildResidentes(int count)
        {
            var list = new List<Residente>(count);
            var tipos = Enum.GetValues<TipoResidente>();

            for (var i = 1; i <= count; i++)
            {
                list.Add(new Residente
                {
                    Id = i,
                    Descripcion = $"Residente {i}",
                    Tipo = tipos[i % tipos.Length]
                });
            }

            return list;
        }

        private static List<Departamento> BuildDepartamentos(List<Residente> residentes)
        {
            var departamentos = new List<Departamento>
            {
                new() { Id = 1, Descripcion = "Depto A", Numero = 101, CeuntaEnergia = "EN-4912", CuentaAgua = "AG-8732", CuentaInternet = "INT-5521", CuentaTelefono = "TEL-3201", CuentaStreaming = "STR-4012", CuentaVigilancia = "VIG-7721", CuentaCatastro = "CAT-1180", CuentaSeguro = "SEG-9012" },
                new() { Id = 2, Descripcion = "Depto B", Numero = 202, CeuntaEnergia = "EN-5821", CuentaAgua = "AG-1194", CuentaInternet = "INT-6642", CuentaTelefono = "TEL-4401", CuentaStreaming = "STR-5123", CuentaVigilancia = "VIG-8820", CuentaCatastro = "CAT-2291", CuentaSeguro = "SEG-1134" },
                new() { Id = 3, Descripcion = "Depto C", Numero = 303, CeuntaEnergia = "EN-7734", CuentaAgua = "AG-5512", CuentaInternet = "INT-7781", CuentaTelefono = "TEL-5520", CuentaStreaming = "STR-6320", CuentaVigilancia = "VIG-9933", CuentaCatastro = "CAT-3305", CuentaSeguro = "SEG-2240" },
                new() { Id = 4, Descripcion = "Depto D", Numero = 404, CeuntaEnergia = "EN-8840", CuentaAgua = "AG-6609", CuentaInternet = "INT-8822", CuentaTelefono = "TEL-6631", CuentaStreaming = "STR-7451", CuentaVigilancia = "VIG-1142", CuentaCatastro = "CAT-4477", CuentaSeguro = "SEG-3389" },
                new() { Id = 5, Descripcion = "Depto E", Numero = 105, CeuntaEnergia = "EN-1051", CuentaAgua = "AG-2105", CuentaInternet = "INT-9051", CuentaTelefono = "TEL-5105", CuentaStreaming = "STR-1059", CuentaVigilancia = "VIG-1501", CuentaCatastro = "CAT-5101", CuentaSeguro = "SEG-5109" },
                new() { Id = 6, Descripcion = "Depto F", Numero = 206, CeuntaEnergia = "EN-2068", CuentaAgua = "AG-6206", CuentaInternet = "INT-2063", CuentaTelefono = "TEL-6204", CuentaStreaming = "STR-2062", CuentaVigilancia = "VIG-2601", CuentaCatastro = "CAT-6202", CuentaSeguro = "SEG-6208" },
                new() { Id = 7, Descripcion = "Depto G", Numero = 307, CeuntaEnergia = "EN-3075", CuentaAgua = "AG-7307", CuentaInternet = "INT-7301", CuentaTelefono = "TEL-7304", CuentaStreaming = "STR-3079", CuentaVigilancia = "VIG-3702", CuentaCatastro = "CAT-7306", CuentaSeguro = "SEG-7303" },
                new() { Id = 8, Descripcion = "Depto H", Numero = 408, CeuntaEnergia = "EN-4087", CuentaAgua = "AG-8408", CuentaInternet = "INT-8402", CuentaTelefono = "TEL-8401", CuentaStreaming = "STR-4084", CuentaVigilancia = "VIG-4805", CuentaCatastro = "CAT-8407", CuentaSeguro = "SEG-8406" },
                new() { Id = 9, Descripcion = "Depto I", Numero = 109, CeuntaEnergia = "EN-1092", CuentaAgua = "AG-9109", CuentaInternet = "INT-1909", CuentaTelefono = "TEL-9107", CuentaStreaming = "STR-1098", CuentaVigilancia = "VIG-1904", CuentaCatastro = "CAT-9102", CuentaSeguro = "SEG-9105" },
                new() { Id = 10, Descripcion = "Depto J", Numero = 210, CeuntaEnergia = "EN-2103", CuentaAgua = "AG-0210", CuentaInternet = "INT-2108", CuentaTelefono = "TEL-2102", CuentaStreaming = "STR-2106", CuentaVigilancia = "VIG-2109", CuentaCatastro = "CAT-2104", CuentaSeguro = "SEG-2101" },
                new() { Id = 11, Descripcion = "Depto K", Numero = 311, CeuntaEnergia = "EN-3117", CuentaAgua = "AG-3112", CuentaInternet = "INT-3115", CuentaTelefono = "TEL-3119", CuentaStreaming = "STR-3113", CuentaVigilancia = "VIG-3111", CuentaCatastro = "CAT-3114", CuentaSeguro = "SEG-3116" },
                new() { Id = 12, Descripcion = "Depto L", Numero = 412, CeuntaEnergia = "EN-4125", CuentaAgua = "AG-1241", CuentaInternet = "INT-4122", CuentaTelefono = "TEL-4124", CuentaStreaming = "STR-4127", CuentaVigilancia = "VIG-4121", CuentaCatastro = "CAT-4126", CuentaSeguro = "SEG-4123" },
                new() { Id = 13, Descripcion = "Depto M", Numero = 113, CeuntaEnergia = "EN-1139", CuentaAgua = "AG-3111", CuentaInternet = "INT-1134", CuentaTelefono = "TEL-1137", CuentaStreaming = "STR-1132", CuentaVigilancia = "VIG-1136", CuentaCatastro = "CAT-1133", CuentaSeguro = "SEG-1138" },
                new() { Id = 14, Descripcion = "Depto N", Numero = 214, CeuntaEnergia = "EN-2148", CuentaAgua = "AG-4214", CuentaInternet = "INT-2146", CuentaTelefono = "TEL-2143", CuentaStreaming = "STR-2145", CuentaVigilancia = "VIG-2147", CuentaCatastro = "CAT-2141", CuentaSeguro = "SEG-2142" },
                new() { Id = 15, Descripcion = "Depto O", Numero = 315, CeuntaEnergia = "EN-3156", CuentaAgua = "AG-5315", CuentaInternet = "INT-3152", CuentaTelefono = "TEL-3151", CuentaStreaming = "STR-3157", CuentaVigilancia = "VIG-3154", CuentaCatastro = "CAT-3153", CuentaSeguro = "SEG-3158" },
                new() { Id = 16, Descripcion = "Depto P", Numero = 416, CeuntaEnergia = "EN-4164", CuentaAgua = "AG-6416", CuentaInternet = "INT-4161", CuentaTelefono = "TEL-4163", CuentaStreaming = "STR-4167", CuentaVigilancia = "VIG-4162", CuentaCatastro = "CAT-4165", CuentaSeguro = "SEG-4166" },
                new() { Id = 17, Descripcion = "Depto Q", Numero = 117, CeuntaEnergia = "EN-1171", CuentaAgua = "AG-7117", CuentaInternet = "INT-1176", CuentaTelefono = "TEL-1172", CuentaStreaming = "STR-1173", CuentaVigilancia = "VIG-1175", CuentaCatastro = "CAT-1174", CuentaSeguro = "SEG-1177" },
                new() { Id = 18, Descripcion = "Depto R", Numero = 218, CeuntaEnergia = "EN-2189", CuentaAgua = "AG-8218", CuentaInternet = "INT-2185", CuentaTelefono = "TEL-2183", CuentaStreaming = "STR-2181", CuentaVigilancia = "VIG-2187", CuentaCatastro = "CAT-2186", CuentaSeguro = "SEG-2184" },
                new() { Id = 19, Descripcion = "Depto S", Numero = 319, CeuntaEnergia = "EN-3198", CuentaAgua = "AG-9319", CuentaInternet = "INT-3194", CuentaTelefono = "TEL-3196", CuentaStreaming = "STR-3192", CuentaVigilancia = "VIG-3195", CuentaCatastro = "CAT-3197", CuentaSeguro = "SEG-3191" }
            };

            var random = new Random(5);
            foreach (var residente in residentes)
            {
                var index = random.Next(departamentos.Count);
                departamentos[index].Residentes.Add(residente);
            }

            return departamentos;
        }
    }

    public class Departamento
    {
        public int Id { get; set; } = 0;
        public string? Descripcion { get; set; } = string.Empty;
        public int Numero { get; set; } = 0;
        public string? CeuntaEnergia { get; set; } = string.Empty;
        public string? CuentaAgua { get; set; } = string.Empty;
        public string? CuentaStreaming { get; set; } = string.Empty;
        public string? CuentaInternet { get; set; } = string.Empty;
        public string? CuentaTelefono { get; set; } = string.Empty;
        public string? CuentaVigilancia { get; set; } = string.Empty;
        public string? CuentaCatastro { get; set; } = string.Empty;
        public string? CuentaSeguro { get; set; } = string.Empty;
        public List<Residente> Residentes { get; set; } = new List<Residente>();

    }

    public class Residente
    {
        public int Id { get; set; } = 0;
        public string? Descripcion { get; set; } = string.Empty;
        public TipoResidente Tipo { get; set; } = TipoResidente.Propietario;
    }

    public enum TipoResidente
    {
        Propietario,
        Renta,
        Familia
    }

}

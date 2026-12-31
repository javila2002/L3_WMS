using L3_WMS_Models;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Reflection;

namespace L3_WMS.Shared.Code
{
    public static class InventoryLabelPdf
    {
        private const string NavyColor = "#0B0B6B";

        static InventoryLabelPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static string EntryFolio(InventarioItem item)
            => item.Id is null ? "-" : $"INV-{item.Id.Value.ToString().PadLeft(3, '0')}";

        public static byte[] Generate(IEnumerable<InventarioItem> items)
        {
            var logo = LoadLogo();

            return Document.Create(container =>
            {
                foreach (var item in items)
                {
                    var folio = EntryFolio(item);
                    var qr = BuildQr(folio);

                    container.Page(page =>
                    {
                        page.Size(10, 12, Unit.Centimetre);
                        page.Margin(0.4f, Unit.Centimetre);
                        page.DefaultTextStyle(x => x.FontFamily("Lato").FontColor(NavyColor));

                        page.Content().AlignCenter().Column(col =>
                        {
                            col.Spacing(2);

                            if (logo is not null)
                            {
                                col.Item().AlignCenter().Height(1.8f, Unit.Centimetre).Image(logo).FitHeight();
                            }

                            //col.Item().Text("Producto:").FontSize(10);
                            //col.Item().AlignCenter().Text(item.Producto?.Nombre ?? "-").FontSize(20).AlignCenter();

                            //col.Item().AlignCenter().Text(folio).FontSize(8);
                            //col.Item().AlignCenter().Width(3.4f, Unit.Centimetre).Image(qr).FitWidth();

                            //col.Item().AlignCenter().Text("Lote:").FontSize(10);
                            //col.Item().AlignCenter().Text(item.Identificador?.Lote ?? "-").FontSize(20);

                            //col.Item().AlignCenter().Text("BIN:").FontSize(10);
                            //col.Item().AlignCenter().Text(item.Identificador?.Nombre ?? "-").FontSize(20);

                            //col.Item().AlignCenter().Text("Embarque:").FontSize(10);
                            //col.Item().AlignCenter().Text(item.Identificador?.Embarque ?? "-").FontSize(20);
                        });
                    });
                }
            }).GeneratePdf();
        }

        private static byte[] BuildQr(string content)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.M);
            var png = new PngByteQRCode(data);
            return png.GetGraphic(10);
        }

        private static byte[]? LoadLogo()
        {
            using var stream = typeof(InventoryLabelPdf).Assembly.GetManifestResourceStream("L3_Logo_Medium.png");
            if (stream is null)
            {
                return null;
            }

            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return memory.ToArray();
        }
    }
}

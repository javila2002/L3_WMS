namespace L3_WMS.Shared.Components.Helpers
{
    public static class FileIconHelper
    {
        public static string GetSvg(string? fileName, int size = 28)
        {
            string ext = (Path.GetExtension(fileName ?? string.Empty) ?? string.Empty).ToLowerInvariant();
            string Doc(string color, string label) => $"<svg viewBox='0 0 24 24' width='{size}' height='{size}' xmlns='http://www.w3.org/2000/svg'><path d='M6 2h8l6 6v14H6z' fill='{color}'/><path d='M14 2v6h6' fill='#ffffff55'/><text x='13' y='19' font-size='6' font-family='Arial' font-weight='bold' fill='#fff' text-anchor='middle'>{label}</text></svg>";
            switch (ext)
            {
                case ".png": case ".jpg": case ".jpeg": case ".gif": case ".bmp": case ".webp": case ".svg":
                    return $"<svg viewBox='0 0 24 24' width='{size}' height='{size}' xmlns='http://www.w3.org/2000/svg'><rect x='3' y='4' width='18' height='16' rx='2' fill='#4a90d9'/><circle cx='9' cy='10' r='2' fill='#fff'/><path d='M4 19l5-5 3 3 4-5 4 7z' fill='#fff'/></svg>";
                case ".pdf": return Doc("#d93025", "PDF");
                case ".doc": case ".docx": return Doc("#2b579a", "W");
                case ".xls": case ".xlsx": case ".csv": return Doc("#217346", "X");
                default: return Doc("#8a8a8a", "");
            }
        }
    }
}

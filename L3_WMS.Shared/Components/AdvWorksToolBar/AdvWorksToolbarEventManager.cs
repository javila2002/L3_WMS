namespace L3_WMS.Shared.Components.AdvWorksToolBar
{
    public sealed class ToolbarButton
    {
        public string ButtonId { get; init; } = string.Empty;
        public string Text { get; init; } = string.Empty;
        public string? CssClass { get; init; }
        public string? CssIconClass { get; init; }
        public bool IsEnabled { get; init; } = true;
    }

    public sealed class ToolbarButtonClickedEventArgs
    {
        public required string ButtonId { get; init; }
        public string? Text { get; init; }
        public string? CssClass { get; init; }
    }

   
}




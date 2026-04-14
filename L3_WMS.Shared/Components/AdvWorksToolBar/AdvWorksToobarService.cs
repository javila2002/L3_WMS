using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L3_WMS.Shared.Components.AdvWorksToolBar;


namespace L3_WMS.Shared.Components.AdvWorksToolBar.Services
{
    public sealed class ToolbarEventManager : IToolbarEventManager
    {
        private List<ToolbarButton> buttons = [];

        public event Action<ToolbarButtonClickedEventArgs>? ButtonClicked;
        public event Action<IReadOnlyList<ToolbarButton>>? ButtonsChanged;

        public IReadOnlyList<ToolbarButton> Buttons => buttons;

        public void Notify(ToolbarButtonClickedEventArgs args)
        {
            ButtonClicked?.Invoke(args);
        }

        public void SetButtons(IEnumerable<ToolbarButton> buttons)
        {
            this.buttons = buttons.ToList();
            ButtonsChanged?.Invoke(this.buttons);
        }

        public void UpdateButtonState(string buttonId, bool isEnabled)
        {
            buttons = buttons
                .Select(button => button.ButtonId == buttonId
                    ? new ToolbarButton
                    {
                        ButtonId = button.ButtonId,
                        Text = button.Text,
                        CssClass = button.CssClass,
                        CssIconClass = button.CssIconClass,
                        IsEnabled = isEnabled
                    }
                    : button)
                .ToList();

            ButtonsChanged?.Invoke(buttons);
        }
    }
}

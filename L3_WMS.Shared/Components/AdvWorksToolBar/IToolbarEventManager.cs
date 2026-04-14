using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Components.AdvWorksToolBar
{
    public interface IToolbarEventManager
    {
        event Action<ToolbarButtonClickedEventArgs>? ButtonClicked;
        event Action<IReadOnlyList<ToolbarButton>>? ButtonsChanged;

        IReadOnlyList<ToolbarButton> Buttons { get; }

        void Notify(ToolbarButtonClickedEventArgs args);
        void SetButtons(IEnumerable<ToolbarButton> buttons);
        void UpdateButtonState(string buttonId, bool isEnabled);
    }

}

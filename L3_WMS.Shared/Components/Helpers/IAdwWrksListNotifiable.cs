
using Microsoft.AspNetCore.Components;

namespace L3_WMS.Shared.Components.Helpers
{
    interface IAdwWrksListNotifiable<T> 
    {

        public AdvWrksListModalStatus ModalManagerStatus { get; set; }

        public EventCallback<ModelContentResponse> OnIHaveChanged { get; set; }

        public async Task NotifyParentIhaveChangedAsync()
        {
            await OnIHaveChanged.InvokeAsync();
        }

        public Task SetInstance(T instance , AdvWrksListModalStatus Status);
    }
}

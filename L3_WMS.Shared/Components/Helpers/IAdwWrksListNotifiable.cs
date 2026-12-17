
using L3_WMS_Models;
using Microsoft.AspNetCore.Components;

namespace L3_WMS.Shared.Components.Helpers
{
    interface IAdwWrksListNotifiable<T> 
    {

        public AdvWrksListModalStatus ModalManagerStatus { get; set; }

        public EventCallback<ContentResponseEventArgs<T>> OnIHaveChanged { get; set; }

        public async Task NotifyParentIhaveChangedAsync()
        {
            await OnIHaveChanged.InvokeAsync();
        }

        public Task SetInstance(T instance , AdvWrksListModalStatus Status);
    }


    public class ContentResponseEventArgs<T> : EventArgs
    {
        public ModalContentResponse Response { get; set; } = ModalContentResponse.Inserted;
        public T? ProcessedIntance  {get; set;}
    }
}

namespace L3_WMS.Shared.Components.Helpers
{
    public enum OffCanvasMode
    {
        View,
        Edit,
        Processing,
        Secondary,
        Confirm
    }
}

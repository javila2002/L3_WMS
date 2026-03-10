using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L3_WMS.Shared.Code.Interfaces;
using Microsoft.AspNetCore.Components;

namespace L3_WMS.Shared.Code
{
    public class BaseMenuActions: IMenuActions
    {
        protected MenuActionsState State = new MenuActionsState();

        public BaseMenuActions()
        {
            ClearState();
        }

        public async Task ApplyChangesAsync()
        {
            await Task.Delay(1);
            SetInitialState();
            //StateHasChanged();
        }

        public async Task CancelAsync()
        {
            await Task.Delay(1);
            SetInitialState();
            //StateHasChanged();
        }

        public async Task CreateAsync()
        {
            await Task.Delay(1);
            ActivateCreateState();
            NotifyStateChanged();
        }

        public async Task DeleteAsync()
        {
            await Task.Delay(1);
            SetInitialState();
            //StateHasChanged();
        }

        public async Task EditAsync()
        {
            await Task.Delay(1);
            ActivateEditState();
           // StateHasChanged();
        }

        public MenuActionsState GetState()
        {
            return State;
        }

        public event Action OnStateChange;
        private void NotifyStateChanged() => OnStateChange?.Invoke();

        // State Functions. Use them or create new ones

        public void ClearState()
        {
            State.CreateDisabled = true;
            State.EditDisabled = true;
            State.DeleteDisabled = true;
            State.UpdateDisabled = true;
            State.CancelDisabled = true;
        }

        public void SetInitialState()
        {
            ClearState();
            State.CreateDisabled = false;
            State.EditDisabled = false;
            State.DeleteDisabled = false;
        }

        public void ActivateCreateState()
        {
            ClearState();
            State.CreateDisabled = false;
            State.UpdateDisabled = false;
            State.CancelDisabled = false;
        }

        public void ActivateEditState()
        {
            ClearState();
            State.UpdateDisabled = false;
            State.CancelDisabled = false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using L3_WMS_Models.WorkFlowManagement;
using L3_WMS.Shared.Services;

namespace L3_WMS.Shared.Components.Helpers
{
    public class AdvWrksWorkFlowableMap<T, TStatus> where TStatus : Enum
    {
        public IServiceable<T> Serivicio { get; set; } = default!;

        public Func<IServiceable<T>, List<KeyValuePair<string, object>>, Task<object?>> Metodo { get; set; } = default!;

        public Stage<TStatus> FromStage { get; set; } = default!;

        public Stage<TStatus> ToStage { get; set; } = default!;

    }
}
    
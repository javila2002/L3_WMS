using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Helper
{
    public class OperationResult
    {
        public bool IsSuccess { get; set; } = false;
        public string ExceptionMessage { get; set; } = string.Empty;
    }

    public class OperationResultValue<T>: OperationResult 
        where T : class?// in case something fails, this must return a null value, no matter the type
    {
        public T? Value { get; set; } = null;
    }
}

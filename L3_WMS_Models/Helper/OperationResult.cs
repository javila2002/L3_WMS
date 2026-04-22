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
}

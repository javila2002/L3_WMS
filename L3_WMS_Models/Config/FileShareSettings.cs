using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Config
{
    public class FileShareSettings
    {
        public string StorageAccountConnectionString { get; set; } = string.Empty;
        public string ShareName { get; set; } = string.Empty;
        public string DocumentsRootPath { get; set; } = string.Empty;
    }
}

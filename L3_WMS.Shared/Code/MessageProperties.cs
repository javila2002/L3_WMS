using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Code
{
    public class MessageProperties
    {
        public string GUID { get; set; } = Guid.NewGuid().ToString();
        public MessageType Type { get; set; } = MessageType.Mail;
        public string From { get; set; } = string.Empty;
        public List<string> To { get; set; } = new List<string>();
        public string Subject { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsHtml { get; set; } = false;
    }

    public enum MessageType
    {
        Mail,
        Push
    }
}

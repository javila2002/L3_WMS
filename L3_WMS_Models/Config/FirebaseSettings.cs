using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Config
{
    public class FirebaseSettings
    {
        // Get this data from Firebase Cloud Messaging by creating an app register

        // This section is on Project Configuration -> General
        public string ApiKey { get; set; } = string.Empty;
        public string AuthDomain { get; set; } = string.Empty;
        public string ProjectId { get; set; } = string.Empty;
        public string StorageBucket { get; set; } = string.Empty;
        public string MessagingSenderId { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;

        // Get this from Project Configuration -> Service Accounts
        public string PrivateKeyFilePath { get; set; } = string.Empty; //ONLY USED FOR SERVER API

        // Get this from Project Configuration -> Cloud Messaging
        public string VapidKey { get; set; } = string.Empty; //ONLY USED FOR WEB/APP
    }
}

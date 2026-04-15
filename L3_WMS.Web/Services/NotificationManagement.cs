using L3_WMS.Shared.Services;
using L3_WMS_Models.Notifications;

namespace L3_WMS.Web.Services
{
    public class NotificationManagement : INotificationManagement
    {
        private readonly HttpClient _http;
        private Uri fullUri = null!;

        public NotificationManagement(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task NotificationSessionStartAsync(NotificationTokenData tokenData)
        {
            Uri roleUri = new Uri(_http.BaseAddress!, $"api/Notification/Session/Login");
            var response = await _http.PostAsJsonAsync(roleUri, tokenData);
        }

        public async Task NotificationSessionStopAsync(NotificationTokenData tokenData)
        {
            Uri roleUri = new Uri(_http.BaseAddress!, $"api/Notification/Session/Logout");
            var response = await _http.PostAsJsonAsync(roleUri, tokenData);
        }

        public async Task SendNotificationToUserAsync(NotificationProperties notification)
        {
            Uri roleUri = new Uri(_http.BaseAddress!, $"api/Notification");
            var response = await _http.PostAsJsonAsync(roleUri, notification);
            //TODO: No tenemos definido como procesar la respuesta de las notificaiones
        }
    }
}

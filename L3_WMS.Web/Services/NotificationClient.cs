using L3_WMS.Shared.Services;
using L3_WMS_Models.Config;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace L3_WMS.Web.Services
{
    public class NotificationClient : INotificationClient, IAsyncDisposable
    {
        private readonly IOptions<FirebaseSettings> _firebaseSettings;
        private IJSObjectReference? _firebaseAppModule;
        private readonly IJSRuntime _jsRuntime;

        public NotificationClient(IJSRuntime jSRuntime, IOptions<FirebaseSettings> firebaseSettings)
        {
            _jsRuntime = jSRuntime;
            _firebaseSettings = firebaseSettings;
        }

        public async Task<string> GetDeviceToken()
        {
            if (string.IsNullOrWhiteSpace(_firebaseSettings?.Value?.ApiKey) ||
                string.IsNullOrWhiteSpace(_firebaseSettings?.Value?.ProjectId))
            {
                return string.Empty;
            }

            try
            {
                // Start firebase app and service worker
                _firebaseAppModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/firebase-app.js");
                var token = await _firebaseAppModule.InvokeAsync<string>(
                    "StartFirebaseApp",
                    _firebaseSettings.Value.ApiKey,
                    _firebaseSettings.Value.AuthDomain,
                    _firebaseSettings.Value.ProjectId,
                    _firebaseSettings.Value.StorageBucket,
                    _firebaseSettings.Value.MessagingSenderId,
                    _firebaseSettings.Value.AppId,
                    _firebaseSettings.Value.VapidKey
                );

                return token ?? string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[NotificationClient] Warning: Failed to obtain device token: {ex.Message}");
                return string.Empty;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_firebaseAppModule != null)
            {
                try
                {
                    await _firebaseAppModule.InvokeVoidAsync("DisposeAsync");
                }
                catch (JSDisconnectedException) { }
                catch (ObjectDisposedException) { }
                catch (Exception) { }

                try
                {
                    await _firebaseAppModule.DisposeAsync();
                }
                catch (JSDisconnectedException) { }
                catch (ObjectDisposedException) { }
                catch (Exception) { }

                _firebaseAppModule = null;
            }
        }
    }
}

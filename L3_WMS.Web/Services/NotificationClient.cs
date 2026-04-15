using L3_WMS.Shared.Services;
using L3_WMS_Models.Config;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace L3_WMS.Web.Services
{
    public class NotificationClient : INotificationClient, IAsyncDisposable
    {
        private IOptions<FirebaseSettings> _firebaseSettings;
        private IJSObjectReference? _firebaseAppModule;
        private IJSRuntime _jsRuntime;
        public NotificationClient(IJSRuntime jSRuntime, IOptions<FirebaseSettings> firebaseSettings)
        {
            _jsRuntime = jSRuntime;
            _firebaseSettings = firebaseSettings;
        }

        public async Task<string> GetDeviceToken()
        {
            //Start firebase app and service worker
            _firebaseAppModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/firebase-app.js");
            var token = await _firebaseAppModule.InvokeAsync<string>("StartFirebaseApp",
                _firebaseSettings.Value.ApiKey,
                _firebaseSettings.Value.AuthDomain,
                _firebaseSettings.Value.ProjectId,
                _firebaseSettings.Value.StorageBucket,
                _firebaseSettings.Value.MessagingSenderId,
                _firebaseSettings.Value.AppId,
                _firebaseSettings.Value.VapidKey
            );

            return token;
        }

        public async ValueTask DisposeAsync()
        {
            if (_firebaseAppModule != null)
            {
                //THESE ONLY WORK WHEN RELOADING A PAGE,
                // ON BROWSER CLOSE, THESE GET DESTROYED, SO TRY-CATCH AVOIDS ERRORS FOR LOST SCRIPT CONNECTION
                try
                {
                    await _firebaseAppModule.InvokeVoidAsync("DisposeAsync");
                }
                catch (JSDisconnectedException e) { }
                catch (ObjectDisposedException e) { }

                try
                {
                    await _firebaseAppModule.DisposeAsync();
                }
                catch (JSDisconnectedException e) { }
                catch (ObjectDisposedException e) { }
            }
        }
    }
}

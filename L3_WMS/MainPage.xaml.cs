using L3_WMS.Shared.Services;
using Plugin.Firebase.CloudMessaging;

namespace L3_WMS
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        public async void GetFirebaseTokenAsync(object sender, EventArgs e)
        {
            //TODO: WHEN ADDING SHARED PROJECT HERE, USE THE INotificationClient as injection instead of using this code here:
            await CrossFirebaseCloudMessaging.Current.CheckIfValidAsync();
            var token = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();
            Console.WriteLine($"FCM token: {token}");
        }
    }
}

using Microsoft.Maui.Devices.Sensors;

namespace LocationTracker;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnGetLocationClicked(object sender, EventArgs e)
    {
        try
        {
            var location = await Geolocation.Default.GetLastKnownLocationAsync();

            if (location == null)
            {
                location = await Geolocation.Default.GetLocationAsync(
                    new GeolocationRequest(
                        GeolocationAccuracy.High,
                        TimeSpan.FromSeconds(10)));
            }

            if (location != null)
            {
                LatitudeLabel.Text = $"Latitude: {location.Latitude}";
                LongitudeLabel.Text = $"Longitude: {location.Longitude}";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
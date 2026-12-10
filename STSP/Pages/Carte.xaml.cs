using Microsoft.Maui.Maps;

namespace STSP.Pages;

public partial class Carte : ContentPage
{
    private Microsoft.Maui.Controls.Maps.Map carteClients;
    public Carte()
	{
		InitializeComponent();

        #if ANDROID
                AjouterCarte();
        #else
                AjouterCarteNonDisponible();
        #endif

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
#if ANDROID
        var localisation = await Geolocation.GetLocationAsync();
        CentrerCarte(localisation.Latitude, localisation.Longitude);
#endif
    }


    private void AjouterCarte()
    {
        carteClients = new Microsoft.Maui.Controls.Maps.Map();
        carteClients.VerticalOptions = LayoutOptions.Fill;
        carteClients.HorizontalOptions = LayoutOptions.Fill;
        carteClients.IsShowingUser = true;

        Content = carteClients;
    }

    private void AjouterCarteNonDisponible()
    {
        var message = new Label();
        message.Text = "Aucune carte n'est disponible pour cette plateforme";
        message.VerticalOptions = LayoutOptions.Center;
        message.HorizontalOptions = LayoutOptions.Center;
        message.Style = (Style)Application.Current.Resources["CollectionVide"];


        var stackLayout = new VerticalStackLayout();
        stackLayout.Children.Add(message);

        Content = stackLayout;
    }


    private void CentrerCarte(double latitude, double longitude)
    {
        var centre = new Location(latitude, longitude);
        var span = new MapSpan(centre, 0.1, 0.1);
        carteClients.MoveToRegion(span);
    }

}
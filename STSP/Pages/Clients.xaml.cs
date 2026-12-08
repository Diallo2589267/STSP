using STSP.Models;
using STSP.Services;

namespace STSP.Pages;

public partial class Clients : ContentPage
{
    private List<Client> clients;
    public Clients()
	{
		InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        clients = ServiceBD.ConnexionBD.Table<Client>().OrderBy(x => x.Nom).ThenBy(x => x.Prenom).ToList();
        listeClients.ItemsSource = clients;
    }


    private async void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new NouveauClient());
    }

    private async void SwipeRightItem_Invoked(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;
        var client = swipeItem?.BindingContext as Client;

        if (client != null)
        {
            await Shell.Current.Navigation.PushAsync(new NouveauClient(client));
        }
    }

    private async void SwipeLeftItem_Invoked(object sender, EventArgs e)
    {
        try
        {
            if (PhoneDialer.Default.IsSupported)
            {
                var swipeItem = sender as SwipeItem;
                var client = swipeItem?.BindingContext as Client;

                PhoneDialer.Default.Open(client.NumeroTelephone);
            }

        }
        catch (ArgumentNullException)
        {
            await DisplayAlertAsync("Erreur", "Le numéro de téléphone est invalide", "OK");
        }

    }

}
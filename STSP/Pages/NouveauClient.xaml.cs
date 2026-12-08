using STSP.Models;
using STSP.Services;
namespace STSP.Pages;

public partial class NouveauClient : ContentPage
{
    Client clientCourant;
    bool estModification => clientCourant != null;

    public NouveauClient()
	{
		InitializeComponent();
        clientCourant = null;
    }
    public NouveauClient(Client client)
    {
        InitializeComponent();

        clientCourant = client;

        txtAdresse.Text = clientCourant.Adresse;
        txtNom.Text = clientCourant.Nom;
        txtTelephone.Text = clientCourant.NumeroTelephone;
        txtPrenom.Text = clientCourant.Prenom;
    }


    private async void btnEnregistrer_Clicked(object sender, EventArgs e)
    {
        if (!estModification)
        {
            var client = new Client
            {
                Adresse = txtAdresse.Text,
                Nom = txtNom.Text,
                NumeroTelephone = txtTelephone.Text,
                Prenom = txtPrenom.Text
            };

            ServiceBD.ConnexionBD.Insert(client);

            await DisplayAlertAsync("Info", "Le client a été ajouté avec succès", "Ok");
        }
        else
        {
            clientCourant.Adresse = txtAdresse.Text;
            clientCourant.Nom = txtNom.Text;
            clientCourant.NumeroTelephone = txtTelephone.Text;
            clientCourant.Prenom = txtPrenom.Text;

            ServiceBD.ConnexionBD.Update(clientCourant);

            await DisplayAlertAsync("Info", "Le client a été modifié avec succès", "Ok");
        }

        await Shell.Current.Navigation.PopAsync();

    }

}
using STSP.Models;
using STSP.Services;

namespace STSP.Pages;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private async void btnSeConnecter_Clicked(object sender, EventArgs e)
    {
        var nomUtilisateur = txtNomUtilisateur.Text;
        var motDePasse = txtMotDePasse.Text;

        if (string.IsNullOrEmpty(nomUtilisateur) || string.IsNullOrEmpty(motDePasse))
        {
            await DisplayAlertAsync("Erreur", "Nom utilisateur et mot de passe ne doivent pas être vides", "Ok");
            return;
        }

        var utilisateurCourant = ServiceBD.ConnexionBD.Table<Utilisateur>().FirstOrDefault(x => x.NomUtilisateur.ToLower() == nomUtilisateur.ToLower() && x.MotDePasse == motDePasse);

        if (utilisateurCourant == null)
        {
            await DisplayAlertAsync("Erreur", "Un utilisateur avec ce nom ou mot de passe n'existe pas", "Ok");
            return;
        }

        ServiceUtilisateur.SauvegarderUtilisateur(utilisateurCourant);
        ((App)Application.Current!).SeConnecter();

    }

    private async void btnNouveauCompte_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NouveauCompte());
    }
}
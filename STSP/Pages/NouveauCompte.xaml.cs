namespace STSP.Pages;
using STSP.Models;
using STSP.Services;

public partial class NouveauCompte : ContentPage
{
	public NouveauCompte()
	{
		InitializeComponent();
	}

    private async void btnCreerCompte_Clicked(object sender, EventArgs e)
    {

        var nomUtilisateur = txtNomUtilisateur.Text;
        var motDePasse = txtMotDePasse.Text;

        if (string.IsNullOrEmpty(nomUtilisateur) || string.IsNullOrEmpty(motDePasse))
        {
            await DisplayAlertAsync("Erreur", "Nom utilisateur et mot de passe ne doivent pas être vides", "Ok");
            return;
        }

        var utilisateurExiste = ServiceBD.ConnexionBD.Table<Utilisateur>().Any(x => x.NomUtilisateur.ToLower() == nomUtilisateur.ToLower());

        if (utilisateurExiste)
        {
            await DisplayAlertAsync("Info", "Un utilisateur avec le même nom utilisateur est déjà créé", "Ok");
            return;
        }

        var utilisateur = new Utilisateur { NomUtilisateur = nomUtilisateur, MotDePasse = motDePasse };
        ServiceBD.ConnexionBD.Insert(utilisateur);
        await DisplayAlertAsync("Info", "Utilisateur créé avec succès", "Ok");
        await Navigation.PopAsync();
    }
}
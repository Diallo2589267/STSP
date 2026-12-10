namespace STSP.Pages;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        FaireDemandePermissionLocalisation();

    }

    private void menuSeDeconnecter_Clicked(object sender, EventArgs e)
    {
        ((App)Application.Current!).SeDeconnecter();
    }

    private async void FaireDemandePermissionLocalisation()
    {
        var statut = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (statut == PermissionStatus.Granted)
            return;

        statut = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        if (statut != PermissionStatus.Granted)
            await DisplayAlertAsync("Permission demandée", "Une permission de localisation est requise pour accéder à la carte. Veuillez accéder aux paramètres de l'application et activer la permission.", "Ok");
    }

}
using STSP.Utils;
using STSP.Models;
using STSP.Services;

namespace STSP.Pages;

public partial class DemandeSupport : ContentPage
{
    private Intervention interventionCourante;
    public DemandeSupport()
	{
		InitializeComponent();
        lblDateDemande.Text = DateTime.Now.ToLongDateString();
        pikClients.ItemsSource = ServiceBD.ConnexionBD.Table<Client>().OrderBy(x => x.Nom).ThenBy(x => x.Prenom).ToList();
        btnSupprimer.IsVisible = false;

    }

    public DemandeSupport(Intervention intervention)
    {
        InitializeComponent();

        interventionCourante = intervention;

        var clients = ServiceBD.ConnexionBD.Table<Client>().OrderBy(x => x.Nom).ThenBy(x => x.Prenom).ToList();
        pikClients.ItemsSource = clients;
        pikClients.SelectedItem = clients.FirstOrDefault(x => x.Id == interventionCourante.ClientId);

        lblDateDemande.Text = interventionCourante.DateDemande.ToLongDateString();
        txtTypeDemande.Text = interventionCourante.TypeDemande;
        txtDetails.Text = interventionCourante.DetailsDemande;
        pikDateIntervention.Date = interventionCourante.DatePrevueIntervention;

        btnSupprimer.IsVisible = true;
    }

    private async void btnEnregistrer_Clicked(object sender, EventArgs e)
    {
        var client = pikClients.SelectedItem as Client;
        if (client == null)
        {
            await DisplayAlertAsync("Erreur", "Veuillez choisir un client", "Ok");
            return;
        }

        if (string.IsNullOrEmpty(txtTypeDemande.Text))
        {
            await DisplayAlertAsync("Erreur", "Veuillez entrer le type de la demande", "Ok");
            return;
        }

        if (string.IsNullOrEmpty(txtDetails.Text))
        {
            await DisplayAlertAsync("Erreur", "Veuillez entrer les détails de la demande", "Ok");
            return;
        }

        var dateIntervention = pikDateIntervention.Date;
        if (dateIntervention == null)
        {
            await DisplayAlertAsync("Erreur", "Veuillez choisir une date", "Ok");
            return;
        }

        if (dateIntervention <= DateTime.Now)
        {
            var reponse = await DisplayAlertAsync("Validation", "Êtes-vous sur de vouloir choisir une date d'intervention inférieure à la date du jour?", "Oui", "Non");
            if (!reponse)
                return;
        }

        if (interventionCourante == null)
        {
            var intervention = new Intervention()
            {
                ClientId = client.Id,
                DateDemande = DateTime.Now,
                DatePrevueIntervention = dateIntervention.Value,
                DetailsDemande = txtDetails.Text,
                TypeDemande = txtTypeDemande.Text,
                UtilisateurId = ServiceUtilisateur.UtilisateurCourant.Id,
                StatutDemande = (int)EnumStatutDemande.EnAttente
            };

            ServiceBD.ConnexionBD.Insert(intervention);

            await DisplayAlertAsync("Info", "La demande a été créée avec succès", "Ok");
        }
        else
        {
            interventionCourante.ClientId = client.Id;
            interventionCourante.DateDemande = DateTime.Now;
            interventionCourante.DatePrevueIntervention = dateIntervention.Value;
            interventionCourante.DetailsDemande = txtDetails.Text;
            interventionCourante.TypeDemande = txtTypeDemande.Text;
            interventionCourante.UtilisateurId = ServiceUtilisateur.UtilisateurCourant.Id;

            ServiceBD.ConnexionBD.Update(interventionCourante);

            await DisplayAlertAsync("Info", "La demande a été modifiée avec succès", "Ok");
        }

        await Shell.Current.Navigation.PopAsync();

    }

    private async void btnSupprimer_Clicked(object sender, EventArgs e)
    {
        var reponse = await DisplayAlertAsync("Validation", "Êtes-vous sur de vouloir supprimer cette demande?", "Oui", "Non");
        if (!reponse)
            return;

        ServiceBD.ConnexionBD.Delete(interventionCourante);
        await DisplayAlertAsync("Info", "L'intervention a été supprimée avec succès", "Ok");
        await Shell.Current.Navigation.PopAsync();

    }

    private void pikClients_SelectedIndexChanged(object sender, EventArgs e)
    {
        var client = pikClients.SelectedItem as Client;
        lblAdresse.Text = client.Adresse;
        lblTelephone.Text = client.NumeroTelephone;

    }
}
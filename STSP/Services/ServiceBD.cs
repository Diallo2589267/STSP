using SQLite;
using STSP.Models;

namespace STSP.Services
{
    public static class ServiceBD
    {
        public static SQLiteConnection ConnexionBD { get; set; }
        private const string NOM_BD = "STSPSqlite.db3";


        public static void ConfigurerBD()
        {
            var cheminBD = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), NOM_BD);

            ConnexionBD = new SQLiteConnection(cheminBD);

            ConnexionBD.CreateTable<Utilisateur>();
            ConnexionBD.CreateTable<Diffusion>();
            ConnexionBD.CreateTable<Client>();
            ConnexionBD.CreateTable<Intervention>();

        }

    }
}

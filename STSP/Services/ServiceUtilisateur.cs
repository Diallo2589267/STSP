using STSP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace STSP.Services
{
    public static class ServiceUtilisateur
    {
        public static Utilisateur UtilisateurCourant { get; set; }

        public static void SauvegarderUtilisateur(Utilisateur utilisateur)
        {
            UtilisateurCourant = utilisateur;
        }

    }
}

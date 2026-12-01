using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace STSP.Models
{
    public class Utilisateur
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string NomUtilisateur { get; set; }
        public string MotDePasse { get; set; }
    }

}

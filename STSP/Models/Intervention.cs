using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace STSP.Models
{
    public class Intervention
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string TypeDemande { get; set; }
        public string DetailsDemande { get; set; }
        public DateTime DateDemande { get; set; }
        public DateTime DatePrevueIntervention { get; set; }
        public DateTime? DateDebutIntervention { get; set; }
        public string Diagnostique { get; set; }
        public string DetailsIntervention { get; set; }
        public bool PiecesRemplacer { get; set; }
        public string DetailsPiecesRemplacer { get; set; }
        public DateTime? DateFinIntervention { get; set; }
        public int StatutDemande { get; set; }
        public int ClientId { get; set; }
        public int UtilisateurId { get; set; }
    }

}

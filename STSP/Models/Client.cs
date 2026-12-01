using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace STSP.Models
{
    public class Client
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Adresse { get; set; }
        public string NumeroTelephone { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
    }

}

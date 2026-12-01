using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace STSP.Models
{
    public class Diffusion
    {
        public string Titre { get; set; }
        public string Texte { get; set; }
        public DateTime DateDiffusion { get; set; }
    }

}

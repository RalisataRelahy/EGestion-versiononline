using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGestion.Models
{
    public class Categorie
    {
        public int idCat { get; set; }
        public string NomCategorie { get; set; }

        public Categorie() { }
        public Categorie(int id, string n)
        {
            this.idCat = id;
            this.NomCategorie = n;
        }
        public Categorie(string n)
        {
            this.NomCategorie = n;
        }
    }
}

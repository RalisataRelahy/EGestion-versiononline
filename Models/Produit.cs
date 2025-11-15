using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGestion.Models
{
    public class Produit
    {
        public int IdProduit { get; set; }
        public string NomProduit { get; set; }
        public int PrixVente { get; set; }
        public int PrixAchat { get; set; }
        public string Unite { get; set; }
        public int QuantiteStock { set; get; }
        public DateTime DateAjout { get; set; }
        public int IdCat { get; set; }
        public string NomCategorie { get; set; }
        public Produit() { }
        public Produit(String n,int pv,int pa,string u,int q,int idCat)
        {
            this.NomProduit = n;
            this.PrixVente = pv;
            this.PrixAchat = pa;
            this.Unite = u;
            this.QuantiteStock = q;
            this.DateAjout = DateTime.Now;
            this.IdCat = idCat;
        }
        public Produit(int id,String n, int pv, int pa, string u, int q,DateTime d,int idCat,string nomcat)
        {
            this.IdProduit = id;
            this.NomProduit = n;
            this.PrixVente = pv;
            this.PrixAchat = pa;
            this.Unite = u;
            this.QuantiteStock = q;
            this.DateAjout = d;
            this.IdCat = idCat;
            this.NomCategorie = nomcat;
        }
        public Produit(String n, int pv, int pa, string u, int q, DateTime d,int id)
        {
            this.NomProduit = n;
            this.PrixVente = pv;
            this.PrixAchat = pa;
            this.Unite = u;
            this.QuantiteStock = q;
            this.DateAjout = d;
            this.IdCat = id;
        }
    }
}

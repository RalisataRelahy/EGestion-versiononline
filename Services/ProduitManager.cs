using EGestion.Models;
using Npgsql;
using System;

namespace EGestion.Services
{
    public class ProduitManager
    {
        Database db = new Database();
        
        public ProduitManager(){}

        public void AddProduct(Produit newProduit)
        {
            var produits = ListerProduit();

            bool exists = false;

            foreach (var p in produits)
            {
                if (p.NomProduit.ToLower() == newProduit.NomProduit.ToLower()
                    && p.PrixAchat == newProduit.PrixAchat
                    && p.PrixVente == newProduit.PrixVente)
                {
                    exists = true;
                    break; // ⚡ très important : dès qu’on trouve, on arrête !
                }
            }

            using (var conn = db.GetConnection())
            {
                if (exists)
                {
                    // Si le produit existe, on augmente le stock
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE produits SET quantitestock = quantitestock + @q, dateajout=@d WHERE nomproduit = @n", conn))
                    {
                        cmd.Parameters.AddWithValue("n", newProduit.NomProduit.ToLower());
                        cmd.Parameters.AddWithValue("q", newProduit.QuantiteStock);
                        cmd.Parameters.AddWithValue("d", newProduit.DateAjout);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Sinon, on insère un nouveau produit
                    using (var cmd = new NpgsqlCommand(
                        "INSERT INTO produits (nomproduit, prixvente, prixachat, unite, quantitestock,idcat) VALUES (@n, @pv, @pa, @u, @q,@ic)", conn))
                    {
                        cmd.Parameters.AddWithValue("n", newProduit.NomProduit.ToLower());
                        cmd.Parameters.AddWithValue("pv", newProduit.PrixVente);
                        cmd.Parameters.AddWithValue("pa", newProduit.PrixAchat);
                        cmd.Parameters.AddWithValue("u", newProduit.Unite);
                        cmd.Parameters.AddWithValue("q", newProduit.QuantiteStock);
                        cmd.Parameters.AddWithValue("ic", newProduit.IdCat);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public List<Categorie> ListerCategorie()
        {
            List<Categorie> cat = new List<Categorie>();
            using (var conn = db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "SELECT idcat, nomcategorie FROM categorie", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var cats = new Categorie(
                        reader.GetInt32(0),            // IdProduit
                        reader.GetString(1)           // NomProduit           //categorie
                    );
                    cat.Add(cats);
                }
            }
            return cat;
        }
        public List<Produit> ListerProduit()
        {
            var produits = new List<Produit>();

            using (var conn = db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                @"SELECT p.idproduit, p.nomproduit, p.prixvente, p.prixachat, p.unite, p.quantitestock, p.dateajout,
       c.idCat, c.nomcategorie
FROM produits p
LEFT JOIN categorie c ON p.idCat = c.idCat;
", conn))

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var np = new Produit(
                        reader.GetInt32(0),            // IdProduit
                        reader.GetString(1),           // NomProduit
                        reader.GetInt32(2),            // PrixVente
                        reader.GetInt32(3),            // PrixAchat
                        reader.GetString(4),           // Unite
                        reader.GetInt32(5),            // QuantiteStock
                        reader.GetDateTime(6),          // DateAjout
                        reader.GetInt32(7),
                        reader.GetString(8)//categorie
                    );
                    produits.Add(np);
                }
            }

            return produits;
        }
        public void SupprimerProduit(int idProduit)
        {
            using (var conn = db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "DELETE FROM produits WHERE idproduit=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", idProduit);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                    Console.WriteLine("Produit supprimé avec succès !");
                else
                    Console.WriteLine("Produit non trouvé.");
            }
        }
        public void VendreProduit(int id, int q)
        {
            using (var conn = db.GetConnection())
            using (var cmd = new NpgsqlCommand(
                "UPDATE products SET quantitestock = quantitestock - @qt WHERE idproduit = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@qt", q);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                    Console.WriteLine("Quantité mise à jour avec succès !");
                else
                    Console.WriteLine("Produit non trouvé.");
            }
        }


    }
}

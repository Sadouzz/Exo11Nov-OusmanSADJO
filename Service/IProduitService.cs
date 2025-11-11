using System.Collections.Generic;
using Entity;

namespace Service
{
    public interface IProduitService
    {
        void AjouterProduit(int id, string libelle, double prix, int qteStock, Categorie categorie);
        List<Produit> ListerProduits();
        List<Produit> ListerProduitsParCategorie(Categorie categorie);
        Produit? ProduitLePlusCher();
    }
}

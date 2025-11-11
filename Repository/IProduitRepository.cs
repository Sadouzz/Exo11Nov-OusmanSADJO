using System.Collections.Generic;
using Entity;

namespace Repository
{
    public interface IProduitRepository
    {
        void Ajouter(Produit produit);
        List<Produit> Lister();
        List<Produit> ListerParCategorie(Categorie categorie);
        Produit? ProduitLePlusCher();
    }
}

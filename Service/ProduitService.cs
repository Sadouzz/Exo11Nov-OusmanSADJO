using System.Collections.Generic;
using Entity;
using Repository;

namespace Service
{
    public class ProduitService : IProduitService
    {
        private readonly IProduitRepository repository;

        public ProduitService(IProduitRepository repository)
        {
            this.repository = repository;
        }

        public void AjouterProduit(int id, string libelle, double prix, int qteStock, Categorie categorie)
        {
            var produit = new Produit(id, libelle, prix, qteStock, categorie);
            repository.Ajouter(produit);
        }

        public List<Produit> ListerProduits()
        {
            return repository.Lister();
        }

        public List<Produit> ListerProduitsParCategorie(Categorie categorie)
        {
            return repository.ListerParCategorie(categorie);
        }

        public Produit? ProduitLePlusCher()
        {
            return repository.ProduitLePlusCher();
        }
    }
}

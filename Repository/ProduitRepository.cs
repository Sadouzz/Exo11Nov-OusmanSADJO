using Entity;

namespace Repository
{
    public class ProduitRepository : IProduitRepository
    {
        private List<Produit> produits = new();

        public void Ajouter(Produit produit)
        {
            produits.Add(produit);
        }

        public List<Produit> Lister()
        {
            return produits;
        }

        public List<Produit> ListerParCategorie(Categorie categorie)
        {
            return produits.Where(p => p.Categorie.Id == categorie.Id).ToList();
        }

        public Produit? ProduitLePlusCher()
        {
            if (produits.Count == 0) return null;
            return produits.OrderByDescending(p => p.Prix).FirstOrDefault();
        }
    }
}

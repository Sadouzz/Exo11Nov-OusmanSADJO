using System.Collections.Generic;
using Entity;

namespace Repository
{
    public class CategorieRepository : ICategorieRepository
    {
        private List<Categorie> categories = new();

        public void Ajouter(Categorie categorie)
        {
            categories.Add(categorie);
        }

        public List<Categorie> Lister()
        {
            return categories;
        }

        public Categorie? TrouverParId(int id)
        {
            return categories.Find(c => c.Id == id);
        }
    }
}

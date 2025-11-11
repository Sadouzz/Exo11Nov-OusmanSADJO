using System.Collections.Generic;
using Entity;
using Repository;

namespace Service
{
    public class CategorieService : ICategorieService
    {
        private readonly ICategorieRepository repository;

        public CategorieService(ICategorieRepository repository)
        {
            this.repository = repository;
        }

        public void AjouterCategorie(int id, string libelle)
        {
            repository.Ajouter(new Categorie(id, libelle));
        }

        public List<Categorie> ListerCategories()
        {
            return repository.Lister();
        }

        public Categorie? TrouverCategorie(int id)
        {
            return repository.TrouverParId(id);
        }
    }
}

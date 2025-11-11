using Entity;

namespace Service
{
    public interface ICategorieService
    {
        void AjouterCategorie(int id, string libelle);
        List<Categorie> ListerCategories();
        Categorie? TrouverCategorie(int id);
    }
}

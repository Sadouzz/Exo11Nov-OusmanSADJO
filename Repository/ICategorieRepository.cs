using Entity;

namespace Repository
{
    public interface ICategorieRepository
    {
        void Ajouter(Categorie categorie);
        List<Categorie> Lister();
        Categorie? TrouverParId(int id);
    }
}

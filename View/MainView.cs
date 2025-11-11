using System;
using Service;
using Entity;

namespace View
{
    public class MainView
    {
        private readonly ICategorieService categorieService;
        private readonly IProduitService produitService;

        public MainView(ICategorieService catService, IProduitService prodService)
        {
            categorieService = catService;
            produitService = prodService;
        }

        public void Menu()
        {
            int choix;
            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Ajouter Catégorie");
                Console.WriteLine("2. Lister Catégories");
                Console.WriteLine("3. Ajouter Produit");
                Console.WriteLine("4. Lister Produits");
                Console.WriteLine("5. Lister Produits par Catégorie");
                Console.WriteLine("6. Produit le plus cher");
                Console.WriteLine("7. Quitter");
                Console.Write("Votre choix : ");

                int.TryParse(Console.ReadLine(), out choix);

                switch (choix)
                {
                    case 1: AjouterCategorie(); break;
                    case 2: ListerCategories(); break;
                    case 3: AjouterProduit(); break;
                    case 4: ListerProduits(); break;
                    case 5: ListerParCategorie(); break;
                    case 6: ProduitLePlusCher(); break;
                }

            } while (choix != 7);
        }

        private void AjouterCategorie()
        {
            Console.Write("Id catégorie : ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Libellé : ");
            string libelle = Console.ReadLine()!;
            categorieService.AjouterCategorie(id, libelle);
            Console.WriteLine("✅ Catégorie ajoutée !");
        }

        private void ListerCategories()
        {
            Console.WriteLine("\n--- Catégories ---");
            foreach (var c in categorieService.ListerCategories())
                Console.WriteLine(c);
        }

        private void AjouterProduit()
        {
            Console.Write("Id produit : ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Libellé : ");
            string libelle = Console.ReadLine()!;
            Console.Write("Prix : ");
            double prix = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Quantité en stock : ");
            int qte = int.Parse(Console.ReadLine() ?? "0");

            ListerCategories();
            Console.Write("Id catégorie : ");
            int idCat = int.Parse(Console.ReadLine() ?? "0");
            var cat = categorieService.TrouverCategorie(idCat);

            if (cat == null)
            {
                Console.WriteLine("❌ Catégorie introuvable !");
                return;
            }

            produitService.AjouterProduit(id, libelle, prix, qte, cat);
            Console.WriteLine("✅ Produit ajouté !");
        }

        private void ListerProduits()
        {
            Console.WriteLine("\n--- Produits ---");
            foreach (var p in produitService.ListerProduits())
                Console.WriteLine(p);
        }

        private void ListerParCategorie()
        {
            ListerCategories();
            Console.Write("Id catégorie : ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            var cat = categorieService.TrouverCategorie(id);
            if (cat == null)
            {
                Console.WriteLine("❌ Catégorie inexistante !");
                return;
            }

            Console.WriteLine($"\nProduits de la catégorie {cat.Libelle}:");
            foreach (var p in produitService.ListerProduitsParCategorie(cat))
                Console.WriteLine(p);
        }

        private void ProduitLePlusCher()
        {
            var p = produitService.ProduitLePlusCher();
            if (p == null)
                Console.WriteLine("❌ Aucun produit trouvé !");
            else
                Console.WriteLine($"💰 Produit le plus cher : {p.Libelle} ({p.Prix} FCFA)");
        }
    }
}

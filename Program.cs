using Repository;
using Service;
using View;


var catRepo = new CategorieRepository();
var prodRepo = new ProduitRepository();

var catService = new CategorieService(catRepo);
var prodService = new ProduitService(prodRepo);

var view = new MainView(catService, prodService);
view.Menu();
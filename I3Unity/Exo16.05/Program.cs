//Exercise sur les structures et méthodes:
//Créer un programme qui permet la gestioh d'un inventaire. Un inventaire est une structure disposant d'une dictionnaire d'item. Le dictionnaire possède comme clefs/valeur: {nomItem: string, quantite; int}. Vous devez éaliser un CRUD (Create, Read, Update, Delete) sur l'ensemble du dictionnaire.
using Program (2),




Inventory inv = new();

inv.Create("potion", 40);
inv.Create("cookie", 100);
inv.Create("cochon", 1);

inv.Update("cookie", -15);
inv.Update("potion", -1);
inv.Update("cochon", 1);

int numCochons = inv.Read("cochon");
Console.WriteLine($"Nous avons {numCochons} cochons.");

inv.Delete("cookie");
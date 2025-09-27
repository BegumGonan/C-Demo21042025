using DemoMethodes.Models;

//1
Demo demo = new Demo();
demo.DireBonjour();
Console.WriteLine($"---------");

//2
string bonjour = demo.RecupererDireBonjour();
Console.WriteLine($"{bonjour}");
Console.WriteLine(demo.RecupererDireBonjour());
Console.WriteLine($"---------");

//3
double resultat1 = demo.Addition(3.2, 9.1);
Console.WriteLine($"{3.2} + {9.1} = {resultat1}");
Console.WriteLine($"---------");

//4
Demo? demo2 = null;

//Fonctionnera mais n'exécutera pas la ligne
demo2?.DireBonjour(); //Version courte (sucre syntaxique)
if (demo2 != null) ((Demo)demo2).DireBonjour(); //Version longue

//Fonctionnera et exécutera la ligne
demo2 = new Demo();
demo2?.DireBonjour();
Console.WriteLine($"---------");

//5
double resultat2 = demo.Addition(b: 4, a: 5);
Console.WriteLine($"---------");

//6
demo.DireBonjourA("Estelle", "Manon");
demo.DireBonjourA("Begüm");
Console.WriteLine($"---------");

//7.1
int maValeur = 0;
Console.WriteLine($"[PP] Valeur: {maValeur}");
demo.PassageParValeur(maValeur);
Console.WriteLine($"[PP] Valeur: {maValeur}");
Console.WriteLine($"---------");

//7.2
object[] obj1 = [0];
Console.WriteLine($"[PP] Valeur: {obj1[0]}");
demo.PassageParReference(obj1);
Console.WriteLine($"[PP] Valeur: {obj1[0]}");
Console.WriteLine($"---------");
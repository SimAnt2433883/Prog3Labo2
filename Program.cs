using Labo2;
using System.ComponentModel.Design;
using System.Net;


internal class Program
{
    private static void FaireInventaire(List<Produit> produits)
    {
        var (nourritures, boissons, boissonsChaudes, boissonsCafeine, nourrituresSansGluten, nourrituresVegan, combinaisons) = FaireRequetesLinq(produits);


        List<string> combinaisonsString = [.. from combinaison in combinaisons
                                              select combinaison.Item1.ToString() + " avec " + combinaison.Item2.ToString()];
        var inventaire = new List<(string header, IEnumerable<object> liste)>
        {
            ("Nourritures", nourritures),
            ("Boissons", boissons),
            ("Boissons chaudes", boissonsChaudes),
            ("Boissons caféinées", boissonsCafeine),
            ("Nourritures sans gluten", nourrituresSansGluten),
            ("Nourritures véganes", nourrituresVegan),
            ("Combinaisons", combinaisonsString)
        };

        foreach (var (header, liste) in inventaire)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"=== {header} ===");
            Console.ForegroundColor = ConsoleColor.White;

            foreach (var element in liste)
                Console.WriteLine(element);
            Console.WriteLine();
        }

        AttendreEntree();
    }

    private static void AttendreEntree()
    {
        Console.Write("Appuyez sur une touche pour continuer: ");
        Console.ReadKey();
        Console.Clear();
    }

    private static async Task ServirClients(List<Produit> produits, List<byte> choixClients)
    {
        if (choixClients.Count > 0)
        {
            double montantTotal = 0;
            List<Task> commandes = [];

            for (byte i = 0; i < choixClients.Count; i++)
            {
                string numCommande = "Com" + (i + 1).ToString("D3");

                List<Produit> produitsChoisis = [];
                for (byte nbProd = 0; nbProd < choixClients[i]; nbProd++)
                    produitsChoisis.Add(produits[Utils.random.Next(produits.Count)]);

                Commande commande = new(produitsChoisis);

                string produitsTexte = string.Join(", ", produitsChoisis.Select(p => p.Nom));
                Console.WriteLine($"({numCommande}) Un client commande: {produitsTexte}.");

                commandes.Add(Task.Run(() => commande.Preparer(numCommande)));
                montantTotal += commande.Prix;
            }

            await Task.WhenAll(commandes);

            Console.WriteLine("\nMerci d'avoir travaillé au Café Chez Gino !");
            Console.WriteLine($"Aujourd'hui, le café a fait {montantTotal:F2}$!");
        }
        else
            Console.WriteLine("Aucun client à servir!");
        AttendreEntree();
    }

    private static (
        List<Nourriture> Nourritures,
        List<Boisson> Boissons,
        List<Boisson> BoissonsChaudes,
        List<Boisson> BoissonsCafeine,
        List<Nourriture> NourrituresSansGluten,
        List<Nourriture> NourrituresVegan,
        List<(Nourriture, Boisson)> Combinaisons
    ) FaireRequetesLinq(List<Produit> produits)
    {
        List<Nourriture> nourritures = [.. from produit in produits
                                          where produit is Nourriture
                                          select (Nourriture)produit];

        List<Boisson> boissons = [.. from produit in produits
                                     where produit is Boisson
                                     select (Boisson)produit];

        List<Boisson> boissonsChaudes = [.. from boisson in boissons
                                            where boisson.BoissonChaude
                                            select boisson];

        List<Boisson> boissonsCafeine = [.. from boisson in boissons
                                            where boisson.Ingredients.Any(ingredient => ingredient.ContientCafeine)
                                            select boisson];

        List<Nourriture> nourrituresSansGluten = [.. from nourriture in nourritures
                                                     where nourriture.Ingredients.All(ingredient => ingredient.SansGluten)
                                                     select nourriture];

        List<Nourriture> nourrituresVegan = [.. from nourriture in nourritures
                                                where nourriture.Ingredients.All(ingredient => ingredient.Vegan)
                                                select nourriture];

        List<(Nourriture, Boisson)> combinaisons = [.. from nourriture in nourritures
                                                       from boisson in boissons
                                                       where !nourriture.Collation
                                                       select (nourriture, boisson)];

        return (nourritures, boissons, boissonsChaudes, boissonsCafeine, nourrituresSansGluten, nourrituresVegan, combinaisons);
    }

    private static List<Produit> CreerProduits()
    {
        // Création des ingrédients
        Ingredient cafe = new("café", true, true, true);
        Ingredient farine = new("farine", false, true, false);
        Ingredient oeuf = new("oeuf", false, false, true);
        Ingredient eau = new("eau", false, true, true);
        Ingredient fruit = new("fruit", false, true, true);
        Ingredient beurre = new("beurre", false, false, true);
        Ingredient patate = new("patate", false, true, true);
        Ingredient the = new("thé", true, true, true);

        Ingredient toast = new("toast", false, true, false);
        Ingredient pomme = new("pomme", false, true, true);

        // Produits
        return
        [
            new Nourriture("Croissant", 2.49, 0, false, [farine, beurre]),
            new Nourriture("Muffin aux fruits", 1.99, 0, true, [farine, fruit]),
            new Nourriture("Sandwich déjeuner", 4.79, 3, false, [farine, beurre, oeuf]),
            new Nourriture("Patates déjeuner", 1.99, 2, true, [patate]),

            new Nourriture("Toast au beurre", 0.99, 0, false, [toast, beurre]),
            new Nourriture("Omelette", 0.99, 0, false, [oeuf, beurre, farine]),

            new Boisson("Chocolat chaud", 2.49, 0, true, [eau]),
            new Boisson("Latté", 4.29, 2, true, [eau, cafe]),
            new Boisson("Espresso", 1.79, 0, true, [eau, cafe]),
            new Boisson("Thé glacé maison", 2.49, 0, false, [eau, the, fruit]),
            new Boisson("Jus de fruits", 1.49, 0, false, [fruit]),

            new Boisson("Jus de pomme", 1.49, 0, false, [pomme, eau]),
            new Boisson("Shake de proteines", 4.89, 3, false, [oeuf, eau]),
        ];
    }

    private static async Task AfficherMenuChoix(List<byte> choixClients, List<Produit> produits)
    {
        bool sortieProgramme = false;
        do
        {
            Console.WriteLine($"Bienvenue au Café Chez Gino !\n" +
                              $"Vous avez {choixClients.Count} clients a servir.");

            bool valide = true;
            string choix;
            do
            {
                if (!valide)
                    Console.WriteLine("ENTREZ UN CHOIX VALIDE");
                Console.WriteLine("Que voulez-vous faire?\n" +
                                  "(SC) Servir les clients.\n" +
                                  "(VI) Vérifier l'inventaire.\n" +
                                  "(QT) Quitter le programme");
                choix = Console.ReadLine() ?? "";
                Console.Clear();
                choix = choix.ToUpper().Trim();
                valide = choix == "SC" || choix == "VI" || choix == "QT";
            } while (!valide);

            switch (choix)
            {
                case "SC":
                    await ServirClients(produits, choixClients);
                    choixClients = [];
                    break;
                case "VI":
                    FaireInventaire(produits);
                    break;
                case "QT":
                default:
                    sortieProgramme = true;
                    break;
            }
        } while (!sortieProgramme);
    }
    public static async Task Main(string[] _)
    {
        Console.ForegroundColor = ConsoleColor.White;

        // Correspond a combien d'articles le client veut
        List<byte> choixClients = [];
        for (byte i = 0; i < Utils.random.Next(5, 100); i++)
            choixClients.Add((byte)Utils.random.Next(1, 4));

        List<Produit> produits = CreerProduits();

        await AfficherMenuChoix(choixClients, produits);

        Console.WriteLine("Merci d'avoir utilisé ce programme.");
    }
}

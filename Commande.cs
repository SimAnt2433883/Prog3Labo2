using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labo2
{
    public class Commande
    {
        private readonly List<Produit> produits;

        public List<Produit> Produits { get => produits; }
        public double Prix
        {
            get
            {
                double total = 0;
                foreach (Produit produit in produits)
                    total += produit.Prix;
                return total;
            }
        }

        public Commande(List<Produit> produits)
        {
            this.produits = produits;
        }

        public async Task Preparer(string numCommande)
        {
            lock (Console.Out)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"C'est le début de la préparation de {numCommande}!");
                Console.ForegroundColor = ConsoleColor.White;
            }

            string produitsTexte = "";
            List<Task> tasks = [];

            foreach (Produit produit in Produits)
            {
                produitsTexte += produit.Nom + ", ";
                tasks.Add(produit.Preparer(numCommande));
            }

            await Task.WhenAll(tasks);

            await FairePayer(numCommande);
        }

        protected async Task FairePayer(string numCommande)
        {
            lock (Console.Out)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"La commande {numCommande} est prête. ({Prix:F2}$)");
                Console.ForegroundColor = ConsoleColor.White;
            }
            await Task.Delay((int)(1000 * (1 / Utils.MULTI_VITESSE)));
        }
    }
}

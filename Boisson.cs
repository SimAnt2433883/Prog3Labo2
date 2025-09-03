using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labo2
{
    public class Boisson : Produit
    {
        private readonly bool boissonChaude;

        public bool BoissonChaude { get => boissonChaude; }

        public Boisson(string nom, double prix, byte tempsPreparationSuppEnSec, bool boissonChaude, List<Ingredient> ingredients)
            : base(nom, prix, tempsPreparationSuppEnSec, ingredients)
        {
            this.boissonChaude = boissonChaude;
        }

        public override async Task<Produit> Preparer(string numCommande)
        {
            await base.Preparer(numCommande);

            if (boissonChaude)
                await ChaufferEau(numCommande);

            foreach (Ingredient ingredient in Ingredients)
                if (ingredient.ContientCafeine)
                {
                    Console.WriteLine($"({numCommande}) Infusion de {Nom}...");
                    await Task.Delay((int)(5000 * (1 / Utils.MULTI_VITESSE)));
                    break;
                }

            Console.WriteLine($"({numCommande}) {Nom} est versé dans une tasse...");
            await Task.Delay((int)(1000 * (1 / Utils.MULTI_VITESSE)));

            await Dressage(numCommande);

            return this;
        }

        private async Task ChaufferEau(string numCommande)
        {
            Console.WriteLine($"({numCommande}) L'eau pour {Nom} est en train de chauffer...");
            await Task.Delay(Utils.random.Next(5, 11) * (int)(1000 * (1 / Utils.MULTI_VITESSE)));
            Console.WriteLine($"({numCommande}) L'eau pour {Nom} est prête!");
        }

        public override async Task Dressage(string numCommande)
        {
            if (TempsPreparationSuppEnSec > 0)
                await Task.Delay(TempsPreparationSuppEnSec * (int)(1000 * (1 / Utils.MULTI_VITESSE)));
        }
    }
}

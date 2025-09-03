using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Labo2
{
    public class Nourriture : Produit
    {
        private readonly bool collation;

        public bool Collation { get => collation; }

        public Nourriture(string nom, double prix, byte tempsPreparationSuppEnSec, bool collation, List<Ingredient> ingredients)
            : base(nom, prix, tempsPreparationSuppEnSec, ingredients)
        {
            this.collation = collation;
        }

        public async override Task<Produit> Preparer(string numCommande)
        {
            await Task.WhenAll([Task.Delay((int)(1000 * (1 / Utils.MULTI_VITESSE))), base.Preparer(numCommande)]);
            Console.WriteLine($"({numCommande}) {Nom} est mis dans l'assiette...");
            await Task.Delay((int)(1000 * (1 / Utils.MULTI_VITESSE)));

            await Task.WhenAll([Cuisson(numCommande), Dressage(numCommande)]);

            return this;
        }

        private async Task Cuisson(string numCommande)
        {
            if (TempsPreparationSuppEnSec >= 3)
            {
                Console.WriteLine($"({numCommande}) {Nom} est en cuisson...");
                await Task.Delay((int)(2000 * (1 / Utils.MULTI_VITESSE)));
            }
        }

        public override async Task Dressage(string numCommande)
        {
            if (TempsPreparationSuppEnSec == 1)
            {
                Console.WriteLine($"({numCommande}) Le dressage de {Nom} est en cours...");
                await Task.Delay((int)(1000 * (1 / Utils.MULTI_VITESSE)));
            }
            else if (TempsPreparationSuppEnSec > 2)
            {
                Console.WriteLine($"({numCommande}) Le dressage de {Nom} est en cours...");
                await Task.Delay((TempsPreparationSuppEnSec - 2) * (int)(1000 * (1 / Utils.MULTI_VITESSE)));
            }
        }
    }
}

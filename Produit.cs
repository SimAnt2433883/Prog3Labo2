using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labo2
{
    public abstract class Produit
    {
        private readonly string nom;
        private readonly double prix;
        private readonly byte tempsPreparationSuppEnSec;
        private readonly List<Ingredient> ingredients;

        public string Nom { get => nom; }
        public double Prix { get => prix; }
        public byte TempsPreparationSuppEnSec { get => tempsPreparationSuppEnSec; }
        public List<Ingredient> Ingredients { get => ingredients; }

        public Produit(string nom, double prix, byte tempsPreparationSuppEnSec, List<Ingredient> ingredients)
        {
            this.nom = nom;
            this.prix = prix;
            this.tempsPreparationSuppEnSec = tempsPreparationSuppEnSec;
            this.ingredients = ingredients;
        }

        virtual public async Task<Produit> Preparer(string numCommande)
        {
            await Task.Delay((int)(1000 * (1 / Utils.MULTI_VITESSE)));
            return this;
        }

        public virtual async Task Dressage(string numCommande)
        {
            await Task.Delay((int)(1000 * (1 / Utils.MULTI_VITESSE)));
        }

        public override string ToString()
        {
            return $"{Nom}";
        }
    }
}

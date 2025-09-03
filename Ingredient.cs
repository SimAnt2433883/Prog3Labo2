using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labo2
{
    public class Ingredient
    {
        private readonly string nom;
        private readonly bool contientCafeine;
        private readonly bool vegan;
        private readonly bool sansGluten;

        public string Nom { get => nom; }
        public bool ContientCafeine { get => contientCafeine; }
        public bool Vegan { get => vegan; }
        public bool SansGluten { get => sansGluten; }

        public Ingredient(string nom, bool contientCafeine, bool vegan, bool sansGluten)
        {
            this.nom = nom;
            this.contientCafeine = contientCafeine;
            this.vegan = vegan;
            this.sansGluten = sansGluten;
        }

        public override string ToString()
        {
            return $"Nom de l'ingrédient: {Nom}\n" +
                   $"Contient de la caféine: {(ContientCafeine ? "Oui" : "Non")}\n" +
                   $"Végan: {(Vegan ? "Oui" : "Non")}\n" +
                   $"Sans gluten: {(SansGluten ? "Oui" : "Non")}\n";
        }
    }
}

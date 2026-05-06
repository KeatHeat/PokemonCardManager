using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardDatabase
{
    public class PokemonCard : Card
    {
        public int HP { get; set; }
        public string Type { get; set; }
        public string Attack1Name { get; set; }
        public string Attack1Damage { get; set; }
        public string Attack1Cost { get; set; }
        public string Attack1Desc { get; set; }

        public string Attack2Name { get; set; }
        public string Attack2Damage { get; set; }
        public string Attack2Cost { get; set; }
        public string Attack2Desc { get; set; }

        public string Weakness { get; set; }
        public string WeaknessAmount { get; set; }

        public string Resistance { get; set; }
        public string ResistanceAmount { get; set; }

        public int RetreatCost { get; set; }

        public bool HasRuleBox { get; set; }

        public override string GetDisplayText()
        {
            return $"{Name} - HP: {HP} - {Type}";
        }
    }
}

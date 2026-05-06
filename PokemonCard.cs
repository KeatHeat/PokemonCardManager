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

        public List<Attack> Attacks { get; set; } = new List<Attack>();

        public override string GetDisplayText()
        {
            return $"{Name} - HP: {HP} - {Type}";
        }
    }
}

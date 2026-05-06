using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardDatabase
{
    public abstract class Card
    {
        public string Name { get; set; }
        public string Set { get; set; }
        public string CardNumber { get; set; }
        public string Rarity { get; set; }

        public string ImagePath { get; set; }

        public abstract string GetDisplayText();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardDatabase
{
    public class Attack
    {
        public string Name { get; set; }
        public string Damage { get; set; }
        public string Cost { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Damage})";
        }
    }
}

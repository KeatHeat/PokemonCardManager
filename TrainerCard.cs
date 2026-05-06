using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardDatabase
{
    public class TrainerCard : Card
    {
        public string EffectText { get; set; }

        public override string GetDisplayText()
        {
            return $"{Name} - Trainer Card";
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace PokemonCardManager
{
    public class CardDataLoader
    {
        private List<JObject> allCards = new List<JObject>();

        public CardDataLoader()
        {
            LoadCards();
        }

        private void LoadCards()
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "CardData");

            if (!Directory.Exists(folderPath))
            {
                throw new Exception("CardData folder not found.");
            }

            foreach (var file in Directory.GetFiles(folderPath, "*.json"))
            {
                string json = File.ReadAllText(file);

                //Parse as ARRAY
                JArray data = JArray.Parse(json);

                foreach (var item in data)
                {
                    if (item is JObject card)
                    {
                        allCards.Add(card);
                    }
                }
            }
        }

        //Search by Pokémon name
        public List<JObject> SearchCards(string name)
        {
            return allCards
                .Where(card =>
                    card["name"] != null &&
                    card["name"].ToString().ToLower().Contains(name.ToLower()))
                .ToList();
        }

        //Get exact match
        public JObject GetExactCard(string name)
        {
            return allCards
                .FirstOrDefault(card =>
                    card["name"] != null &&
                    card["name"].ToString().Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
using Newtonsoft.Json.Linq;
using PokemonCardManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;

namespace CardDatabase
{
    public partial class Form1 : Form
    {
        CardManager manager = new CardManager();
        string currentImagePath = "";
        CardDataLoader dataLoader = new CardDataLoader();
        List<JObject> searchResults = new List<JObject>();
        JObject selectedJsonCard = null;
        bool isOpeningDetail = false;

        public Form1()
        {
            InitializeComponent();
            lvCards.SmallImageList = imageList1;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlUpload);
        }

        private void btnCardList_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlCardList);

            lvCards.Items.Clear();
            imageList1.Images.Clear();
            RefreshCardList();

            var cards = manager.GetAllCards();

            for (int i = 0; i < cards.Count; i++)
            {
                Card card = cards[i];

                // Load image
                if (!string.IsNullOrEmpty(card.ImagePath) && System.IO.File.Exists(card.ImagePath))
                {
                    imageList1.Images.Add(Image.FromFile(card.ImagePath));
                }
                else
                {
                    imageList1.Images.Add(new Bitmap(100, 140)); // blank fallback
                }

                // Create row
                ListViewItem item = new ListViewItem(card.Name);

                if (card is PokemonCard p)
                {
                    item.SubItems.Add(p.HP.ToString());
                    item.SubItems.Add(p.Type);
                }
                else
                {
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                }

                item.SubItems.Add(card.Set);
                item.SubItems.Add(card.CardNumber);

                item.ImageIndex = i;

                lvCards.Items.Add(item);
            }
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }
        private void btnAddCard_Click(object sender, EventArgs e)
        {
            if (selectedJsonCard == null)
            {
                MessageBox.Show("No card selected.");
                return;
            }

            PokemonCard card = new PokemonCard
            {
                Name = selectedJsonCard["name"]?.ToString(),
                HP = int.TryParse(selectedJsonCard["hp"]?.ToString(), out int hp) ? hp : 0,
                Type = selectedJsonCard["types"]?[0]?.ToString(),
                Set = selectedJsonCard["id"]?.ToString(),
                CardNumber = selectedJsonCard["number"]?.ToString(),
                ImagePath = currentImagePath
            };

            // -------------------------
            // ATTACKS
            // -------------------------
            var attacks = selectedJsonCard["attacks"];

            if (attacks != null && attacks.Count() > 0)
            {
                var atk1 = attacks[0];
                card.Attack1Name = atk1["name"]?.ToString();
                card.Attack1Damage = atk1["damage"]?.ToString();
                card.Attack1Desc = atk1["text"]?.ToString();
                card.Attack1Cost = atk1["cost"] != null ? string.Join(", ", atk1["cost"]) : "";
            }

            if (attacks != null && attacks.Count() > 1)
            {
                var atk2 = attacks[1];
                card.Attack2Name = atk2["name"]?.ToString();
                card.Attack2Damage = atk2["damage"]?.ToString();
                card.Attack2Desc = atk2["text"]?.ToString();
                card.Attack2Cost = atk2["cost"] != null ? string.Join(", ", atk2["cost"]) : "";
            }

            // -------------------------
            // WEAKNESS
            // -------------------------
            var weaknesses = selectedJsonCard["weaknesses"];
            if (weaknesses != null && weaknesses.Count() > 0)
            {
                card.Weakness = weaknesses[0]?["type"]?.ToString();
                card.WeaknessAmount = weaknesses[0]?["value"]?.ToString();
            }

            // -------------------------
            // RESISTANCE
            // -------------------------
            var resistances = selectedJsonCard["resistances"];
            if (resistances != null && resistances.Count() > 0)
            {
                card.Resistance = resistances[0]?["type"]?.ToString();
                card.ResistanceAmount = resistances[0]?["value"]?.ToString();
            }

            // -------------------------
            // RETREAT COST
            // -------------------------
            var retreat = selectedJsonCard["retreatCost"];
            card.RetreatCost = retreat != null ? retreat.Count() : 0;

            // -------------------------
            // RULE BOX
            // -------------------------
            var rules = selectedJsonCard["rules"];
            card.HasRuleBox = (rules != null && rules.Count() > 0);

            manager.AddCard(card);

            MessageBox.Show("Card added!");
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                currentImagePath = ofd.FileName;
                picCard.Image = Image.FromFile(currentImagePath);

                string text = ExtractTextFromImage(currentImagePath);
                string cardName = ExtractCardName(text);

                if (string.IsNullOrWhiteSpace(cardName) || cardName.Length < 3)
                {
                    lstResults.Visible = false;
                    lblNotFound.Text = "Card name could not be detected";
                    lblNotFound.Visible = true;
                    return;
                }

                MessageBox.Show("Detected Name: " + cardName);

                var results = dataLoader.SearchCards(cardName);

                //Handle results vs no results
                if (results.Count > 0)
                {
                    PopulateResultsList(results);
                    lstResults.Visible = true;
                    lblNotFound.Visible = false;
                }
                else
                {
                    lstResults.Visible = false;
                    lblNotFound.Text = $"No results found for '{cardName}'";
                    lblNotFound.Visible = true;
                }
            }
        }
        private void btnGoToList_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlCardList);

            RefreshCardList();
        }
        private void RefreshCardList()
        {
            lvCards.Items.Clear();
            imageList1.Images.Clear();

            var cards = manager.GetAllCards();

            for (int i = 0; i < cards.Count; i++)
            {
                Card card = cards[i];

                if (!string.IsNullOrEmpty(card.ImagePath) && System.IO.File.Exists(card.ImagePath))
                {
                    imageList1.Images.Add(Image.FromFile(card.ImagePath));
                }
                else
                {
                    imageList1.Images.Add(new Bitmap(100, 140));
                }

                ListViewItem item = new ListViewItem(card.Name);

                if (card is PokemonCard p)
                {
                    item.SubItems.Add(p.HP.ToString());
                    item.SubItems.Add(p.Type);
                }
                else
                {
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                }

                item.SubItems.Add(card.Set);
                item.SubItems.Add(card.CardNumber);

                item.ImageIndex = i;

                lvCards.Items.Add(item);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            pnlCardList.Visible = false;
        }
        private string ExtractTextFromImage(string imagePath)
        {
            using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
            using (var img = Pix.LoadFromFile(imagePath))
            using (var page = engine.Process(img))
            {
                return page.GetText();
            }
        }
        private string ExtractCardName(string text)
        {
            string[] lines = text.Split('\n');

            foreach (var line in lines)
            {
                if (line.ToUpper().Contains("HP"))
                {
                    // Remove everything after HP
                    int hpIndex = line.ToUpper().IndexOf("HP");
                    string beforeHP = line.Substring(0, hpIndex);

                    // Remove numbers
                    string cleaned = System.Text.RegularExpressions.Regex.Replace(beforeHP, @"\d+", "");

                    // Remove symbols
                    cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"[^a-zA-Z\s]", "");

                    // Split into words
                    string[] words = cleaned.Split(' ');

                    // Return the longest word (usually the Pokémon name)
                    string bestMatch = "";

                    foreach (var word in words)
                    {
                        if (word.Length > bestMatch.Length)
                        {
                            bestMatch = word;
                        }
                    }

                    return bestMatch.Trim();
                }
            }

            return "";
        }

        private void lvCards_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isOpeningDetail) return;

            if (lvCards.SelectedIndices.Count == 0)
            {
                picPreview.Image = null;
                return;
            }

            int index = lvCards.SelectedIndices[0];

            var cards = manager.GetAllCards();
            var selectedCard = cards[index];

            if (!string.IsNullOrEmpty(selectedCard.ImagePath) &&
                System.IO.File.Exists(selectedCard.ImagePath))
            {
                using (var temp = Image.FromFile(selectedCard.ImagePath))
                {
                    picPreview.Image = new Bitmap(temp);
                }
            }
            else
            {
                picPreview.Image = null;
            }
        }
        private void PopulateResultsList(List<JObject> cards)
        {
            lstResults.Items.Clear();
            searchResults.Clear();

            foreach (var card in cards)
            {
                string name = card["name"]?.ToString();
                string set = card["id"]?.ToString();

                lstResults.Items.Add($"{name} - {set}");
                searchResults.Add(card);
            }
        }
        private void lstResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstResults.SelectedIndex == -1)
                return;

            selectedJsonCard = searchResults[lstResults.SelectedIndex];

            txtCardName.Text = selectedJsonCard["name"]?.ToString();
            txtHP.Text = selectedJsonCard["hp"]?.ToString();
            txtType.Text = selectedJsonCard["types"]?[0]?.ToString();
            txtSets.Text = selectedJsonCard["id"]?.ToString();
            txtCardNumber.Text = selectedJsonCard["number"]?.ToString();

            lstResults.Visible = false;
        }

        private void lvCards_DoubleClick(object sender, EventArgs e)
        {
            isOpeningDetail = true;
            if (lvCards.SelectedIndices.Count == 0)
                return;

            int index = lvCards.SelectedIndices[0];
            var card = manager.GetAllCards()[index] as PokemonCard;

            if (card == null) return;

            ShowPanel(pnlCardDetail);
            isOpeningDetail = false;
            ShowCardDetail(card);
        }
        private void ShowCardDetail(PokemonCard card)
        {
            ShowPanel(pnlCardDetail);

            btnBackFromDetail.Visible = true;

            // Image
            if (!string.IsNullOrEmpty(card.ImagePath) && File.Exists(card.ImagePath))
            {
                using (var temp = Image.FromFile(card.ImagePath))
                {
                    picDetailImage.Image = new Bitmap(temp);
                }
            }

            // Basic Info
            lblDetailName.Text = card.Name;
            lblDetailHP.Text = "HP: " + card.HP;
            lblDetailType.Text = "Type: " + card.Type;
            lblDetailSet.Text = "Set: " + card.Set;
            lblDetailNumber.Text = "Number: " + card.CardNumber;

            // Attacks
            if (!string.IsNullOrWhiteSpace(card.Attack1Name))
            {
                lblAttack1.Text = $"{card.Attack1Name} ({card.Attack1Damage})";
                lblAttack1Desc.Text = card.Attack1Desc;

                lblAttack1.Visible = true;
                lblAttack1Desc.Visible = true;
            }
            else
            {
                lblAttack1.Visible = false;
                lblAttack1Desc.Visible = false;
            }

            // Attack 2
            if (!string.IsNullOrWhiteSpace(card.Attack2Name))
            {
                lblAttack2.Text = $"{card.Attack2Name} ({card.Attack2Damage})";
                lblAttack2Desc.Text = card.Attack2Desc;

                lblAttack2.Visible = true;
                lblAttack2Desc.Visible = true;
            }
            else
            {
                lblAttack2.Visible = false;
                lblAttack2Desc.Visible = false;
            }

            // Weakness / Resistance
            lblWeakness.Text = $"Weakness: {card.Weakness} {card.WeaknessAmount}";
            lblResistance.Text = $"Resistance: {card.Resistance} {card.ResistanceAmount}";

            // Retreat
            lblRetreat.Text = $"Retreat Cost: {card.RetreatCost}";

            // Rule box
            lblRuleBox.Text = card.HasRuleBox ? "Has Rule Box" : "No Rule Box";
        }

        private void btnBackFromDetail_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlCardList);
        }

        private void lblDetailHP_Click(object sender, EventArgs e)
        {

        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            pnlUpload.Visible = false;
        }
        private void ShowPanel(Panel panelToShow)
        {
            pnlUpload.Visible = false;
            pnlCardList.Visible = false;
            pnlCardDetail.Visible = false;

            panelToShow.Visible = true;
        }
    }
}

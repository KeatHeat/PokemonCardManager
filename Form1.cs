using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;
using PokemonCardManager;

namespace CardDatabase
{
    public partial class Form1 : Form
    {
        CardManager manager = new CardManager();
        string currentImagePath = "";
        CardDataLoader dataLoader = new CardDataLoader();

        public Form1()
        {
            InitializeComponent();
            lvCards.SmallImageList = imageList1;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            pnlUpload.Visible = true;
            pnlCardList.Visible = false;
        }

        private void btnCardList_Click(object sender, EventArgs e)
        {
            pnlUpload.Visible = false;
            pnlCardList.Visible = true;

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
            PokemonCard card = new PokemonCard
            {
                Name = txtCardName.Text,
                HP = int.TryParse(txtHP.Text, out int hp) ? hp : 0,
                Type = txtType.Text,
                Set = txtSet.Text,
                CardNumber = txtCardNumber.Text,
                ImagePath = currentImagePath
            };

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

                // OCR
                string text = ExtractTextFromImage(currentImagePath);
                string cardName = ExtractCardName(text);

                MessageBox.Show("Detected Name: " + cardName);
            }
        }
        private void btnGoToList_Click(object sender, EventArgs e)
        {
            pnlUpload.Visible = false;
            pnlCardList.Visible = true;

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
    }
}

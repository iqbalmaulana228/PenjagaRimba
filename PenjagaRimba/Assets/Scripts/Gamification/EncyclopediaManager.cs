using System.Collections.Generic;

namespace PenjagaRimba
{
    /// <summary>Koleksi kartu satwa dan tumbuhan (Ownership and Possession, Curiosity).</summary>
    public class EncyclopediaManager
    {
        public class Card { public string Id, Name, Category, Status, Fact; }

        public readonly List<Card> Cards = new List<Card>
        {
            new Card { Id = "orangutan", Name = "Orangutan", Category = "Satwa", Status = "Kritis (CR)", Fact = "Orangutan menyebarkan biji buah sehingga membantu hutan tumbuh kembali." },
            new Card { Id = "harimau", Name = "Harimau Sumatra", Category = "Satwa", Status = "Kritis (CR)", Fact = "Harimau sumatra hanya hidup di Pulau Sumatra." },
            new Card { Id = "badak", Name = "Badak Jawa", Category = "Satwa", Status = "Kritis (CR)", Fact = "Populasi badak jawa tersisa di Taman Nasional Ujung Kulon." },
            new Card { Id = "cenderawasih", Name = "Cenderawasih", Category = "Satwa", Status = "Dilindungi", Fact = "Cenderawasih dikenal sebagai burung surga dari tanah Papua." },
            new Card { Id = "meranti", Name = "Meranti", Category = "Tumbuhan", Status = "Penyusun hutan", Fact = "Meranti merupakan pohon penyusun utama hutan hujan dataran rendah." },
            new Card { Id = "ulin", Name = "Ulin", Category = "Tumbuhan", Status = "Penyusun hutan", Fact = "Ulin dikenal sebagai kayu besi dari Kalimantan." },
            new Card { Id = "rafflesia", Name = "Rafflesia", Category = "Tumbuhan", Status = "Dilindungi", Fact = "Rafflesia arnoldii memiliki bunga terbesar di dunia." },
            new Card { Id = "gambut", Name = "Lahan Gambut", Category = "Tumbuhan", Status = "Ekosistem", Fact = "Lahan gambut menyimpan karbon dalam jumlah besar." }
        };

        readonly PlayerProfile profile; readonly BadgeSystem badges;
        public EncyclopediaManager(PlayerProfile p, BadgeSystem b) { profile = p; badges = b; }

        public void Bind() { GameEvents.OnAnimalRescued += OnAnimal; }
        public void Unbind() { GameEvents.OnAnimalRescued -= OnAnimal; }

        void OnAnimal(Species s)
        {
            switch (s)
            {
                case Species.Orangutan: Unlock("orangutan"); break;
                case Species.HarimauSumatra: Unlock("harimau"); break;
                case Species.BadakJawa: Unlock("badak"); break;
                case Species.Cenderawasih: Unlock("cenderawasih"); break;
            }
        }

        readonly System.Random rng = new System.Random();

        /// <summary>Fakta acak dari kartu yang sudah terbuka (kotak "Tahukah kamu?").</summary>
        public string RandomUnlockedFact()
        {
            var open = Cards.FindAll(c => profile.Cards.Contains(c.Id));
            return open.Count == 0 ? "Selamatkan satwa atau jawab kuis untuk membuka kartu." : open[rng.Next(open.Count)].Fact;
        }

        public bool IsUnlocked(string id) { return profile.Cards.Contains(id); }

        public void Unlock(string id)
        {
            if (profile.Cards.Contains(id) || !Cards.Exists(c => c.Id == id)) return;
            profile.Cards.Add(id);
            GameEvents.CardUnlocked(id);
            badges.CheckExplorer();
        }
    }
}

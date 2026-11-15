using System.Collections.Generic;

namespace PenjagaRimba
{
    /// <summary>Bank soal contoh. Bank lengkap (minimal 10 soal per wilayah) dimuat dari berkas JSON pada tahap GDD.</summary>
    public static class QuestionBank
    {
        static Question Q(Region r, string text, string[] opt, int correct, string expl, string card)
        {
            return new Question { Region = r, Text = text, Options = opt, Correct = correct, Explanation = expl, CardId = card };
        }

        static readonly List<Question> All = new List<Question>
        {
            Q(Region.Kalimantan, "Peran utama orangutan bagi hutan adalah ...", new[] { "Menyebarkan biji buah", "Menebang pohon tua", "Mengurangi curah hujan", "Mengeringkan tanah" }, 0, "Orangutan menyebarkan biji sehingga hutan tumbuh kembali.", "orangutan"),
            Q(Region.Kalimantan, "Penyebab utama kebakaran lahan gambut adalah ...", new[] { "Hujan deras", "Pembukaan lahan dengan cara dibakar", "Gerhana", "Banjir sungai" }, 1, "Pembakaran untuk membuka lahan mudah menyebar pada gambut yang kering.", "gambut"),
            Q(Region.Kalimantan, "Hutan membantu mengurangi perubahan iklim karena ...", new[] { "Menghasilkan karbon dioksida", "Menyerap dan menyimpan karbon", "Menaikkan suhu", "Menutup sinar matahari seluruhnya" }, 1, "Pohon menyerap karbon dioksida dan menyimpannya pada batang dan tanah.", "meranti"),
            Q(Region.Kalimantan, "Akar pohon pada hutan berfungsi untuk ...", new[] { "Mempercepat longsor", "Meresapkan air dan menahan tanah", "Mengeringkan sungai", "Menambah polusi" }, 1, "Akar menahan tanah serta membantu air meresap sehingga banjir dan longsor berkurang.", "ulin"),
            Q(Region.Kalimantan, "Deforestasi adalah ...", new[] { "Penanaman hutan baru", "Hilangnya tutupan hutan untuk keperluan lain", "Pembibitan tanaman hias", "Penghijauan kota" }, 1, "Deforestasi berarti tutupan hutan hilang karena dialihkan fungsinya.", null),
            Q(Region.Kalimantan, "Dampak pembalakan liar terhadap satwa adalah ...", new[] { "Habitat hilang", "Makanan bertambah", "Populasi pasti naik", "Tidak ada dampak" }, 0, "Penebangan liar menghilangkan tempat tinggal dan sumber makanan satwa.", null),
            Q(Region.Sumatra, "Satwa endemik Sumatra yang berstatus Kritis (CR) menurut IUCN adalah ...", new[] { "Rusa timor", "Harimau sumatra", "Kancil", "Kerbau" }, 1, "Harimau sumatra termasuk Kritis menurut IUCN.", "harimau"),
            Q(Region.Sumatra, "Badak jawa masih ditemukan di ...", new[] { "Taman Nasional Ujung Kulon", "Taman Nasional Lorentz", "Danau Toba", "Pulau Komodo" }, 0, "Populasi badak jawa tersisa berada di Taman Nasional Ujung Kulon.", "badak"),
            Q(Region.Papua, "SDG 15 berfokus pada ...", new[] { "Energi bersih", "Ekosistem daratan", "Air bersih", "Kehidupan bawah laut" }, 1, "SDG 15 adalah Life on Land atau Ekosistem Daratan.", null)
        };

        /// <summary>Mengembalikan salinan daftar; bila soal wilayah kurang dari 3, seluruh bank digunakan.</summary>
        public static List<Question> ForRegion(Region r)
        {
            var list = All.FindAll(q => q.Region == r);
            return list.Count >= GameConfig.QuizQuestions ? list : new List<Question>(All);
        }
    }
}

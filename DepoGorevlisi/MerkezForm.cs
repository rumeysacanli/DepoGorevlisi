using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DepoGorevlisi
{
    class MerkezForm : Form
    {
        readonly int oyuncuNo;
        readonly string oyuncuAdi;
        readonly ListBox bolumListesi = new ListBox { Bounds = new Rectangle(20, 80, 340, 100) };
        readonly Label durum = new Label { Bounds = new Rectangle(20, 240, 340, 45) };

        public bool OturumKapatildi { get; private set; }

        public MerkezForm(int no, string ad)
        {
            oyuncuNo = no;
            oyuncuAdi = ad;
            Tema.Uygula(this, "Merkez", 380, 295);

            var menu = new MenuStrip { ForeColor = Color.Black };
            var vardiya = new ToolStripMenuItem("Vardiya");
            vardiya.DropDownItems.Add("Seçili bölümü başlat", null, (s, e) => Baslat());
            vardiya.DropDownItems.Add("Oturumu kapat", null, (s, e) => { OturumKapatildi = true; Close(); });
            vardiya.DropDownItems.Add("Çıkış", null, (s, e) => Close());
            var rapor = new ToolStripMenuItem("Rapor", null, (s, e) => new RaporForm(oyuncuNo, oyuncuAdi).ShowDialog(this));
            var yardim = new ToolStripMenuItem("Yardım", null, (s, e) => MessageBox.Show(
                "Bütün kutuları yeşil noktalara it.\nKutular çekilemez, aynı anda yalnız bir kutu itilir.\n\n" +
                "Yön tuşları: yürü\nZ: geri al\nR: baştan başla"));
            menu.Items.AddRange(new ToolStripItem[] { vardiya, rapor, yardim });
            MainMenuStrip = menu;

            var basla = Tema.Dugme("Vardiyaya Başla", 20, 190, 340);
            basla.Click += (s, e) => Baslat();
            bolumListesi.DoubleClick += (s, e) => Baslat();

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Merhaba " + ad + ", bölüm seç:", Bounds = new Rectangle(20, 45, 340, 25) },
                bolumListesi, basla, durum, menu
            });
            ListeyiDoldur();
        }

        static string BolumYolu(int bolum)
        {
            return Path.Combine(Application.StartupPath, "Bolumler", "bolum" + bolum + ".txt");
        }

        // Bir bölüm, ancak önceki bitirilince açılır.
        void ListeyiDoldur()
        {
            int biten = DepoVeri.SonBitirilenBolum(oyuncuNo);
            bolumListesi.Items.Clear();
            for (int i = 1; File.Exists(BolumYolu(i)); i++)
                bolumListesi.Items.Add("Bölüm " + i + (i <= biten ? "  (tamamlandı)" : i == biten + 1 ? "" : "  (kilitli)"));
            if (bolumListesi.Items.Count > 0)
                bolumListesi.SelectedIndex = Math.Min(biten, bolumListesi.Items.Count - 1);
        }

        void Baslat()
        {
            int bolum = bolumListesi.SelectedIndex + 1;
            if (bolum == 0) return;
            if (bolum > DepoVeri.SonBitirilenBolum(oyuncuNo) + 1)
            {
                MessageBox.Show("Önce bir önceki bölümü bitirmelisin.");
                return;
            }

            // Oyuncu ve harita oyun formuna gider, puan geri gelir.
            using (var depo = new DepoForm(oyuncuNo, bolum, File.ReadAllLines(BolumYolu(bolum))))
            {
                depo.BolumBitti += BolumTamamlandi;
                Hide();
                depo.ShowDialog();
                Show();
                if (depo.KazanilanPuan == 0) durum.Text = "Bölüm yarıda bırakıldı.";
            }
            ListeyiDoldur();
        }

        // DepoForm'daki delegate tipine uyan metot
        void BolumTamamlandi(int bolum, int puan)
        {
            durum.Text = "Bölüm " + bolum + " tamamlandı: " + puan + " puan";
        }
    }
}

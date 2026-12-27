using System.Drawing;
using System.Windows.Forms;

namespace DepoGorevlisi
{
    class GirisForm : Form
    {
        readonly TextBox adKutusu = new TextBox { Bounds = new Rectangle(190, 55, 200, 25) };
        readonly TextBox parolaKutusu = new TextBox { Bounds = new Rectangle(190, 115, 200, 25), PasswordChar = '*' };

        public int OyuncuNo { get; private set; }
        public string OyuncuAdi { get; private set; }

        public GirisForm()
        {
            Tema.Uygula(this, "Personel Girişi", 420, 220);

            var serit = new Panel { Bounds = new Rectangle(0, 0, 160, 220), BackColor = Tema.Vurgu };
            serit.Controls.Add(new Label { Text = "DEPO\nGÖREVLİSİ", ForeColor = Color.Black, Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });

            var giris = Tema.Dugme("Giriş", 190, 160, 95);
            var kayit = Tema.Dugme("Yeni kayıt", 295, 160, 95);
            giris.Click += (s, e) => GirisYap();
            kayit.Click += (s, e) => KayitOl();
            AcceptButton = giris;

            Controls.AddRange(new Control[]
            {
                serit,
                new Label { Text = "Personel adı", Bounds = new Rectangle(190, 30, 200, 22) }, adKutusu,
                new Label { Text = "Parola", Bounds = new Rectangle(190, 90, 200, 22) }, parolaKutusu,
                giris, kayit
            });
        }

        bool Dolu()
        {
            if (adKutusu.Text.Trim().Length > 2 && parolaKutusu.Text.Length > 3) return true;
            MessageBox.Show("Ad en az 3, parola en az 4 karakter olmalı.");
            return false;
        }

        void GirisYap()
        {
            if (!Dolu()) return;
            OyuncuAdi = adKutusu.Text.Trim();
            OyuncuNo = DepoVeri.OyuncuBul(OyuncuAdi, parolaKutusu.Text);
            if (OyuncuNo == 0) MessageBox.Show("Ad veya parola yanlış.");
            else DialogResult = DialogResult.OK;
        }

        void KayitOl()
        {
            if (!Dolu()) return;
            MessageBox.Show(DepoVeri.OyuncuEkle(adKutusu.Text.Trim(), parolaKutusu.Text)
                ? "Kaydın açıldı, giriş yapabilirsin."
                : "Bu ad kullanılıyor.");
        }
    }
}

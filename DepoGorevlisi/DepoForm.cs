using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DepoGorevlisi
{
    class DepoForm : Form
    {
        // Bölüm bitince haber vermek için kendi tanımladığımız delegate ve olay
        public delegate void BolumBittiDelegate(int bolum, int puan);
        public event BolumBittiDelegate BolumBitti;

        const int Kare = 52;
        const int Ust = 60;

        readonly int oyuncuNo, bolum, sutun, satir;
        readonly string[] harita;
        readonly HashSet<Point> duvarlar = new HashSet<Point>();
        readonly HashSet<Point> hedefler = new HashSet<Point>();
        HashSet<Point> kutular;
        Point gorevli;

        // Geri alma için önceki durumlar
        readonly Stack<Tuple<Point, HashSet<Point>>> gecmis = new Stack<Tuple<Point, HashSet<Point>>>();

        readonly Label bilgi = new Label { Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleCenter };
        readonly Timer sayac = new Timer { Interval = 1000 };
        int hamle, saniye;
        bool bitti;

        public int KazanilanPuan { get; private set; }

        public DepoForm(int oyuncu, int bolumNo, string[] satirlar)
        {
            oyuncuNo = oyuncu;
            bolum = bolumNo;
            harita = satirlar.Where(s => s.Length > 0).ToArray();
            satir = harita.Length;
            sutun = harita.Max(s => s.Length);

            Tema.Uygula(this, "Bölüm " + bolum, sutun * Kare, Ust + satir * Kare);
            DoubleBuffered = true;
            KeyPreview = true;

            var menu = new MenuStrip { ForeColor = Color.Black };
            menu.Items.Add("Geri al (Z)", null, (s, e) => GeriAl());
            menu.Items.Add("Baştan (R)", null, (s, e) => Yukle());
            menu.Items.Add("Merkeze dön", null, (s, e) => Close());
            MainMenuStrip = menu;
            Controls.Add(bilgi);
            Controls.Add(menu);

            sayac.Tick += (s, e) => { saniye++; BilgiYaz(); };
            FormClosed += (s, e) => sayac.Dispose();
            Yukle();
        }

        // Metin dosyasındaki karakterler: # duvar, $ kutu, . hedef, @ görevli
        void Yukle()
        {
            if (bitti) return;
            duvarlar.Clear();
            hedefler.Clear();
            gecmis.Clear();
            kutular = new HashSet<Point>();
            for (int y = 0; y < satir; y++)
                for (int x = 0; x < harita[y].Length; x++)
                {
                    var p = new Point(x, y);
                    char c = harita[y][x];
                    if (c == '#') duvarlar.Add(p);
                    if (c == '$' || c == '*') kutular.Add(p);
                    if (c == '.' || c == '*' || c == '+') hedefler.Add(p);
                    if (c == '@' || c == '+') gorevli = p;
                }
            hamle = 0;
            saniye = 0;
            sayac.Start();
            BilgiYaz();
            Invalidate();
        }

        void BilgiYaz()
        {
            bilgi.Text = string.Format("Hamle: {0}    Süre: {1} sn    Yerleşen: {2}/{3}",
                hamle, saniye, kutular.Count(k => hedefler.Contains(k)), hedefler.Count);
        }

        // Yön tuşları menüye gitmeden burada yakalanır.
        protected override bool ProcessCmdKey(ref Message msg, Keys tus)
        {
            switch (tus)
            {
                case Keys.Up: Yuru(0, -1); return true;
                case Keys.Down: Yuru(0, 1); return true;
                case Keys.Left: Yuru(-1, 0); return true;
                case Keys.Right: Yuru(1, 0); return true;
                case Keys.Z: GeriAl(); return true;
                case Keys.R: Yukle(); return true;
                default: return base.ProcessCmdKey(ref msg, tus);
            }
        }

        void Yuru(int dx, int dy)
        {
            if (bitti) return;
            var ileri = new Point(gorevli.X + dx, gorevli.Y + dy);
            if (duvarlar.Contains(ileri)) return;

            var onceki = Tuple.Create(gorevli, new HashSet<Point>(kutular));
            if (kutular.Contains(ileri))
            {
                var otesi = new Point(ileri.X + dx, ileri.Y + dy);
                if (duvarlar.Contains(otesi) || kutular.Contains(otesi)) return;
                kutular.Remove(ileri);
                kutular.Add(otesi);
            }
            gecmis.Push(onceki);
            gorevli = ileri;
            hamle++;
            BilgiYaz();
            Refresh();

            if (hedefler.SetEquals(kutular)) Bitir();
        }

        void GeriAl()
        {
            if (bitti || gecmis.Count == 0) return;
            var onceki = gecmis.Pop();
            gorevli = onceki.Item1;
            kutular = onceki.Item2;
            hamle++; // geri almak da hamle sayılır
            BilgiYaz();
            Invalidate();
        }

        void Bitir()
        {
            bitti = true;
            sayac.Stop();
            KazanilanPuan = Math.Max(50, bolum * 500 - hamle * 5 - saniye);
            DepoVeri.SonucKaydet(oyuncuNo, bolum, hamle, saniye, KazanilanPuan);
            BolumBitti?.Invoke(bolum, KazanilanPuan);
            MessageBox.Show("Bütün kutular yerinde!\nPuan: " + KazanilanPuan, "Bölüm tamamlandı");
            Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            for (int y = 0; y < satir; y++)
                for (int x = 0; x < sutun; x++)
                {
                    var p = new Point(x, y);
                    var alan = new Rectangle(x * Kare, Ust + y * Kare, Kare, Kare);

                    g.FillRectangle(duvarlar.Contains(p) ? Brushes.DimGray : Brushes.Beige, alan);
                    g.DrawRectangle(Pens.Gray, alan);

                    if (hedefler.Contains(p))
                        g.FillEllipse(Brushes.SeaGreen, Rectangle.Inflate(alan, -18, -18));
                    if (kutular.Contains(p))
                    {
                        var ic = Rectangle.Inflate(alan, -7, -7);
                        g.FillRectangle(hedefler.Contains(p) ? Brushes.SeaGreen : Brushes.Peru, ic);
                        g.DrawRectangle(Pens.SaddleBrown, ic);
                        g.DrawLine(Pens.SaddleBrown, ic.Left, ic.Top, ic.Right, ic.Bottom);
                        g.DrawLine(Pens.SaddleBrown, ic.Right, ic.Top, ic.Left, ic.Bottom);
                    }
                    if (p == gorevli)
                    {
                        g.FillEllipse(Brushes.RoyalBlue, Rectangle.Inflate(alan, -10, -10));
                        g.FillEllipse(Brushes.Gold, alan.X + 17, alan.Y + 8, 18, 12); // baret
                    }
                }
        }
    }
}

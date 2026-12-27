using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DepoGorevlisi
{
    class RaporForm : Form
    {
        readonly DataTable sonuclar;
        readonly string oyuncuAdi;

        public RaporForm(int oyuncuNo, string ad)
        {
            oyuncuAdi = ad;
            sonuclar = DepoVeri.Sonuclar(oyuncuNo);
            Tema.Uygula(this, "Vardiya Raporu", 720, 380);

            var menu = new MenuStrip { ForeColor = Color.Black };
            menu.Items.Add("Raporu dosyaya kaydet", null, (s, e) => Kaydet());
            menu.Items.Add("Kapat", null, (s, e) => Close());
            MainMenuStrip = menu;

            var tablo = new DataGridView
            {
                Bounds = new Rectangle(10, 40, 360, 330),
                ForeColor = Color.Black,
                DataSource = sonuclar,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            };

            var grafik = new Chart { Bounds = new Rectangle(380, 40, 330, 330) };
            grafik.ChartAreas.Add(new ChartArea());
            grafik.Titles.Add("Bölümlere göre en yüksek puan");
            var seri = new Series { ChartType = SeriesChartType.Bar, IsValueShownAsLabel = true, Color = Tema.Vurgu };

            var enIyiler = sonuclar.AsEnumerableRows()
                .GroupBy(r => Convert.ToInt32(r["Bolum"]))
                .OrderBy(grup => grup.Key);
            foreach (var grup in enIyiler)
                seri.Points.AddXY("Bölüm " + grup.Key, grup.Max(r => Convert.ToInt32(r["Puan"])));
            grafik.Series.Add(seri);

            Controls.AddRange(new Control[] { tablo, grafik, menu });
        }

        void Kaydet()
        {
            using (var pencere = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "rapor.txt" })
            {
                if (pencere.ShowDialog() != DialogResult.OK) return;

                var metin = new StringBuilder();
                metin.AppendLine("DEPO GÖREVLİSİ - " + oyuncuAdi);
                foreach (var r in sonuclar.AsEnumerableRows())
                    metin.AppendLine(string.Format("{0} | Bölüm {1} | {2} hamle | {3} sn | {4} puan",
                        r["Zaman"], r["Bolum"], r["Hamle"], r["Saniye"], r["Puan"]));
                try
                {
                    File.WriteAllText(pencere.FileName, metin.ToString(), Encoding.UTF8);
                    MessageBox.Show("Rapor kaydedildi.");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("Kaydedilemedi: " + ex.Message);
                }
            }
        }
    }

    static class TabloUzantisi
    {
        public static System.Collections.Generic.IEnumerable<DataRow> AsEnumerableRows(this DataTable tablo)
        {
            return tablo.Rows.Cast<DataRow>();
        }
    }
}

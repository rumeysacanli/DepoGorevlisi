using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace DepoGorevlisi
{
    static class DepoVeri
    {
        static readonly string Baglanti = "Data Source=" + Path.Combine(Application.StartupPath, "depo.db");

        // Sorguyu parametreleriyle hazırlayıp verilen işi yapar.
        static T Calistir<T>(string sql, Func<SQLiteCommand, T> islem, params object[] degerler)
        {
            using (var baglanti = new SQLiteConnection(Baglanti))
            using (var komut = new SQLiteCommand(sql, baglanti))
            {
                for (int i = 0; i < degerler.Length; i++)
                    komut.Parameters.AddWithValue("@p" + i, degerler[i]);
                baglanti.Open();
                return islem(komut);
            }
        }

        public static void TablolariKur()
        {
            Calistir(
                @"CREATE TABLE IF NOT EXISTS Oyuncu (
                      No INTEGER PRIMARY KEY AUTOINCREMENT,
                      Ad TEXT NOT NULL UNIQUE COLLATE NOCASE,
                      Parola TEXT NOT NULL);
                  CREATE TABLE IF NOT EXISTS Sonuc (
                      No INTEGER PRIMARY KEY AUTOINCREMENT,
                      OyuncuNo INTEGER NOT NULL,
                      Bolum INTEGER NOT NULL,
                      Hamle INTEGER NOT NULL,
                      Saniye INTEGER NOT NULL,
                      Puan INTEGER NOT NULL,
                      Zaman TEXT NOT NULL);",
                k => k.ExecuteNonQuery());
        }

        // Kullanıcı adı "tuz" olarak kullanılır; parola düz metin saklanmaz.
        static string Sifrele(string ad, string parola)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(ad.ToLowerInvariant() + "|" + parola)));
        }

        public static bool OyuncuEkle(string ad, string parola)
        {
            return Calistir("INSERT OR IGNORE INTO Oyuncu (Ad, Parola) VALUES (@p0, @p1)",
                k => k.ExecuteNonQuery() == 1, ad, Sifrele(ad, parola));
        }

        // Bilgiler yanlışsa 0 döner.
        public static int OyuncuBul(string ad, string parola)
        {
            return Calistir("SELECT No FROM Oyuncu WHERE Ad = @p0 AND Parola = @p1",
                k => Convert.ToInt32(k.ExecuteScalar()), ad, Sifrele(ad, parola));
        }

        public static void SonucKaydet(int oyuncu, int bolum, int hamle, int saniye, int puan)
        {
            Calistir("INSERT INTO Sonuc (OyuncuNo, Bolum, Hamle, Saniye, Puan, Zaman) VALUES (@p0, @p1, @p2, @p3, @p4, @p5)",
                k => k.ExecuteNonQuery(), oyuncu, bolum, hamle, saniye, puan, DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        }

        public static int SonBitirilenBolum(int oyuncu)
        {
            return Calistir("SELECT IFNULL(MAX(Bolum), 0) FROM Sonuc WHERE OyuncuNo = @p0",
                k => Convert.ToInt32(k.ExecuteScalar()), oyuncu);
        }

        public static DataTable Sonuclar(int oyuncu)
        {
            return Calistir("SELECT Zaman, Bolum, Hamle, Saniye, Puan FROM Sonuc WHERE OyuncuNo = @p0 ORDER BY No DESC", k =>
            {
                var tablo = new DataTable();
                using (var adaptor = new SQLiteDataAdapter(k)) adaptor.Fill(tablo);
                return tablo;
            }, oyuncu);
        }
    }
}

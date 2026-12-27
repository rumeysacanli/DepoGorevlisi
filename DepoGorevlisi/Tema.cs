using System.Drawing;
using System.Windows.Forms;

namespace DepoGorevlisi
{
    // Bütün formların ortak görünümü
    static class Tema
    {
        public static readonly Color Zemin = Color.FromArgb(38, 43, 51);
        public static readonly Color Yazi = Color.WhiteSmoke;
        public static readonly Color Vurgu = Color.FromArgb(255, 176, 0);

        public static void Uygula(Form form, string baslik, int genislik, int yukseklik)
        {
            form.Text = "Depo Görevlisi - " + baslik;
            form.ClientSize = new Size(genislik, yukseklik);
            form.BackColor = Zemin;
            form.ForeColor = Yazi;
            form.Font = new Font("Segoe UI", 10);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
        }

        public static Button Dugme(string yazi, int x, int y, int genislik)
        {
            return new Button
            {
                Text = yazi,
                Bounds = new Rectangle(x, y, genislik, 38),
                BackColor = Vurgu,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
        }
    }
}

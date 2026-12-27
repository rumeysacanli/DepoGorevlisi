using System;
using System.Windows.Forms;

namespace DepoGorevlisi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DepoVeri.TablolariKur();

            bool devam = true;
            while (devam)
            {
                var giris = new GirisForm();
                if (giris.ShowDialog() != DialogResult.OK) return;

                var merkez = new MerkezForm(giris.OyuncuNo, giris.OyuncuAdi);
                Application.Run(merkez);
                devam = merkez.OturumKapatildi;
            }
        }
    }
}

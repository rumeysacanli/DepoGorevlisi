# Depo Görevlisi

Kutuları hedef noktalara iterek planlama becerisini geliştiren bir bulmaca oyunu. C# Windows Forms (.NET Framework 4.8) ve SQLite.

## Çalıştırma
1. `DepoGorevlisi.csproj` dosyasını Visual Studio ile aç (".NET masaüstü geliştirme" bileşeni gerekli).
2. İnternet açıkken F5'e bas; SQLite paketi otomatik iner.
3. "Yeni kayıt" ile hesap aç, giriş yap.

Kontroller: yön tuşları yürütür, Z geri alır, R bölümü baştan başlatır.

## Gereksinimler
| Gereksinim | Yer |
|---|---|
| Kayıt / giriş | `GirisForm.cs`, `DepoVeri.cs` |
| Seviye ve puan | 3 bölüm, `DepoForm.cs` |
| SQLite | `DepoVeri.cs` |
| 4 form | Giriş, Merkez, Depo, Rapor |
| Formlar arası veri | Oyuncu ve harita oyun formuna gider, `KazanilanPuan` döner |
| Menü | Merkez, Depo ve Rapor formları |
| Dosyalama | Haritalar `Bolumler/*.txt` dosyasından okunur, rapor TXT olarak yazılır |
| Grafik | `RaporForm.cs` |

## Puan
`bölüm × 500 − hamle × 5 − saniye` (en az 50)

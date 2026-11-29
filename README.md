# YMH219 - Flappy Bird

Windows Forms ile geliştirilmiş, Flappy Bird benzeri basit bir masaüstü oyunu. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- Çizim için Graphics (Paint olayı), oyun döngüsü için Timer
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   `git clone https://github.com/KULLANICI_ADIN/YMH219-FlappyBird.git`
2. `FlappyBird.sln` dosyasını Visual Studio 2026 ile açın.
3. **F5** tuşuna basarak derleyip çalıştırın.

## Kontroller
| Tuş | İşlev |
|-----|-------|
| Space | Zıpla / Oyunu başlat |
| R | Yeniden başlat |
| Yeni Oyun butonu | Game Over sonrası yeniden başlat |

## Özellikler
- Yer çekimi ile aşağı düşen, Space tuşuyla zıplayan kuş
- Sağdan sola hareket eden 3 engel; ekrandan çıkan engel yeniden konumlandırılır
- Engele veya zemine çarpınca oyun durur ve Game Over ekranı gösterilir
- Her geçilen engelde skor artar
- Her 5 skorda seviye ve hız artar
- En yüksek skor `highscore.txt` dosyasında saklanır

## Sınıf Yapısı
| Sınıf | Görevi |
|-------|--------|
| `Bird` | Kuşun konumu, hızı, yer çekimi, zıplama ve çizimi |
| `Pipe` | Engelin konumu, boşluğu, hareketi ve çarpışma kontrolü |
| `GameManager` | Oyun durumu, skor, hız, seviye ve rekor yönetimi |
| `GameState` | Ready / Playing / GameOver durumları (enum) |
| `Form1` | Arayüz, Timer, klavye olayları ve ekrana çizim |

## Ekran Görüntüleri
![Oyun Ekranı](screenshots/oyun.png)
![Game Over Ekranı](screenshots/gameover.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Ses efekti bulunmamaktadır.
- Kuş ve engeller resim dosyası yerine basit şekillerle çizilmektedir.
- İleride farklı zorluk seviyeleri ve ses efektleri eklenebilir.

## Öğrenci
- **Ad Soyad:** Mehmet Boztepe  
- **Öğrenci No:** 240541084

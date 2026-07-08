# Fezra Keyboard Piano 🎹

**Fezra Keyboard Piano**, Roblox Virtual Piano (Sanal Piyano) oyunları için geliştirilmiş, **Dear ImGui (Silk.NET OpenGL)** tabanlı, düşük seviyeli Win32 donanım tarama kodları (Scan Codes) kullanan ve gerçek zamanlı MIDI ses sentezleyicisine sahip gelişmiş bir otomatik ve manuel piyano çalma aracıdır.

Roblox'un DirectInput engelleme mekanizmalarını donanım seviyesinde tuş basımı simülasyonu ile aşar. Akor çalarken çakışmaları engellemek için özel bir Shift-staggering algoritması barındırır.

---

## 📥 İNDİR (DOWNLOAD SETUP)

Uygulamayı doğrudan bilgisayarınıza kurup çalıştırmak için grafik arayüzlü kurulum dosyasını aşağıdaki bağlantıdan indirebilirsiniz:

👉 **[Fezra Keyboard Piano Setup v7.0 (EXE)](https://github.com/lutfihan/Roblox-fezra-automatic-keyboardpiano/releases/download/v7.0/FezraKeyboardPianoSetup.exe)**

*Sihirbaz yardımıyla kurulum dizinini seçebilir, otomatik olarak masaüstü ve Başlangıç Menüsü kısayollarını oluşturabilirsiniz.*

---

## ✨ Özellikler

- **Dear ImGui Arayüzü (Discord Gamer Theme):** Discord renk şeması (Blurple) ve yuvarlatılmış kart tasarımlarıyla hazırlanmış, donanım hızlandırmalı OpenGL arayüz.
- **İnteraktif Piyano Modu (Manuel Çalma):** Klavyenizden QWERTY tuşlarına bastığınızda, ekrandaki görsel piyano klavyesi **beyaz tuşlar için parlak mavi (cyan)** ve **siyah tuşlar için neon yeşili** olarak anlık aydınlanır.
- **Düşük Gecikmeli MIDI Ses Kartı:** Manuel çalma esnasında, Windows'un yerleşik MIDI sentezleyicisi sayesinde sıfır gecikmeyle gerçek piyano sesleri duyulur.
- **Dinamik Sönümleme (Fade-Out) Animasyonları:** Tuşlara basılıp bırakıldığında renkler aniden kaybolmak yerine gradyan geçişiyle yumuşak bir şekilde söner.
- **Özel Şarkı Ekleme Ekranı:** Uygulama üzerindeki "Yeni Şarkı Ekle" butonuna basarak kendi şarkı notalarınızı, tempolarınızı girebilir ve bunları kalıcı olarak `custom_songs.json` yerel veritabanına kaydedebilirsiniz.
- **Dinamik Şarkı Arama:** Kütüphanedeki 45+ popüler ve Minecraft şarkısı arasından aradığınızı anında bulun.
- **Acil Durdurma:** Herhangi bir anda çalma işlemini kesmek için global **F8** kısayolunu kullanın.

---

## 🎵 Hazır Şarkı Kütüphanesi (45+ Şarkı)

- **Minecraft (C418 & Lena Raine - Tam Liste):** Sweden, Wet Hands, Subwoofer Lullaby, Dry Hands, Mice on Venus, Haggstrom, Aria Math (Full Melodi), Danny (Uzatılmış Sürüm), Pigstep, Cat.
- **Diziler & Popüler:** Gravity Falls Jenerik (Orijinal Islıklı ve Akorlu Versiyon), Hadise - Düm Tek Tek, Barış Manço - Gülpembe, Ezel Jenerik, Metallica - Nothing Else Matters, Eiffel 65 - Blue (Da Ba Dee).
- **Phonk / Meme Phonk:** Rave (Dxrk), Metamorphosis (INTERWORLD), Neon Blade (MoonDeity), Sahara (Hensonn), Close Eyes (DVRST), GigaChad Theme.
- **Anime ve Oyunlar:** Naruto (Sadness and Sorrow, Blue Bird), Tokyo Ghoul (Unravel), Demon Slayer (Gurenge), Attack on Titan, Jojo, Zelda, Mario, Portal, Doom, Undertale (Megalovania).

---

## 🛠️ Kurulum ve Geliştirme

### Gereksinimler
- [.NET 9.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) kurulu olmalıdır.

### Adım 1: Depoyu İndirin
```bash
git clone https://github.com/lutfihan/Roblox-fezra-automatic-keyboardpiano.git
cd Roblox-fezra-automatic-keyboardpiano
```

### Adım 2: Geliştirme Modunda Çalıştırın
```powershell
dotnet run
```

### Adım 3: Bağımsız EXE Yayınlama
Hiçbir harici bağımlılığı olmayan tek bir portable `.exe` dosyası oluşturmak için:
```powershell
dotnet publish FezraKeyboardPiano.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Sihirbaz kurulum uygulamasını (`Setup.exe`) derlemek için:
```powershell
dotnet publish Setup.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

---

## 📄 Lisans
Bu proje **MIT Lisansı** altında açık kaynaklı olarak paylaşılmaktadır. Dilediğiniz gibi geliştirebilir, dağıtabilir ve kullanabilirsiniz.

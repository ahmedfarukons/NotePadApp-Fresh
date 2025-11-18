# 📝 Simple Notepad - Basit Not Defteri

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**Modern ve kullanıcı dostu Windows masaüstü not defteri uygulaması**

[Özellikler](#-özellikler) • [Kurulum](#-kurulum) • [Kullanım](#-kullanım) • [Ekran Görüntüleri](#-ekran-görüntüleri)

</div>

---

## 🎯 Özellikler

### 📁 Dosya İşlemleri
- **Yeni Belge** (`Ctrl+N`) - Temiz bir sayfa ile başlayın
- **Dosya Aç** (`Ctrl+O`) - Mevcut dosyalarınızı açın
- **Kaydet** (`Ctrl+S`) - Çalışmanızı kaydedin
- **Farklı Kaydet** (`Ctrl+Shift+S`) - Yeni bir isimle kaydedin
- **Güvenli Çıkış** - Kaydedilmemiş değişiklikler için otomatik uyarı

### ✏️ Düzenleme Araçları
- **Kes** (`Ctrl+X`) - Seçili metni kesin
- **Kopyala** (`Ctrl+C`) - Seçili metni kopyalayın
- **Yapıştır** (`Ctrl+V`) - Panodaki metni yapıştırın
- **Tümünü Seç** (`Ctrl+A`) - Tüm metni seçin

### 💎 Gelişmiş Özellikler
- ✅ **Akıllı Kaydetme Sistemi** - Kaydedilmemiş değişiklikler için otomatik uyarı
- ✅ **Dosya Durumu Göstergesi** - Başlık çubuğunda dosya adı ve değişiklik durumu
- ✅ **Çoklu Format Desteği** - .txt ve diğer tüm metin formatları
- ✅ **Konforlu Yazı Deneyimi** - Consolas fontu ile rahat okuma
- ✅ **Tam Ekran Düzenleme** - Yatay ve dikey kaydırma çubukları
- ✅ **Tab Desteği** - Tab karakteri girişi
- ✅ **Çok Satırlı Metin** - Sınırsız satır desteği

---

## 🚀 Kurulum

### Gereksinimler

- **Windows 10/11** veya üzeri
- **.NET 8.0 Runtime** ([İndir](https://dotnet.microsoft.com/download/dotnet/8.0))
- **Visual Studio 2022** (geliştirme için, opsiyonel)

### Hızlı Başlangıç

#### Yöntem 1: Hazır Executable (Önerilen)
```bash
# Projeyi klonlayın
git clone https://github.com/ahmedfarukons/NotePadApp.git
cd NotePadApp

# Derleyin
dotnet build

# Çalıştırın
dotnet run
```

#### Yöntem 2: Visual Studio ile
1. `SimpleNotepad.sln` dosyasını Visual Studio 2022'de açın
2. `F5` tuşuna basın veya `Start` butonuna tıklayın
3. Uygulama hazır! 🎉

#### Yöntem 3: Komut Satırı
```bash
# Projeyi derleyin
dotnet build -c Release

# Uygulamayı çalıştırın
.\bin\Release\net8.0-windows\SimpleNotepad.exe
```

---

## 📖 Kullanım

### Temel İşlemler

1. **Yeni Dosya Oluşturma**
   - Dosya → Yeni veya `Ctrl+N`
   - Temiz bir belge ile başlayın

2. **Dosya Açma**
   - Dosya → Aç veya `Ctrl+O`
   - Bilgisayarınızdaki herhangi bir metin dosyasını açın

3. **Kaydetme**
   - Dosya → Kaydet veya `Ctrl+S`
   - İlk kaydetmede konum seçmeniz istenecek

4. **Metin Düzenleme**
   - Standart metin düzenleme işlevleri
   - Sağ tıklama menüsü desteği
   - Kısayol tuşları ile hızlı erişim

---

## 🎨 Ekran Görüntüleri

### Ana Ekran
```
┌─────────────────────────────────────────┐
│ Adsız - Not Defteri              ─ □ ×  │
├─────────────────────────────────────────┤
│ Dosya  Düzen  Yardım                    │
├─────────────────────────────────────────┤
│                                         │
│  Buraya yazın...                        │
│                                         │
│                                         │
│                                         │
│                                         │
└─────────────────────────────────────────┘
```

---

## 🛠️ Teknik Detaylar

### Kullanılan Teknolojiler

- **Platform**: Windows
- **Framework**: .NET 8.0
- **UI Framework**: Windows Forms
- **Programlama Dili**: C# 12
- **IDE**: Visual Studio 2022

### Proje Yapısı

```
NotePadApp/
├── Program.cs              # Uygulama giriş noktası
├── MainForm.cs            # Ana form mantığı
├── MainForm.Designer.cs   # Form tasarım kodu
├── SimpleNotepad.csproj   # Proje dosyası
├── SimpleNotepad.sln      # Solution dosyası
└── README.md              # Dokümantasyon
```

### Önemli Sınıflar ve Metodlar

#### MainForm.cs
- `SaveFile()` - Dosya kaydetme işlevi
- `SaveFileAs()` - Farklı kaydet işlevi
- `CheckSaveBeforeAction()` - Kayıt kontrolü
- `UpdateTitle()` - Başlık güncelleme

---

## 🔧 Geliştirme

### Yerel Geliştirme Ortamı

```bash
# Repository'yi fork'layın ve klonlayın
git clone https://github.com/KULLANICI-ADINIZ/NotePadApp.git
cd NotePadApp

# Bağımlılıkları yükleyin
dotnet restore

# Geliştirme modunda çalıştırın
dotnet run
```

### Build Komutları

```bash
# Debug build
dotnet build

# Release build
dotnet build -c Release

# Test (gelecekte eklenecek)
dotnet test
```

---

## 📝 Lisans

Bu proje **MIT Lisansı** altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

---

## 🤝 Katkıda Bulunma

Katkılarınızı bekliyoruz! 

1. Bu repository'yi fork edin
2. Feature branch'i oluşturun (`git checkout -b feature/harika-ozellik`)
3. Değişikliklerinizi commit edin (`git commit -m 'Harika bir özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/harika-ozellik`)
5. Pull Request oluşturun

---

## 🐛 Bilinen Sorunlar

- Şu anda bilinen bir sorun bulunmamaktadır.
- Bir sorun bulursanız lütfen [issue](https://github.com/ahmedfarukons/NotePadApp/issues) açın.

---

## 📮 İletişim

Sorularınız veya önerileriniz için:

- GitHub Issues: [NotePadApp/issues](https://github.com/ahmedfarukons/NotePadApp/issues)
- Pull Requests: [NotePadApp/pulls](https://github.com/ahmedfarukons/NotePadApp/pulls)

---

## 🌟 Gelecek Özellikler

- [ ] Karanlık tema desteği
- [ ] Yazı tipi seçimi
- [ ] Bul ve değiştir özelliği
- [ ] Satır numarası gösterimi
- [ ] Çoklu dil desteği
- [ ] Yazım denetimi
- [ ] Otomatik kaydetme

---

<div align="center">

**⭐ Projeyi beğendiyseniz yıldız vermeyi unutmayın! ⭐**

Made with ❤️ using C# and Windows Forms

[⬆ Başa Dön](#-simple-notepad---basit-not-defteri)

</div>

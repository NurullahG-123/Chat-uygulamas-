# 💬 Modern Chat Uygulaması

Bu proje, C# WPF kullanarak geliştirilmiş modern ve profesyonel bir karşılıklı chat uygulamasıdır. İki kullanıcının aynı host üzerinden konuşabilmesini sağlar.

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![WPF](https://img.shields.io/badge/WPF-Material%20Design-green)
![License](https://img.shields.io/badge/License-MIT-yellow)

## Özellikler

- **Modern UI**: Material Design teması ile profesyonel görünüm
- **Sunucu/İstemci Mimarisi**: TCP socket iletişimi
- **Gerçek Zamanlı Mesajlaşma**: Anlık mesaj gönderimi ve alma
- **Kullanıcı Dostu Arayüz**: Kolay kullanım ve sezgisel tasarım
- **Bağlantı Durumu Göstergesi**: Canlı bağlantı durumu takibi
- **Otomatik Scroll**: Yeni mesajlarda otomatik kaydırma

## Kurulum

### Gereksinimler
- .NET 6.0 veya üzeri
- Windows işletim sistemi
- Visual Studio 2022 veya Visual Studio Code

### Adımlar

1. Projeyi klonlayın veya indirin
2. Terminal/Command Prompt'ta proje klasörüne gidin
3. Bağımlılıkları yükleyin:
   ```bash
   dotnet restore
   ```
4. Uygulamayı derleyin:
   ```bash
   dotnet build
   ```
5. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Kullanım

### Sunucu Modu
1. Uygulamayı başlattığınızda "Sunucu (Chat Host)" seçeneğini seçin
2. Port numarasını girin (varsayılan: 8888)
3. "Sunucuyu Başlat" butonuna tıklayın
4. Sunucu loglarını takip edin

### İstemci Modu
1. Uygulamayı başlattığınızda "İstemci (Chat'e Katıl)" seçeneğini seçin
2. Sunucu IP adresini girin (localhost için: 127.0.0.1)
3. Port numarasını girin (sunucu ile aynı olmalı)
4. Kullanıcı adınızı girin
5. "Bağlan" butonuna tıklayın
6. Mesajlarınızı yazın ve Enter tuşuna basın

## Proje Yapısı

```
ChatApp/
├── ChatApp.csproj          # Proje dosyası
├── App.xaml               # Uygulama tanımı
├── App.xaml.cs            # Uygulama başlangıç kodu
├── MainWindow.xaml        # Ana pencere tasarımı
├── MainWindow.xaml.cs    # Ana pencere kodu
├── ServerWindow.xaml     # Sunucu pencere tasarımı
├── ServerWindow.xaml.cs  # Sunucu pencere kodu
├── ChatServer.cs         # Sunucu sınıfı
├── ChatClient.cs         # İstemci sınıfı
└── README.md             # Bu dosya
```

## Teknik Detaylar

- **Framework**: .NET 6.0 WPF
- **UI Kütüphanesi**: Material Design In XAML
- **İletişim Protokolü**: TCP Sockets
- **Kodlama**: UTF-8
- **Mimari**: Client-Server

## Geliştirme

Projeyi geliştirmek için:

1. Visual Studio'da projeyi açın
2. Gerekli değişiklikleri yapın
3. Projeyi derleyin ve test edin
4. Hata ayıklama için Debug modunu kullanın

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## İletişim

Sorularınız için GitHub Issues kullanabilirsiniz.

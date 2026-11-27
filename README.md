# YMH219 - İstemci-Sunucu Chat Uygulaması (TCP/IP)

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında C# ve .NET (Windows Forms) kullanılarak geliştirilmiş bir **İstemci-Sunucu (Client-Server) Çok Kullanıcılı Sohbet Sistemi**dir. Proje; soket programlama temelleri (`TcpListener`, `TcpClient`), asenkron ağ akışları (`NetworkStream`, `StreamReader`, `StreamWriter`, `async/await`) ve nesne yönelimli mimari prensiplerini eksiksiz uygular.

---

## 📸 Ekran Görüntüleri

| 1. İstemci Sohbet Odası ve Çevrimiçi Kişiler | 2. Sunucu Yönetimi ve Bağlantı Günlüğü |
| :---: | :---: |
| ![Chat Client](screenshots/chat_client.png) | ![Server Dashboard](screenshots/server_dashboard.png) |

---

## 🛠️ Kullanılan Teknoloji ve NuGet Paketleri

- **Programlama Dili**: C# (.NET 10.0 / Windows Forms)
- **Ağ Programlama (Sockets)**: `System.Net`, `System.Net.Sockets` (`TcpListener`, `TcpClient`)
- **Asenkron İletişim**: `async / await`, `Task`, `CancellationTokenSource`
- **Veri Paketleme & Serileştirme**: `System.Text.Json` (JSON Tabanlı Mesajlaşma Protokolü)
- **Dosya İşlemleri**: `System.IO` (`StreamWriter`, `FileStream`)

---

## 🚀 Uygulamanın Temel Özellikleri

- **Asgari Gereksinimler**:
  - Aynı bilgisayarda (`127.0.0.1`) veya yerel ağdaki (LAN) farklı bilgisayarlar arasında iletişim kurabilen entegre Sunucu ve İstemci mimarisi.
  - İstemciler kullanıcı adı belirterek sunucuya bağlanabilir (`ConnectAsync`).
  - Gönderilen ve alınan tüm mesajlar anlık zaman damgasıyla (`[HH:mm:ss]`) renkli olarak gösterilir.
  - **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** butonları eksiksiz çalışır.
  - Ağ kopmaları veya sunucunun kapalı olması durumunda uygulama çökmez; kullanıcı dostu hata bildirimleri verilir.
  - Sunucu tarafında bağlanan tüm istemcilerin kullanıcı adı, IP adresi, portu ve bağlantı saati tablo halinde listelenir.

- **İsteğe Bağlı Geliştirmeler (Föy Kapsamında Eksiksiz Eklendi)**:
  - 👥 **Çoklu İstemci & Grup Sohbeti (Broadcast)**: Birden fazla istemci aynı anda odaya katılıp birbirleriyle sohbet edebilir.
  - 🔒 **Özel Mesaj (Fısıldama)**: `/w <kullanıcıAdı> <mesaj>` komutuyla veya sağdaki çevrimiçi listesinden kullanıcıya çift tıklayarak yalnızca o kişiye giden gizli mesaj gönderilebilir.
  - 💾 **Sohbet Geçmişini Kaydetme**: `💾 Geçmişi Kaydet` butonu ile konuşmalar `.txt` dosyası olarak kaydedilebilir.
  - 📜 **Canlı Sunucu Olay Günlüğü**: Bağlanan, ayrılan ve mesaj gönderen kullanıcıların hareketleri sunucu konsolunda anlık izlenebilir.

---

## 🏛️ Nesne Tabanlı Programlama (OOP) Mimarisi

- **Soyutlama (Abstraction)**: `IChatServer` ve `IChatClient` arayüzleri tanımlanarak ağ altyapısı grafik arayüzden (UI) tamamen yalıtılmıştır.
- **Kapsülleme (Encapsulation)**: `ChatMessage` ve `ConnectedClient` sınıfları ağ paketlerinin içeriğini, zamanını ve soket akışlarını güvenli alanlarda saklar.
- **Olay Güdümlü Programlama (Observer / Events)**: `OnMessageReceived`, `OnUserListUpdated`, `OnClientConnected` event'leri ile asenkron ağ olayları ana arayüze thread-safe olarak aktarılır.
- **Tek Sorumluluk Prensibi (SRP)**: Ağ dinleme `ChatServer`, mesaj alma/gönderme `ChatClient`, dosya kaydı `ChatHistoryService` sınıfları tarafından yürütülür.

---

## 🎮 Çalıştırma ve Test Adımları

Uygulama tek bir çalıştırılabilir dosya üzerinden hem Sunucu hem de İstemci olarak çalışabilmektedir:

### Yerel Test (Aynı Bilgisayarda Test Etmek İçin):
1. Terminalden projeyi derleyin ve çalıştırın:
   ```bash
   dotnet run
   ```
2. Açılan pencerede **"🖥️ Sunucu Yönetimi"** sekmesine geçin ve **"▶ Sunucuyu Başlat"** butonuna basın (Port: 5000).
3. Yeni bir terminal açıp aynı komutla ikinci bir pencere açın (`dotnet run`).
4. İkinci pencerede **"💬 Sohbet Odası"** sekmesinde bir kullanıcı adı yazıp **"🔌 Bağlan"** butonuna basın.
5. Dilerseniz üçüncü bir pencere açarak farklı bir kullanıcı adıyla bağlanıp çoklu sohbeti test edebilirsiniz!

---

## 📌 Bilinen Sınırlamalar / Geliştirme Notları

- Yerel ağ dışındaki (internet üzerinden) bağlantılar için port yönlendirme (Port Forwarding) yapılması veya sunucunun statik IP'ye sahip olması gerekir.
- Gelecek sürümler için uçtan uca şifreleme (AES-256) ve resim/dosya gönderme özellikleri eklenebilir.

---

## 👤 Öğrenci Bilgileri

- **Adı Soyadı**: [Adınız Soyadınız]
- **Öğrenci Numarası**: [Öğrenci Numaranız]
- **Ders**: Nesne Tabanlı Programlama (YMH 219)
- **Dönem**: 2026 Güz

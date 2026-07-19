# KareKaput — Yayına Alma (Plesk / Windows IIS) Rehberi

Bu rehber, `publish/` klasörünü **karekaput.com.tr** üzerinde canlıya almak içindir.
Publish çıktısı: `.NET 9`, framework-dependent, IIS in-process (`web.config` hazır).

---

## 1. Sunucu ön koşulu (bir kere)
Sunucuda **ASP.NET Core 9 Hosting Bundle** kurulu olmalı.
- İndir: https://dotnet.microsoft.com/download/dotnet/9.0 → "Hosting Bundle"
- Kurulumdan sonra IIS'i yeniden başlat (`net stop was /y && net start w3svc`) veya sunucuyu restart et.
- Plesk kullanıyorsan çoğu planda bu zaten kuruludur; yoksa hosting sağlayıcından kurmasını iste.

## 2. Gmail SMTP uygulama şifresi (mailler için ZORUNLU)
`publish/appsettings.Production.json` içinde `Smtp:Password` şu an `__GMAIL_UYGULAMA_SIFRESI__`.
1. omeryasar745@gmail.com hesabında **2 Adımlı Doğrulama**'yı aç.
2. https://myaccount.google.com/apppasswords → "Uygulama şifresi" oluştur.
3. Çıkan 16 haneli şifreyi `appsettings.Production.json` içindeki `__GMAIL_UYGULAMA_SIFRESI__` yerine yaz (boşluksuz).
> Bu yapılmazsa demo talepleri veritabanına düşer ama **bildirim/cevap mailleri gitmez**.

## 3. Veritabanı
`appsettings.Production.json` bağlantısı:
`Server=.\MSSQLSERVER2022;Database=kk1;User Id=omofkk;Password=Rabat1994;...`
- `kk1` veritabanı sunucuda mevcut olmalı; `omofkk` kullanıcısının **tablo oluşturma (DDL) yetkisi** olmalı.
- Uygulama ilk açılışta migration'ları **otomatik uygular** ve içerikleri + admin kullanıcısını **otomatik ekler** (elle SQL çalıştırmana gerek yok).

## 4. Dosyaları yükle
1. httpdocs içindeki **eski dosyaları (varsa `index.html` / "çok yakında" sayfası dahil) sil**.
2. `publish/` klasörünün **içindeki her şeyi** httpdocs köküne yükle (klasörün kendisini değil, içeriğini).
3. Plesk > site > **Hosting Ayarları**'nda "Dedicated IIS Application Pool" açık olsun.
4. `httpdocs` klasörüne uygulama havuzu kullanıcısı için **yazma izni** ver (`dp-keys` ve `logs` klasörleri buraya yazılır). Plesk'te bu genelde varsayılan açıktır.

## 5. SSL (zorunlu)
Site HTTPS'e zorlanıyor (HSTS açık). Plesk > **SSL/TLS Sertifikaları** > Let's Encrypt ile
`karekaput.com.tr` ve `www.karekaput.com.tr` için ücretsiz sertifika al.

## 6. İlk açılış ve kontrol
- `https://karekaput.com.tr` → ana sayfa açılmalı.
- Yönetim: `https://karekaput.com.tr/giris`
  - **admin@karekaput.com** / **KareKaput.2026!**
  - Giriş sonrası panelden Site Ayarları'nı (telefon, WhatsApp, adres) güncelle.
- Bir test demo talebi gönder → panelde "Demo Talepleri"nde görünmeli + mailin gelmeli.

## 7. Yayın sonrası (önemli)
- **stdout log'u kapat:** `web.config` içinde `stdoutLogEnabled="true"` → `"false"` yap (sürekli açık kalırsa disk dolar). Sorun yaşarsan geçici açıp `logs/` klasöründeki dosyaya bak.
- **Admin şifresini değiştir:** Şu an panelde şifre değiştirme ekranı yok; istersen ekleyebilirim. Alternatif: `appsettings.Production.json`'daki `Seed:AdminPassword` yalnızca kullanıcı **ilk kez oluşturulurken** geçerlidir (mevcut kullanıcıyı değiştirmez).

## Sorun giderme
- **500.30 / uygulama başlamıyor:** Hosting Bundle kurulu mu? `web.config` yüklendi mi? `logs/stdout*` dosyasına bak.
- **Mail gitmiyor:** Gmail uygulama şifresi doğru mu? 587/STARTTLS dışarı açık mı?
- **Sürekli çıkış / "token" hatası:** `dp-keys` klasörüne yazma izni yok demektir → httpdocs yazma iznini kontrol et.
- **DB hatası:** bağlantı dizesi, `kk1` veritabanı ve `omofkk` yetkileri.

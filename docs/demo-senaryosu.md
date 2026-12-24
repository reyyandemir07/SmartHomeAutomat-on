# Canlı Demo Senaryosu (yaklaşık 8–10 dakika)

Sunumdan önce:
- Uygulamayı bir kez çalıştırıp veritabanının oluştuğunu kontrol edin.
- `GEMINI_API_KEY` ayarlı olsun ve asistanı bir kez deneyin (internet bağlantısı gerekir). Ücretsiz
  katmanda dakikalık ve günlük istek sınırı vardır; sunumdan hemen önce çok fazla deneme yapmayın.
- Temiz bir başlangıç isterseniz `WinFormsApp1/bin/Debug/net10.0-windows/smart_home.db` dosyasını silin;
  ilk açılışta örnek veriyle yeniden oluşur.

| # | Adım | Ne gösteriliyor | Föy maddesi |
|---|---|---|---|
| 1 | Yanlış şifreyle giriş dene, sonra `admin` / `admin123` ile gir | Girdi doğrulama, şifre hash'leme | Doğrulama, güvenlik |
| 2 | Ana ekranda odalar arasında gez; bir lambayı aç, kaydırıcıyla %40 yap | DevExpress Grid, ToggleSwitch, TrackBar; durum çubuğunda anlık tüketim | DevExpress arayüz |
| 3 | Klimayı aç, 22 °C'den 30 °C'ye çek; tüketimin arttığını göster | Çok biçimlilik: her cihaz tüketimini kendi hesaplar | OOP |
| 4 | **Yönetim → Odalar**: "Çalışma Odası" ekle; aynı adı tekrar eklemeye çalış | CRUD, benzersiz ad kontrolü | CRUD, hata yönetimi |
| 5 | **Cihazlar**: Çalışma odasına termostat ekle (değer alanı 16–30 aralığına göre değişir); düzenle; sil | Fabrika deseni, türüne göre form | CRUD, ilişkili tablolar |
| 6 | **Senaryo Çalıştır → Film Modu** | Bir tıkla birden çok cihaz; sonuç mesajı | İlişkili tablolar (Scenes–SceneActions–Devices) |
| 7 | **Senaryolar → Ekle**: "Sabah Modu" (perde %100, mutfak lambası açık) oluştur ve çalıştır | Adım tablosu, değer aralığı kontrolü | CRUD |
| 8 | **Akıllı Asistan (F2)**: "Salondaki lambayı %30 yap ve televizyonu kapat" | Gemini API, function calling; ana ekran kendiliğinden yenilenir | **Yapay zekâ (+10)** |
| 9 | Asistana "Kapı kilidini aç" yaz | Güvenlik kuralı kodda: asistan reddeder | Yapay zekâ, hata yönetimi |
| 10 | **Enerji Önerisi** düğmesi | Cihaz durumuna göre öneriler (cihazları değiştirmez) | Yapay zekâ |
| 11 | **Günlük**: tür = Asistan / Senaryo filtrele, Excel'e aktar | Tüm işlemlerin kaydı, filtre, dışa aktarma | Raporlama |
| 12 | Çıkış yap, normal kullanıcıyla gir | Yönetim düğmeleri görünmez; senaryo çalıştırabilir ama düzenleyemez | Rol tabanlı yetki |
| 13 | Kodda kısa tur: `Models/Device.cs` → `Devices.cs` → `Services/ServiceBase.cs` → `Ai/AssistantBase.cs` → `Ai/GeminiAssistant.cs` | Katmanlar ve OOP | Katmanlı mimari, OOP |

Olası sorular için hazırlık:
- *Neden tek tablo (TPH)?* Cihazların ortak alanları çok, türe özel alan yalnızca `Value`; sorgular basit kalır.
- *API anahtarı nerede?* Kodda ve repoda değil; kullanıcı ortam değişkeninde. `.gitignore` veritabanı ve yerel ayar dosyalarını da dışarıda tutar.
- *Asistan yanlış bir şey yaparsa?* Araçlar girdiyi doğrular; aralık dışı değer, olmayan cihaz ve kilit açma kodda reddedilir, hata modele geri bildirilir.
- *İnternet yoksa?* Asistan anlaşılır bir hata gösterir, uygulamanın geri kalanı çalışmaya devam eder.

# Akıllı Ev Otomasyonu: Proje Planı

Nesne Tabanlı Programlama dersi dönem projesi. Plan, **Dönem Projesi Föyü** kurallarına göre hazırlanmıştır.

## 1. Amaç

Bir evdeki odaları ve akıllı cihazları (lamba, termostat, priz, perde, kamera, kapı kilidi, TV)
tek bir masaüstü uygulamasından yönetmek:

- Kullanıcılar giriş yapar; **Yönetici** her şeyi düzenler, **Kullanıcı** yalnızca cihazları kontrol eder.
- Cihazlar açılıp kapatılır; ayarlanabilir değeri olanlar (parlaklık, sıcaklık, perde açıklığı) değiştirilir.
- Senaryolar ("Evden Çıkış", "Gece Modu") tek tıkla birden çok cihazı yönetir.
- Tüm işlemler **aktivite günlüğüne** yazılır; raporlanabilir ve dışa aktarılabilir.
- **Yapay zeka asistanı** (Gemini API, alternatif Claude API): "Salonu karart, klimayı 22 yap" gibi doğal dil komutlarını uygular,
  günlüğe ve cihaz durumuna bakarak enerji tasarrufu önerileri üretir.

## 2. Föy kurallarına uyum

| Kural | Projede karşılığı |
|---|---|
| Visual Studio + C#, Windows Forms | .NET 10 WinForms projesi |
| **DevExpress arayüz (zorunlu)** | XtraForm, RibbonControl, GridControl, LayoutControl, TileControl, XtraReports/grid dışa aktarma |
| Veritabanı (Access hariç), EF Core önerilir | SQLite + Entity Framework Core 10 |
| GitHub, düzenli commit, README | Her aşama ayrı dal ve küçük, anlamlı commit'ler; README |
| Gizli bilgiler repoya girmez | API anahtarı ortam değişkeninden okunur (`GEMINI_API_KEY` veya `ANTHROPIC_API_KEY`); `.gitignore` |
| **Yapay zeka (zorunlu, +10)** | Gemini API (ücretsiz katman, function calling), alternatif Claude API; doğal dil komutları + enerji önerisi ✅ |
| OOP kavramları | Bkz. bölüm 4 |
| CRUD + birden fazla ilişkili tablo | Users, Rooms, Devices, Scenes, SceneActions, ActivityLogs |
| Girdi doğrulama, anlamlı hata mesajları | Property'lerde doğrulama + `ValidationException` + kullanıcıya mesaj |
| (Opsiyonel) Raporlama / dışa aktarma | Aktivite günlüğü ve cihaz listesi Excel/PDF |

## 3. Mimari (katmanlı)

```
UI (Forms, DevExpress)
   │  yalnızca servisleri çağırır
Business (Services)      AuthService, DeviceService, RoomService, UserService, SceneService, ActivityLogService; Ai: IAiAssistant, AssistantBase, GeminiAssistant, ClaudeAssistant
   │  IRepository<T> üzerinden
DataAccess (Data)        SmartHomeDbContext, Repository<T>, DbSeeder
   │
Entities (Models)        EntityBase, Device ve alt sınıfları, Room, User, Scene, ActivityLog
```

Klasörler: `Models/`, `Data/`, `Services/`, `Security/`, `Forms/`, `Migrations/`.

## 4. OOP kavramları nerede?

| Kavram | Kullanım |
|---|---|
| Sınıf ve nesne | Room, User, Scene, ActivityLog ve cihaz sınıfları |
| Kapsülleme | Doğrulamalı property'ler (boş ad, değer aralığı), `private set`, servislerde gizli repository |
| Soyut sınıf | `EntityBase`, `Device`, `AdjustableDevice`, `AssistantTool` |
| Kalıtım | `Light`, `Thermostat`, `Curtain` : `AdjustableDevice` : `Device`; `SmartPlug`, `Camera`, `DoorLock`, `Television` : `Device` (EF Core TPH); arayüzde `RoomManagementForm` vb. : `ManagementFormBase`, `RoomEditDialog` vb. : `EditDialogBase` |
| Çok biçimlilik | `StatusText`, `EstimatedPowerWatts`, `TurnOn/TurnOff` her cihazda farklı (`override`) |
| Interface | `IAdjustable`, `IRepository<T>`, `IAiAssistant` |
| Generic yapılar | `Repository<T> where T : EntityBase`, `List<T>`, `Dictionary<DeviceType, Func<Device>>` (fabrika) |
| İstisna yönetimi | Servislerde `try/catch`, `ValidationException`, veritabanı/HTTP hataları için kullanıcı mesajı |

## 5. Veritabanı tasarımı

- **Users** (Id, Username *benzersiz*, PasswordHash, Role)
- **Rooms** (Id, RoomName, Floor)
- **Devices** (Id, DeviceName, DeviceType *ayırıcı*, IsActive, Value, RoomId → Rooms)
- **Scenes** (Id, Name, Description)
- **SceneActions** (Id, SceneId → Scenes, DeviceId → Devices, TurnOn, Value)
- **ActivityLogs** (Id, Timestamp, Username, Category: Giriş/Cihaz/Senaryo/Asistan/Yönetim, Message). Kullanıcı adı metin olarak tutulur; kullanıcı silinse de geçmiş kayıt korunur.

## 6. Aşamalar

### Aşama 1: Temel altyapı ✅
- [x] Modeller, enum'lar, şifre hash'leme, benzersiz kullanıcı adı
- [x] Otomatik migration + örnek veri, `.gitignore`

### Aşama 2: Giriş ekranı ✅
- [x] LoginForm, AuthService, Session

### Aşama 3: OOP yeniden tasarımı ve katmanlar
- [x] Soyut `Device` + alt sınıflar (TPH), `IAdjustable`, cihaz fabrikası
- [x] `EntityBase`, `IRepository<T>` / `Repository<T>`
- [x] Servis katmanı: DeviceService, RoomService, UserService; `ValidationException`
- [x] README

### Aşama 4: DevExpress arayüz ✅
- [x] DevExpress 26.1 paketleri (`DevExpress.Win.Design`), WXI teması
- [x] Giriş ekranı: XtraForm, TextEdit, CheckEdit, SimpleButton
- [x] Ana ekran: RibbonForm, Ribbon menü, durum çubuğu, tema galerisi
- [x] Oda ve cihaz GridControl'leri; satırda ToggleSwitch ve türe göre TrackBar
- [x] "Tümünü Kapat" ve cihaz listesini Excel/PDF'e aktarma

### Aşama 5: CRUD ekranları ✅
- [x] Ortak temel formlar: `ManagementFormBase` (liste + Ekle/Düzenle/Sil), `EditDialogBase` (LayoutControl, generic `AddField`)
- [x] Oda ekle/düzenle/sil
- [x] Cihaz ekle/düzenle/sil (tür, oda, türe göre değer aralığı)
- [x] Kullanıcı yönetimi (yalnızca Yönetici): ekle, sil, rol, şifre sıfırlama
- [x] Her kullanıcı için Şifre Değiştir; Yönetim menüsü yalnızca yöneticiye görünür

### Aşama 6: Senaryolar ve aktivite günlüğü ✅
- [x] Scenes, SceneActions, ActivityLogs tabloları (migration `ScenesAndActivityLog`), 4 örnek senaryo
- [x] Senaryo oluştur/düzenle/sil (yönetici), çalıştır (herkes); Ribbon'da "Senaryo Çalıştır" açılır menüsü
- [x] Tüm işlemler günlüğe yazılır (`ServiceBase.Log`, işlemle aynı SaveChanges)
- [x] Günlük ekranı: tarih/tür/metin filtresi; Excel/PDF dışa aktarma; yönetici için eski kayıt temizleme

### Aşama 7: Yapay zeka asistanı ✅
- [x] `IAiAssistant` + `ClaudeAssistant` (resmî Anthropic C# SDK, Messages API, tool use ile cihaz komutları)
- [x] Ücretsiz `GeminiAssistant` ve ortak `AssistantBase` (varsayılan sağlayıcı)
- [x] Gerçek Gemini anahtarıyla deneme: komut, kapı kilidi reddi ve enerji önerisi
- [x] Soyut `AssistantTool` ve araçlar: `list_devices`, `set_device_power`, `set_device_value`
- [x] Asistan penceresi: doğal dil komutu → cihaz işlemleri → sonuç mesajı; ana ekran otomatik yenilenir
- [x] "Enerji önerisi al" düğmesi (yalnızca okuma aracıyla, cihazları değiştirmez)
- [x] API anahtarı yoksa/hata olursa anlaşılır mesaj; kapı kilidi asistanla açılamaz

### Aşama 8: Teslim
- [x] Hata yönetimi gözden geçirme (genel hata yakalayıcı, günlük hatası girişi engellemez), son testler: 83 otomatik kontrol başarılı
- [x] README'ye ekran görüntüleri
- [x] Final raporu, örnek rapor düzeninde: [Rapor/Reyyan_Demir_235542014_Rapor.pdf](Rapor/Reyyan_Demir_235542014_Rapor.pdf)
- [x] Kurulum dosyası betiği (Inno Setup): [Kurulum/setup.iss](Kurulum/setup.iss)
- [x] Sunum/demo senaryosu: [docs/demo-senaryosu.md](docs/demo-senaryosu.md)
- [x] Repo herkese açık (public)

## 7. Notlar

- **DevExpress deneme süresi 30 gündür.** Kurulumu Aşama 4'e başlarken yapın; teslim tarihi bu süre içinde kalmalı.
- **Akademik dürüstlük:** Föy gereği, geliştirmede yapay zeka araçlarından (Claude Code) yararlanıldığı raporda belirtilmelidir.
  Commit'lerdeki `Co-Authored-By` satırları da bunu gösterir. Demo ve sunumda kodun her bölümünü açıklayabilmek gerekir.

## 8. Varsayılan giriş

İlk çalıştırmada veritabanı boşsa oluşturulur: kullanıcı adı `admin`, şifre `admin123`.

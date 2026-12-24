# Akıllı Ev Otomasyonu

Evdeki odaları ve akıllı cihazları (lamba, termostat, priz, perde, kamera, kapı kilidi, televizyon)
tek bir masaüstü uygulamasından yönetmek için geliştirilen bir Windows Forms uygulaması.
Nesne Tabanlı Programlama dersi dönem projesidir.

> Yol haritası ve föy kurallarına uyum için [PLAN.md](PLAN.md) dosyasına bakın.

## Ekran görüntüleri

| Giriş | Ana ekran |
|---|---|
| ![Giriş ekranı](docs/screenshots/giris.png) | ![Ana ekran](docs/screenshots/ana-ekran-oda.png) |

![Tüm cihazlar](docs/screenshots/ana-ekran-tum-cihazlar.png)

| Cihaz yönetimi | Yeni cihaz |
|---|---|
| ![Cihaz yönetimi](docs/screenshots/cihaz-yonetimi.png) | ![Yeni cihaz](docs/screenshots/cihaz-ekle.png) |

| Oda yönetimi | Kullanıcı yönetimi |
|---|---|
| ![Oda yönetimi](docs/screenshots/oda-yonetimi.png) | ![Kullanıcı yönetimi](docs/screenshots/kullanici-yonetimi.png) |

| Senaryolar | Senaryo düzenleme |
|---|---|
| ![Senaryolar](docs/screenshots/senaryolar.png) | ![Senaryo düzenleme](docs/screenshots/senaryo-duzenle.png) |

| Akıllı asistan | Aktivite günlüğü |
|---|---|
| ![Akıllı asistan](docs/screenshots/asistan.png) | ![Aktivite günlüğü](docs/screenshots/gunluk.png) |

## Özellikler

- Kullanıcı girişi; **Yönetici** ve **Kullanıcı** rolleri
- Şifreler PBKDF2 (SHA-256) ile hash'lenerek saklanır
- DevExpress arayüz: Ribbon menü, GridControl, tema seçimi
- Cihazları tablodan açma/kapatma (ToggleSwitch); parlaklık, sıcaklık ve perde açıklığını kaydırıcıyla ayarlama
- Cihaz türüne göre anlık tahmini enerji tüketimi ve toplamlar
- "Tümünü Kapat" (kapı kilidi ve kameralar hariç)
- Cihaz listesini Excel veya PDF olarak dışa aktarma
- **Yönetim ekranları** (yalnızca Yönetici): oda, cihaz ve kullanıcı ekleme, listeleme, düzenleme, silme; tabloda arama
- Kullanıcı rolü değiştirme, şifre sıfırlama; her kullanıcı için kendi şifresini değiştirme
- Girdi doğrulama ve anlamlı uyarılar (boş ad, aynı oda/kullanıcı adı, değer aralığı, son yöneticiyi silme engeli vb.)
- İlk açılışta veritabanı ve örnek veri otomatik oluşturulur
- **Yapay zekâ asistanı (Google Gemini API):** doğal dil komutlarıyla cihaz kontrolü
  ("salondaki lambayı %40 yap", "yatak odası termostatını 24 dereceye ayarla") ve
  cihazların anlık durumuna göre **enerji tasarrufu önerileri**
- **Senaryolar:** tek tıkla birden çok cihazı ayarlama ("Evden Çıkış", "Eve Geliş", "Gece Modu", "Film Modu");
  yönetici senaryo ekler/düzenler, her kullanıcı çalıştırabilir
- **Aktivite günlüğü:** girişler, cihaz işlemleri, senaryolar, asistan komutları ve yönetim işlemleri
  kullanıcı ve zamanla kaydedilir; tarih, tür ve metinle filtrelenir, Excel/PDF olarak dışa aktarılır

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / ortam | C#, .NET 10, Visual Studio 2026 |
| Arayüz | Windows Forms, DevExpress WinForms 26.1 |
| Veritabanı | SQLite |
| Veri erişimi | Entity Framework Core 10 (Code First, migration) |
| Yapay zeka | Google Gemini API (REST, function calling); alternatif: Anthropic Claude API (resmî `Anthropic` C# SDK) |

## Kurulum ve çalıştırma

1. [.NET 10 SDK](https://dotnet.microsoft.com/download) ve Visual Studio 2026'yı (".NET masaüstü geliştirme" iş yükü) kurun.
2. **DevExpress 26.1** WinForms bileşenlerini kurun (deneme sürümü: devexpress.com/products/try,
   "Birleşik Bileşen Yükleyici"). Yükleyici, DevExpress NuGet kaynağını ve lisans anahtarını otomatik ayarlar.
3. Repoyu klonlayın:
   ```powershell
   git clone https://github.com/reyyandemir07/SmartHomeAutomat-on.git
   ```
4. `SmartHomeAutomatıon.slnx` dosyasını Visual Studio ile açıp **F5** ile çalıştırın.
   Komut satırından çalıştırmak için:
   ```powershell
   dotnet run --project WinFormsApp1
   ```
5. Varsayılan giriş bilgileri: kullanıcı adı `admin`, şifre `admin123`.

Veritabanı (`smart_home.db`) uygulamanın çalıştığı klasörde ilk açılışta oluşturulur ve repoya eklenmez.

### Yapay zekâ asistanı (Gemini API)

Asistan için bir API anahtarı gerekir. Google Gemini'nin ücretsiz katmanı yeterlidir, kredi kartı istemez.
Anahtar **koda ve repoya yazılmaz**; uygulama onu `GEMINI_API_KEY` ortam değişkeninden okur.

1. [aistudio.google.com](https://aistudio.google.com) adresine Google hesabınızla girip **Get API key** ile bir anahtar oluşturun.
2. Kendi PowerShell pencerenizde anahtarı kullanıcı ortam değişkeni olarak kaydedin (`<anahtar>` yerine kendi anahtarınızı yazın):
   ```powershell
   [Environment]::SetEnvironmentVariable("GEMINI_API_KEY", "<anahtar>", "User")
   ```
3. Visual Studio'yu kapatıp yeniden açın ve uygulamayı çalıştırın. Ribbon'daki **Akıllı Asistan** (F2) penceresini açın.

Ücretsiz katmanda gönderilen içerik (komutlar, oda ve cihaz adları) Google tarafından ürün geliştirmede
kullanılabilir; asistana kişisel bilgi yazmayın.

**Alternatif:** Anthropic Claude API de desteklenir (ücretlidir). `GEMINI_API_KEY` tanımlı değilken
`ANTHROPIC_API_KEY` tanımlanırsa uygulama kendiliğinden Claude'u kullanır.

Anahtar yoksa, geçersizse ya da internet bağlantısı yoksa uygulama çökmez; asistan penceresinde
anlaşılır bir hata mesajı gösterilir. Uygulamanın geri kalanı anahtarsız da çalışır.

### Migration eklemek

EF Core aracı projede yerel araç olarak tanımlıdır:

```powershell
dotnet tool restore
dotnet ef migrations add <MigrationAdi> --project WinFormsApp1
```

## Mimari

Katmanlı bir yapı kullanılır; arayüz veritabanına doğrudan erişmez:

```
Forms (arayüz)  →  Services (iş mantığı)  →  Data (EF Core, Repository<T>)  →  Models (varlıklar)
```

| Klasör | İçerik |
|---|---|
| `Models/` | `EntityBase`, soyut `Device` ve alt sınıfları, `IAdjustable`, `Room`, `User`, `Scene`, `SceneAction`, `ActivityLog`, `DeviceFactory` |
| `Data/` | `SmartHomeDbContext`, `IRepository<T>`, `Repository<T>`, `DbSeeder` |
| `Services/` | `ServiceBase`, `AuthService`, `RoomService`, `DeviceService`, `UserService`, `SceneService`, `ActivityLogService` |
| `Security/` | `PasswordHasher` |
| `Ai/` | `IAiAssistant`, soyut `AssistantBase<TMessage>` ve alt sınıfları `GeminiAssistant` / `ClaudeAssistant`, `AssistantFactory`, `ApiKeys`, soyut `AssistantTool` ve araçları (`ListDevicesTool`, `SetDevicePowerTool`, `SetDeviceValueTool`) |
| `Forms/` | `LoginForm` (XtraForm), `MainForm` (RibbonForm), tablo satır modelleri (`RoomRow`, `DeviceRow`) |
| `Forms/Common/` | `ManagementFormBase` (liste ekranlarının atası), `EditDialogBase` (ekle/düzenle pencerelerinin atası) |
| `Forms/Rooms`, `Forms/Devices`, `Forms/Users` | Yönetim ekranları ve ekle/düzenle pencereleri |
| `Forms/Scenes` | Senaryo listesi/çalıştırma ve senaryo düzenleme (adım tablosu) |
| `Forms/ActivityLogForm` | Aktivite günlüğü (filtre, dışa aktarma) |
| `Forms/AssistantForm` | Yapay zekâ asistanı penceresi |

### Yapay zekâ asistanı nasıl çalışır?

1. Kullanıcının mesajı, cihaz araçlarının (tool) tanımlarıyla birlikte modele gönderilir (`gemini-3.6-flash`).
2. Model bir işlem yapmak isterse araç çağırır (ör. `set_device_value(device_id: 3, value: 40)`).
3. `AssistantBase` aracı yerelde, `DeviceService` üzerinden çalıştırır; sonuç modele geri gönderilir.
4. Model son cevabını yazana kadar döngü sürer; ana ekran değişen cihazlarla yenilenir.

Güvenlik kuralları kodda uygulanır: asistan kapı kilidini **açamaz**, değer aralıklarının dışına çıkamaz
ve kullanıcının yetkisi dışındaki işlemleri (cihaz ekleme/silme) yapamaz. Enerji önerisi ayrı bir
konuşmada yalnızca okuma aracıyla üretilir, yani cihazları değiştiremez.

### Cihaz sınıf hiyerarşisi

```
EntityBase (soyut)
└── Device (soyut)            DeviceName, IsActive, Room · TurnOn/TurnOff · StatusText · EstimatedPowerWatts
    ├── AdjustableDevice (soyut, IAdjustable)   Value, MinValue, MaxValue, Unit, SetValue
    │   ├── Light          0-100 %
    │   ├── Thermostat     16-30 °C
    │   └── Curtain        0-100 %
    ├── SmartPlug
    ├── Camera
    ├── DoorLock
    └── Television
```

Tüm cihazlar veritabanında tek `Devices` tablosunda tutulur (Table-Per-Hierarchy); `DeviceType` sütunu hangi
sınıf olduğunu belirtir.

## Veritabanı

| Tablo | Alanlar |
|---|---|
| Users | Id, Username (benzersiz), PasswordHash, Role |
| Rooms | Id, RoomName, Floor |
| Devices | Id, DeviceName, DeviceType, IsActive, Value, RoomId → Rooms |
| Scenes | Id, Name (benzersiz), Description |
| SceneActions | Id, SceneId → Scenes, DeviceId → Devices, TurnOn, Value |
| ActivityLogs | Id, Timestamp, Username, Category, Message |

İlişkiler: bir oda birçok cihaz içerir; bir senaryo birçok adım içerir ve her adım bir cihazı ayarlar
(oda, senaryo veya cihaz silinince bağlı kayıtlar da silinir). Günlük kayıtları işlemle aynı
`SaveChanges` içinde yazılır.

## Belgeler

- [PLAN.md](PLAN.md): föy kurallarına uyum, mimari ve aşamalar
- [Final raporu (PDF)](Rapor/Reyyan_Demir_235542014_Rapor.pdf): UML diyagramları, ER şeması, tüm formlar ve kurulum adımları
- [Kurulum/setup.iss](Kurulum/setup.iss): kurulum dosyasını (.exe) üreten Inno Setup betiği
- [docs/demo-senaryosu.md](docs/demo-senaryosu.md): canlı demo adımları

## Yapay zeka kullanımı hakkında

Bu projenin geliştirilmesinde kod yardımı için yapay zeka aracı (Claude Code) kullanılmıştır;
ilgili commit'ler `Co-Authored-By` satırıyla işaretlenmiştir.

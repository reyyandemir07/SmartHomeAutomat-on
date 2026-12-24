# Akıllı Ev Otomasyonu: Dönem Projesi Raporu (TASLAK)

> Bu dosya raporun **taslağıdır**. Köşeli parantezli yerleri (`[...]`) kendi bilgilerinizle doldurun,
> metni kendi cümlelerinizle gözden geçirin ve Word/PDF'e aktarırken ekran görüntülerini
> `docs/screenshots/` klasöründen ekleyin.

---

## 1. Kapak

- **Ders:** Nesne Tabanlı Programlama
- **Proje adı:** Akıllı Ev Otomasyonu
- **Öğrenci:** [Ad Soyad], [Öğrenci No]
- **Öğretim üyesi:** [Ad Soyad]
- **Tarih:** [Teslim tarihi]
- **GitHub:** https://github.com/reyyandemir07/SmartHomeAutomat-on

## 2. Özet

Akıllı Ev Otomasyonu, evdeki odaları ve akıllı cihazları (lamba, termostat, akıllı priz, perde,
kamera, kapı kilidi, televizyon) tek bir masaüstü uygulamasından yönetmeyi sağlayan bir Windows Forms
uygulamasıdır. Kullanıcılar rol tabanlı olarak giriş yapar; yönetici oda, cihaz, kullanıcı ve senaryo
kayıtlarını yönetir, her kullanıcı cihazları kontrol edip senaryo çalıştırabilir. Tüm işlemler aktivite
günlüğüne kaydedilir. Uygulamanın yapay zekâ özelliği, Google Gemini API ile çalışan bir asistandır:
kullanıcı "salondaki lambayı %40 yap" gibi doğal dil komutları yazar, asistan bu komutları cihaz
işlemlerine çevirir. Ayrıca cihazların anlık durumuna göre enerji tasarrufu önerileri üretir.
Proje katmanlı mimariyle geliştirilmiş, soyut sınıf, kalıtım, çok biçimlilik, arayüz ve generic yapılar
gibi nesne tabanlı programlama kavramları belirgin şekilde kullanılmıştır.

## 3. Kullanılan teknolojiler

| Alan | Teknoloji | Neden |
|---|---|---|
| Dil / ortam | C#, .NET 10, Visual Studio 2026 | Föy gereği |
| Arayüz | Windows Forms + DevExpress WinForms 26.1 (Ribbon, GridControl, LayoutControl, ToggleSwitch, TrackBar) | Föyde DevExpress zorunlu |
| Veritabanı | SQLite | Kurulum gerektirmeyen dosya tabanlı veritabanı (Access yasak) |
| Veri erişimi | Entity Framework Core 10 (Code First, migration) | Tablolar sınıflardan üretilir, şema değişiklikleri migration ile izlenir |
| Güvenlik | PBKDF2-SHA256 şifre hash'leme | Düz şifre saklanmaz |
| Yapay zekâ | Google Gemini API (REST, function calling); alternatif: Anthropic Claude API | Doğal dil komutları ve öneri üretimi; Gemini'nin ücretsiz katmanı var |
| Sürüm kontrolü | Git, GitHub (aşama başına dal + pull request) | Föy gereği |

## 4. Veritabanı (ER şeması)

```mermaid
erDiagram
    Users {
        int Id PK
        string Username UK
        string PasswordHash
        string Role
    }
    Rooms {
        int Id PK
        string RoomName
        string Floor
    }
    Devices {
        int Id PK
        string DeviceName
        string DeviceType "TPH ayırıcı"
        bool IsActive
        int Value "boş olabilir"
        int RoomId FK
    }
    Scenes {
        int Id PK
        string Name UK
        string Description
    }
    SceneActions {
        int Id PK
        int SceneId FK
        int DeviceId FK
        bool TurnOn
        int Value "boş olabilir"
    }
    ActivityLogs {
        int Id PK
        datetime Timestamp
        string Username
        string Category
        string Message
    }
    Rooms ||--o{ Devices : "içerir"
    Scenes ||--o{ SceneActions : "adımları"
    Devices ||--o{ SceneActions : "ayarlanır"
```

- Bir oda birden çok cihaz içerir; oda silinince cihazları da silinir.
- Bir senaryo birden çok adımdan oluşur; her adım bir cihazı açar/kapatır ve isteğe bağlı değer verir.
- Tüm cihaz türleri tek `Devices` tablosunda tutulur (**Table-Per-Hierarchy**); `DeviceType` sütunu
  satırın hangi alt sınıfa (Light, Thermostat...) ait olduğunu belirtir.
- `ActivityLogs` kullanıcı adını metin olarak tutar; kullanıcı silinse de geçmiş kayıt korunur.

## 5. Sınıf yapısı ve OOP kullanımı

### 5.1 Katmanlar

```
Forms (arayüz) → Services (iş kuralları, yetki) → Data (EF Core, Repository<T>) → Models (varlıklar)
                ↘ Ai (Gemini/Claude asistanı, araçlar) → Services
```

Arayüz veritabanına doğrudan erişmez; her işlem bir servis üzerinden yapılır. Servisler kısa ömürlü
`DbContext` açar, yetkiyi kontrol eder, hatayı kullanıcıya gösterilebilir mesaja çevirir ve işlemi
günlüğe yazar.

### 5.2 Cihaz hiyerarşisi

```mermaid
classDiagram
    class EntityBase { <<abstract>> +int Id }
    class Device {
        <<abstract>>
        +string DeviceName
        +bool IsActive
        +DeviceType Type*
        +double EstimatedPowerWatts*
        +string StatusText
        +TurnOn()
        +TurnOff()
    }
    class IAdjustable {
        <<interface>>
        +int Value
        +int MinValue
        +int MaxValue
        +string Unit
        +SetValue(int)
    }
    class AdjustableDevice { <<abstract>> }
    EntityBase <|-- Device
    EntityBase <|-- Room
    EntityBase <|-- User
    EntityBase <|-- Scene
    EntityBase <|-- SceneAction
    EntityBase <|-- ActivityLog
    Device <|-- AdjustableDevice
    IAdjustable <|.. AdjustableDevice
    AdjustableDevice <|-- Light
    AdjustableDevice <|-- Thermostat
    AdjustableDevice <|-- Curtain
    Device <|-- SmartPlug
    Device <|-- Camera
    Device <|-- DoorLock
    Device <|-- Television
```

### 5.3 OOP kavramları nerede kullanıldı?

| Kavram | Projedeki karşılığı |
|---|---|
| Sınıf / nesne | `Room`, `User`, `Scene`, `SceneAction`, `ActivityLog`, cihaz sınıfları, servisler |
| Kapsülleme | Doğrulama property setter'larında: boş oda adı, kullanıcı adı kuralları, değer aralığı (`ValidationException`). `IsActive` ve `Value` dışarıdan doğrudan değiştirilemez (`protected set`); yalnızca `TurnOn/TurnOff/SetValue` ile değişir |
| Soyut sınıf | `EntityBase`, `Device`, `AdjustableDevice`, `ServiceBase`, `AssistantTool`, `AssistantBase<TMessage>` |
| Kalıtım | 7 cihaz sınıfı; `RoomService` vb. : `ServiceBase`; arayüzde `RoomManagementForm` vb. : `ManagementFormBase`, `RoomEditDialog` vb. : `EditDialogBase`; `ListDevicesTool` vb. : `AssistantTool`; `GeminiAssistant` ve `ClaudeAssistant` : `AssistantBase` |
| Çok biçimlilik | `StatusText` (kamera "Kayıtta", kilit "Kilitli"), `EstimatedPowerWatts` (termostat sıcaklık farkına göre), `TurnOn/TurnOff` her cihazda farklı; asistan araçlarının `Execute` metodu; yönetim ekranlarında `LoadRows/AddItem/EditItem` |
| Interface | `IAdjustable`, `IRepository<T>`, `IAiAssistant` (arayüz yalnızca bu soyutlamayı bilir; testte sahte asistan kullanıldı) |
| Generic | `Repository<T> where T : EntityBase`, `EditDialogBase.AddField<TEditor>`, `Execute<TResult>` |
| Fabrika deseni | `DeviceFactory`: `Dictionary<DeviceType, Func<Device>>` ile türe göre nesne üretir; `AssistantFactory`: tanımlı API anahtarına göre asistan seçer |
| Şablon metot deseni | `AssistantBase` araç döngüsünü yazar; alt sınıflar yalnızca kendi API'lerine özgü adımları (`SendAsync`, `CreateToolResultMessage`, `Describe`) tanımlar |
| İstisna yönetimi | `ValidationException` (kullanıcı hatası), `UnauthorizedAccessException` (yetki), `DbUpdateException` → anlaşılır mesaj, `AiUnavailableException` (API anahtarı yok, ağ hatası, kota) |

### 5.4 Yapay zekâ asistanının çalışması

1. Kullanıcı mesajı ve araç tanımları (`list_devices`, `set_device_power`, `set_device_value`)
   modele (Gemini) gönderilir.
2. Model gerekirse bir araç çağırır; `AssistantBase` aracı yerelde `DeviceService` ile çalıştırır
   ve sonucu modele geri yollar. Model son cevabını yazana kadar döngü sürer.
3. Güvenlik kuralları modelin insafına bırakılmaz, **kodda** uygulanır: asistan kapı kilidini açamaz,
   değer aralığı dışına çıkamaz, cihaz ekleme/silme gibi yetki isteyen işlemleri yapamaz.
4. Enerji önerisi ayrı bir konuşmada yalnızca okuma aracıyla üretilir, yani cihazları değiştiremez.
5. API anahtarı koda/repoya yazılmaz; `GEMINI_API_KEY` ortam değişkeninden okunur.

## 6. Ekran görüntüleri

> Word'e aktarırken aşağıdaki dosyaları ekleyin ve her birinin altına bir cümlelik açıklama yazın.

| Dosya | Ekran |
|---|---|
| `docs/screenshots/giris.png` | Giriş ekranı |
| `docs/screenshots/ana-ekran-tum-cihazlar.png` | Ana ekran: Ribbon menü, odalar ve cihaz tablosu |
| `docs/screenshots/ana-ekran-oda.png` | Ana ekran: tek oda seçili |
| `docs/screenshots/oda-yonetimi.png` | Oda yönetimi |
| `docs/screenshots/cihaz-yonetimi.png`, `cihaz-ekle.png` | Cihaz yönetimi ve yeni cihaz penceresi |
| `docs/screenshots/kullanici-yonetimi.png` | Kullanıcı yönetimi |
| `docs/screenshots/senaryolar.png`, `senaryo-duzenle.png` | Senaryo listesi ve senaryo düzenleme |
| `docs/screenshots/asistan.png` | Yapay zekâ asistanı |
| `docs/screenshots/gunluk.png` | Aktivite günlüğü |
| *[ekleyin]* | Asistanla gerçek bir komut ve enerji önerisi (API anahtarı ayarlandıktan sonra) |

## 7. Karşılaşılan zorluklar ve çözümler

- **Cihaz türlerini veritabanında tutmak:** Her cihaz türü ayrı sınıf olunca tek tabloda saklamak
  gerekti. EF Core'un Table-Per-Hierarchy yaklaşımı ve `DeviceType` ayırıcı sütunu kullanıldı; yalnızca
  ayarlanabilir cihazlarda dolu olan `Value` sütunu için ayrı bir migration ile sütun boş olabilir yapıldı.
- **DevExpress ile isim çakışması:** DevExpress eklendikten sonra `Path` sınıfı belirsiz hale geldi;
  `System.IO.Path` olarak tam adıyla yazılarak çözüldü.
- **Form gösterilmeden tablo sütunları:** DevExpress tablosunda `PopulateColumns()` form ekrana gelmeden
  sütun üretmediği için pencere açılırken hata alındı. Sütunlar kodda açıkça tanımlandı.
- **Türkçe karakterli arama:** SQLite'ın `lower()` fonksiyonu Ş, İ, Ç gibi harfleri dönüştürmediği için
  günlük araması bellekte, kültüre duyarlı karşılaştırmayla yapıldı.
- **Yapay zekâ güvenliği:** Modelin her isteği yerine getirmemesi gerekiyordu (ör. kapı kilidini açmak).
  Kural sistem komutuna yazılmakla kalmadı, araç sınıfının içinde kodla engellendi.
- **API anahtarının gizliliği:** Föy gereği anahtar repoya yüklenmemeli. Anahtar ortam değişkeninden
  okunur; anahtar yoksa uygulama çökmez, asistan penceresi anlaşılır bir mesaj gösterir.
- **Yapay zekâ servisinin ücreti:** Asistan önce Claude API ile yazıldı, ancak bu servisin ücretsiz katmanı
  yok. Arayüz `IAiAssistant` soyutlamasına bağlı olduğu için ücretsiz katmanı olan Gemini, ekran ve araç
  kodları neredeyse hiç değişmeden ikinci bir sınıf olarak eklendi.
- [Kendi yaşadığınız başka bir zorluğu ekleyin.]

## 8. Sonuç

[2-3 paragraf: Projede neler öğrendiniz (katmanlı mimari, OOP kavramlarının gerçek bir uygulamada
kullanımı, EF Core, DevExpress, bir yapay zekâ API'sini uygulamaya bağlamak), projenin eksikleri ve
geliştirilebilecek yönler (ör. zamanlanmış senaryolar, gerçek cihaz/IoT bağlantısı, mobil arayüz).]

**GitHub deposu:** https://github.com/reyyandemir07/SmartHomeAutomat-on

### Yapay zekâ kullanımı beyanı

Bu projenin geliştirilmesinde yapay zekâ araçlarından yararlanılmıştır:

- **Claude Code (Anthropic):** planlama, kod yazımı, hata ayıklama ve dokümantasyon sürecinde
  yardımcı olarak kullanıldı. Yapay zekâ ile birlikte yazılan commit'ler `Co-Authored-By: Claude`
  satırıyla işaretlenmiştir; commit geçmişi geliştirmenin gerçek sırasını ve tarihlerini gösterir.
- **Google Gemini API:** uygulamanın kendisindeki asistan özelliği (doğal dil komutları, enerji önerileri).

[Kendi katkınızı açıkça yazın: hangi kararları siz verdiniz, hangi kısımları test ettiniz/değiştirdiniz,
kodun hangi bölümlerini açıklayabildiğinizi belirtin. Sunumda kodu anlatabilmeniz beklenir.]

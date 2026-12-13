# Akıllı Ev Otomasyonu: Proje Planı

## 1. Amaç

Bir evdeki odaları ve bu odalardaki akıllı cihazları (lamba, klima/termostat, priz, perde,
kamera, kapı kilidi vb.) tek bir masaüstü uygulamasından yönetmek:

- Kullanıcılar giriş yapar; **Yönetici** her şeyi düzenleyebilir, **Kullanıcı** yalnızca cihazları kontrol eder.
- Cihazlar açılıp kapatılabilir; ayarlanabilir değeri olanlar (parlaklık %, sıcaklık °C, perde açıklığı %) değiştirilebilir.
- Senaryolar ("Evden Çıkış", "Gece Modu") ile tek tıkla birden çok cihaz yönetilir.
- Zamanlanmış kurallar ("Her gün 07:00'de salon lambasını aç") çalışır.
- Tüm işlemler bir **aktivite günlüğüne** kaydedilir.

## 2. Teknoloji

| Katman | Seçim |
|---|---|
| Arayüz | Windows Forms (.NET 10) |
| Veri erişimi | Entity Framework Core 10 |
| Veritabanı | SQLite (`smart_home.db`, uygulama klasöründe) |
| Şifreleme | PBKDF2 (SHA-256), `System.Security.Cryptography` |
| Test | xUnit + EF Core InMemory/SQLite in-memory (Aşama 6) |

## 3. Klasör yapısı (hedef)

```
SmartHomeAutomatıon/
├─ PLAN.md, README.md, .gitignore, dotnet-tools.json
├─ SmartHomeAutomatıon.slnx
└─ WinFormsApp1/
   ├─ Models/        Room, Device, User, DeviceType, UserRole, Scene, SceneAction, Schedule, ActivityLog
   ├─ Data/          SmartHomeDbContext, DbSeeder
   ├─ Services/      AuthService, DeviceService, SceneService, ScheduleService, ActivityLogger
   ├─ Security/      PasswordHasher
   ├─ Forms/         LoginForm, MainForm, RoomEditForm, DeviceEditForm, UserManagementForm, SceneForm, ...
   ├─ Migrations/
   └─ Program.cs
```

## 4. Veri modeli

- **Room**: Id, RoomName, Floor, Devices
- **Device**: Id, DeviceName, DeviceType (enum), IsActive, Value, RoomId
  - `Value` anlamı türe göre: Lamba = parlaklık 0–100, Termostat = sıcaklık 16–30, Perde = açıklık 0–100, diğerleri kullanılmaz.
- **User**: Id, Username (benzersiz), PasswordHash, Role (Admin/User)
- **Scene** (Aşama 5): Id, Name, Actions → **SceneAction**: DeviceId, TurnOn, Value
- **Schedule** (Aşama 5): Id, DeviceId veya SceneId, Time, Days, IsEnabled
- **ActivityLog** (Aşama 5): Id, Timestamp, Username, Message

## 5. Aşamalar

### Aşama 1: Temel altyapı ✅ (bu dalda)
- [x] Kökteki bozuk/kopya model dosyalarını kaldır, modelleri `Models/` altına taşı ve namespace ver
- [x] `DeviceType` ve `UserRole` enum'ları; nullable uyarılarını giderecek varsayılan değerler
- [x] Şifreleri düz metin yerine hash olarak sakla (`PasswordHash`)
- [x] Kullanıcı adı için benzersiz indeks
- [x] Açılışta otomatik migration + örnek veri (varsayılan yönetici, odalar, cihazlar)
- [x] `.gitignore` (bin/obj/.vs/db dosyaları depoya girmesin)

### Aşama 2: Giriş ekranı ✅ (bu dalda)
- [x] `LoginForm`: kullanıcı adı/şifre, hatalı girişte uyarı
- [x] `AuthService` + oturumdaki kullanıcıyı tutan `Session`
- [x] Başarılı girişte ana pencere açılır

### Aşama 3: Ana panel (kontrol ekranı)
- [ ] Solda oda listesi, sağda seçili odanın cihaz kartları
- [ ] Her kartta: ikon/tür, ad, Aç/Kapat düğmesi, değer kaydırıcısı (türe göre)
- [ ] Değişiklikler anında veritabanına yazılır
- [ ] Üstte özet: açık cihaz sayısı, ortalama sıcaklık

### Aşama 4: Yönetim ekranları (yalnızca Yönetici)
- [ ] Oda ekle/düzenle/sil
- [ ] Cihaz ekle/düzenle/sil, oda değiştir
- [ ] Kullanıcı ekle/sil, rol değiştir, şifre sıfırla
- [ ] Doğrulama: boş ad, aynı kullanıcı adı, değer aralıkları

### Aşama 5: Otomasyon
- [ ] Senaryolar: oluştur, düzenle, tek tıkla çalıştır ("Tümünü Kapat" hazır gelir)
- [ ] Zamanlayıcı: `System.Windows.Forms.Timer` ile dakikada bir kontrol eden kural motoru
- [ ] Aktivite günlüğü ekranı (filtrelenebilir liste)

### Aşama 6: Kalite ve teslim
- [ ] Servis katmanı için birim testleri (xUnit)
- [ ] Hata yönetimi (veritabanı kilitli/bozuk vb.)
- [ ] README: kurulum, ekran görüntüleri, varsayılan giriş bilgileri
- [ ] GitHub'a gönderim, `master`'a birleştirme

### İsteğe bağlı fikirler
- Proje adını `WinFormsApp1` → `SmartHome.App` olarak değiştirmek
- Enerji tüketimi tahmini ve grafikleri
- Sensör simülasyonu (sıcaklık/hareket) ve sensöre bağlı kurallar
- Koyu tema

## 6. Varsayılan giriş

İlk çalıştırmada veritabanı boşsa oluşturulur:

- Kullanıcı adı: `admin`
- Şifre: `admin123` (ilk girişten sonra değiştirilmesi önerilir)

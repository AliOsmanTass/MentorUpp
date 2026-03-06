# MentorUpp

**MentorUpp**, mentor ve mentee eşleştirme, randevu yönetimi ve değerlendirme sistemi sunan bir platformdur. Kullanıcılar mentor profiline başvurabilir, slot bazlı randevu oluşturabilir ve mentorlara değerlendirme bırakabilir.

---

## 🚀 Teknolojiler

### Backend
- **.NET 8** (ASP.NET Core Web API)
- **Entity Framework Core** (ORM)
- **PostgreSQL** (Veritabanı)
- **Npgsql** (PostgreSQL provider)
- **BCrypt.Net** (Şifre hashleme)
- **Swagger/OpenAPI** (API dokümantasyonu)

### Frontend
- *(Yapım aşamasında - Frontend klasörü mevcut)*

---

## 📂 Proje Yapısı

```
MentorUpp/
├── Backend/
│   ├── Application/           # Controllers, DTOs, Services (Uygulama katmanı)
│   │   ├── Controllers/       # API endpoints
│   │   ├── DTOs/              # Data Transfer Objects  
│   │   └── Services/          # Uygulama servisleri (business logic)
│   ├── Domain/                # Domain entities, interfaces, enums
│   │   ├── Entities/          # Veritabanı entity'leri
│   │   ├── Enums/             # Enum tanımları
│   │   ├── Repositories/      # Repository interfaceleri
│   │   └── Services/          # Service interfaceleri
│   ├── Infrastructure/        # Veritabanı yapılandırmaları, repository implementasyonları
│   │   ├── Configrations/     # EF Core entity konfigürasyonları
│   │   ├── Context/           # DbContext
│   │   └── Repositories/      # Repository implementasyonları
│   ├── Migrations/            # EF Core migration dosyaları
│   ├── Properties/            # launchSettings.json
│   ├── Program.cs             # Uygulama başlangıç noktası
│   └── appsettings.json       # Yapılandırma ayarları
└── Frontend/                  # (Geliştirme aşamasında)
```

---

## ⚙️ Kurulum ve Çalıştırma

### Gereksinimler
- **.NET 8 SDK** ([İndir](https://dotnet.microsoft.com/download/dotnet/8.0))
- **PostgreSQL** ([İndir](https://www.postgresql.org/download/))
- **Git**

### Adımlar

1. **Projeyi klonlayın:**
   ```bash
   git clone <repository-url>
   cd MentorUpp
   ```

2. **Veritabanı bağlantısını yapılandırın:**
   
   `Backend/appsettings.json` veya `Backend/appsettings.Development.json` dosyasını açın ve `DefaultConnection` değerini düzenleyin:
   
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=mentorupp;Username=postgres;Password=yourpassword"
   }
   ```

3. **Backend dizinine gidin:**
   ```bash
   cd Backend
   ```

4. **Bağımlılıkları yükleyin (otomatik):**
   ```bash
   dotnet restore
   ```

5. **Veritabanı migration'ını uygulayın:**
   ```bash
   dotnet ef database update
   ```

6. **Uygulamayı çalıştırın:**
   ```bash
   dotnet run
   ```

7. **Tarayıcıda açın:**
   - **HTTPS:** `https://localhost:5001/swagger`
   - **HTTP:** `http://localhost:5000/swagger`

---

## 🔌 API Endpoints

### 🔐 Auth (`/api/auth`)
- `POST /api/auth/register` - Yeni kullanıcı kaydı
- `POST /api/auth/login` - Kullanıcı girişi

### 👨‍🏫 Mentor (`/api/mentor`)
- `GET /api/mentor` - Onaylı mentor listesi
- `GET /api/mentor/{id}` - Mentor detayı
- `POST /api/mentor` - Mentor profili oluşturma

### 📅 Appointment (`/api/appointment`)
- `POST /api/appointment` - Randevu oluşturma
- `PUT /api/appointment/{id}/approve` - Randevu onaylama
- `PUT /api/appointment/{id}/cancel` - Randevu iptal etme
- `GET /api/appointment/mentor/{mentorId}` - Mentora ait randevular
- `GET /api/appointment/mentee/{menteeId}` - Mentee'ye ait randevular

### ⭐ Review (`/api/review`)
- `POST /api/review` - Değerlendirme oluşturma
- `GET /api/review/mentor/{mentorId}` - Mentora ait değerlendirmeler

### 🛡️ Admin (`/api/admin`)
- `PUT /api/admin/mentors/{id}/approve` - Mentor onaylama
- `GET /api/admin/mentors` - Tüm mentorları listeleme

---

## 🗄️ Veritabanı

### Entities (Varlıklar)
- **User** - Kullanıcı bilgileri (Mentee/Mentor/Admin)
- **Mentor** - Mentor profil bilgileri
- **MentorSlot** - Mentor müsaitlik slotları
- **Appointment** - Randevu kayıtları
- **Review** - Mentor değerlendirmeleri
- **Category** - Kategori tanımları
- **MentorCategory** - Mentor-Kategori ilişkisi
- **Campaign** - Kampanya bilgileri

### Migration İşlemleri
```bash
# Yeni migration oluştur
dotnet ef migrations add MigrationName

# Migration'ı veritabanına uygula
dotnet ef database update

# Migration'ı geri al
dotnet ef database update PreviousMigrationName
```

---

## 🧪 Test & Debug

### Debug Profilleri (launchSettings.json)
- **http** - HTTP üzerinden `localhost:5000`, Swagger otomatik açılır
- **https** - HTTPS üzerinden `localhost:5001`, HTTP de `5000`'de aktif
- **IIS Express** - IIS Express ile çalıştırma

### Swagger UI
Uygulama çalışırken `/swagger` endpoint'i API dokümantasyonunu ve test arayüzünü sağlar.

---

## 🏗️ Mimari Yapı

Proje **Clean Architecture** prensiplerine uygun olarak katmanlara ayrılmıştır:

- **Domain Layer** - Core business logic, entities, interfaces
- **Application Layer** - Use cases, DTOs, service implementations
- **Infrastructure Layer** - Database, external services, repository implementations

### Dependency Injection
Tüm servisler ve repository'ler `Program.cs` içinde dependency injection container'a kaydedilir:
```csharp
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMentorService, MentorService>();
// ...
```

---

## 🤝 Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/YeniOzellik`)
3. Değişikliklerinizi commit edin (`git commit -m 'Yeni özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/YeniOzellik`)
5. Pull Request açın

---

## 📝 Lisans

Bu proje [Bitirme Tezi 2025-2026] kapsamında geliştirilmiştir.

---

## 📧 İletişim

Proje ile ilgili sorularınız için issue açabilirsiniz.
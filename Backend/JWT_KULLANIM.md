# JWT ve RBAC Entegrasyonu - Kullanım Kılavuzu

## 🎉 Yapılan Değişiklikler

### 1. JWT Authentication Entegrasyonu
- ✅ JWT token üretimi ve doğrulama
- ✅ Rol tabanlı erişim kontrolü (RBAC)
- ✅ Bearer token desteği
- ✅ Swagger UI'da token girişi

### 2. Yeni Dosyalar
- `Application/DTOs/AuthResponseDto.cs` - JWT token response modeli

### 3. Güncellenen Dosyalar
- `appsettings.json` - JWT konfigürasyonu eklendi
- `MentorUpp.csproj` - JWT NuGet paketleri eklendi
- `Program.cs` - Authentication/Authorization middleware eklendi
- `AuthService.cs` - JWT token üretimi eklendi
- `IAuthService.cs` - Return type değişti (AuthResponseDto döner)
- `AuthController.cs` - Token response döner
- Tüm controller'lara uygun authorization attribute'leri eklendi

---

## 🔐 Roller ve Yetkilendirme

### Roller:
- **Admin**: Tüm işlemler + kullanıcı/mentor yönetimi
- **Mentor**: Mentor işlemleri + randevu yönetimi
- **Mentee**: Temel kullanıcı işlemleri

### Controller Yetkileri:

| Controller | Endpoint | Yetkilendirme |
|-----------|----------|---------------|
| AuthController | POST /register | ⚪ Herkese açık |
| AuthController | POST /login | ⚪ Herkese açık |
| MentorController | GET /mentors | ⚪ Herkese açık |
| MentorController | GET /mentors/{id} | ⚪ Herkese açık |
| MentorController | POST /mentors | 🔒 Giriş gerekli |
| AppointmentController | Tüm endpoint'ler | 🔒 Giriş gerekli |
| ReviewController | POST /reviews | 🔒 Giriş gerekli |
| ReviewController | GET /reviews/mentor/{id} | ⚪ Herkese açık |
| AdminController | Tüm endpoint'ler | 🔴 Sadece Admin |

---

## 🚀 Projeyi Çalıştırma

```bash
cd Backend
dotnet run
```

Swagger UI: http://localhost:5000/swagger

---

## 📝 JWT Token Kullanımı

### 1. Kayıt Ol veya Giriş Yap

**Kayıt Endpoint:**
```http
POST /api/auth/register
Content-Type: application/json

{
  "name": "Ahmet Yılmaz",
  "email": "ahmet@example.com",
  "password": "Sifre123!",
  "phoneNumber": "5551234567"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2026-03-11T15:30:00Z",
  "userId": "guid-burada",
  "name": "Ahmet Yılmaz",
  "email": "ahmet@example.com",
  "role": "Mentee"
}
```

**Giriş Endpoint:**
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "ahmet@example.com",
  "password": "Sifre123!"
}
```

### 2. Token'ı Kullanma

Korumalı endpoint'lere istek yaparken `Authorization` header'ına token ekleyin:

```http
GET /api/appointment/mentee/your-guid
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### 3. Swagger'da Token Kullanımı

1. Swagger UI'ı açın: http://localhost:5000/swagger
2. Sağ üstteki **Authorize** 🔓 butonuna tıklayın
3. `Bearer {token}` formatında token'ı yapıştırın (sadece token kısmını)
4. **Authorize** butonuna tıklayın
5. Artık korumalı endpoint'leri test edebilirsiniz

---

## 🧪 Test Senaryoları

### Senaryo 1: Normal Kullanıcı (Mentee)

```bash
# 1. Kayıt ol
POST /api/auth/register
{
  "name": "Ayşe Demir",
  "email": "ayse@example.com",
  "password": "Test123!",
  "phoneNumber": "5559876543"
}

# 2. Dönen token'ı kullanarak randevu oluştur
POST /api/appointment
Authorization: Bearer {token}
{
  "menteeId": "your-user-id",
  "slotId": "slot-guid",
  "notes": "Python öğrenmek istiyorum"
}

# 3. Kendi randevularını görüntüle
GET /api/appointment/mentee/{your-user-id}
Authorization: Bearer {token}
```

### Senaryo 2: Mentor Profili Oluşturma

```bash
# 1. Giriş yap
POST /api/auth/login
{
  "email": "ayse@example.com",
  "password": "Test123!"
}

# 2. Mentor profili oluştur
POST /api/mentor?userId={your-user-id}
Authorization: Bearer {token}
{
  "bio": "10 yıllık Python geliştirici",
  "expertise": "Python, Django, FastAPI",
  "hourlyRate": 500
}
```

### Senaryo 3: Admin İşlemleri

```bash
# Not: Veritabanında manuel olarak bir kullanıcının Role değerini 'Admin' yapmanız gerekir

# Admin olarak giriş yap
POST /api/auth/login
{
  "email": "admin@example.com",
  "password": "Admin123!"
}

# Tüm mentorları görüntüle
GET /api/admin/mentors
Authorization: Bearer {token}

# Mentor onayla
PUT /api/admin/mentors/{mentor-id}/approve
Authorization: Bearer {token}
```

---

## 🔧 Konfigürasyon

### appsettings.json

```json
{
  "Jwt": {
    "Key": "MentorUpp_Super_Secret_JWT_Key_2026_Min32Characters!",
    "Issuer": "MentorUpp",
    "Audience": "MentorUppClients",
    "ExpireMinutes": 60
  }
}
```

⚠️ **ÖNEMLİ**: Production ortamında `Jwt:Key` değerini:
- Environment variable olarak saklayın
- Azure Key Vault / AWS Secrets Manager kullanın
- appsettings.json'a ASLA production key kaydetmeyin!

---

## 🐛 Sorun Giderme

### 401 Unauthorized Hatası
- Token'ın süresi dolmuş olabilir (60 dakika)
- Token formatı yanlış olabilir: `Bearer {token}` formatında olmalı
- Authorization header eksik olabilir

### 403 Forbidden Hatası
- Kullanıcınızın bu işlem için yetkisi yok
- Rol kontrolü yapılıyor, doğru role sahip olduğunuzdan emin olun

### Token Decode Etme
Token içeriğini görmek için: https://jwt.io

---

## 📚 Ek Özellikler (İsteğe Bağlı)

Projeye eklenebilecek gelişmiş özellikler:

1. **Refresh Token**: Token süresini uzatmak için
2. **Token Blacklist**: Çıkış yapan kullanıcıların token'larını geçersiz kılmak
3. **Email Verification**: Kayıt sonrası email doğrulama
4. **Password Reset**: Şifre sıfırlama
5. **Two-Factor Authentication**: 2FA desteği
6. **Rate Limiting**: API kısıtlamaları
7. **Audit Logging**: Kullanıcı işlemlerini loglama

---

## 🎯 Politikalar (Authorization Policies)

Program.cs'de tanımlı politikalar:

```csharp
options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
options.AddPolicy("RequireMentor", policy => policy.RequireRole("Mentor", "Admin"));
options.AddPolicy("RequireMentee", policy => policy.RequireRole("Mentee", "Mentor", "Admin"));
```

Controller'larda kullanım:
```csharp
[Authorize(Policy = "RequireAdmin")]
public class AdminController : ControllerBase { }
```

---

## ✅ Checklist

- [x] JWT NuGet paketleri eklendi
- [x] appsettings.json konfigürasyonu
- [x] Authentication & Authorization middleware
- [x] Token üretimi (AuthService)
- [x] Controller yetkilendirmeleri
- [x] Swagger Bearer desteği
- [x] Rol tabanlı yetkilendirme (RBAC)
- [x] AuthResponseDto modeli
- [ ] Veritabanında Admin kullanıcısı oluştur (manuel)
- [ ] Production'da JWT Key'i güvenli şekilde sakla

---

## 📞 İletişim

Sorularınız için: GitHub Issues veya proje sahibi ile iletişime geçin.

**Başarılar! 🚀**

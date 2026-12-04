# 11 — Authentication, Authorization ve JWT

[🏠 Müfredat](../README.md) · [← Önceki ders](10-sql-ef-core.md)

## Kimlik ve yetki
Authentication "kimsin?", authorization "ne yapabilirsin?" sorusudur. JWT imzalı claim taşıyabilen bir token biçimidir; imza bütünlük sağlar ama içeriği varsayılan olarak şifrelemez. Token içine parola, özel veri koyma.

```mermaid
sequenceDiagram
 participant U as İstemci
 participant I as Kimlik sağlayıcı
 participant A as API
 U->>I: Kimlik doğrulama
 I-->>U: Access token
 U->>A: Authorization Bearer token
 A->>A: İmza, issuer, audience, süre ve yetki kontrolü
 A-->>U: Yanıt veya 401/403
```

## JWT Bearer laboratuvarı
```bash
dotnet new web -n SecureApi -f net10.0
cd SecureApi
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 10.0.0
```
Program.cs:
```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();
builder.Services.AddAuthorization(o =>
    o.AddPolicy("Admin", p => p.RequireRole("Admin")));
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/public", () => "Herkese açık");
app.MapGet("/profile", (System.Security.Claims.ClaimsPrincipal user) =>
    new { Name = user.Identity?.Name }).RequireAuthorization();
app.MapGet("/admin", () => "Yönetim").RequireAuthorization("Admin");
app.Run();
```
Geliştirme ortamında:
```bash
dotnet user-jwts create --role Admin
dotnet run --urls http://localhost:5050
```
Komutun verdiği token'ı başka terminalde TOKEN değişkenine koy ve `curl -H "Authorization: Bearer $TOKEN" http://localhost:5050/admin` ile dene. Token'ı Git'e koyma. user-jwts yalnız yerel geliştirme içindir; üretimde güvenilir OIDC/OAuth kimlik sağlayıcısı, doğru issuer/audience, anahtar rotasyonu ve HTTPS kullan.

## Güvenlik ayrıntıları
Access token kısa ömürlü tutulur. Refresh token ayrı bir kimlik sağlayıcı akışıdır ve güvenli saklama/rotasyon ister. İmza doğrulaması olmadan payload'a güvenme. Kimlik doğrulama tek başına yeterli değildir: kullanıcı yalnız kendi siparişini görmeli (resource-based authorization). 401 geçerli kimlik yok; 403 kimlik geçerli ama yetki yok. CORS bir tarayıcı politikasıdır, kimlik doğrulamanın yerine geçmez.

## Alıştırma
Admin rolü olmadan token üret, /admin çağrısında 403 gör. Token olmadan /profile çağır, 401 gör. Bir siparişin owner id'sini claim ile karşılaştıran kural tasarla.
Kaynak: [JWT Bearer doğrulama](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication).


---

## Derinlemesine 1 — Kimlik, oturum, token ve yetki

Authentication kimliği kanıtlar. Authorization bir eyleme izin olup olmadığını belirler. Kullanıcı şifresi doğrulandı diye her kaynağa erişemez. Kimlik sağlayıcı kullanıcı hesabı, parola, MFA ve token üretimi gibi sorumlulukları yönetebilir. API çoğunlukla access token doğrular.

Cookie tabanlı oturumda tarayıcı cookie'yi otomatik gönderir; CSRF riskine karşı uygun SameSite ve anti-forgery politikası gerekir. Bearer token kimdeyse o kullanabilir; sızıntısı ciddi risktir. JWT payload base64url ile kodlanabilir, bu şifreleme değildir. JWT'nin imzası değiştirilmediğini ve güvenilen anahtarla üretildiğini doğrulamaya yardımcı olur.

| Claim | Anlamı |
|---|---|
| sub | Kimlik sağlayıcıdaki subject |
| iss | Token'ı üreten issuer |
| aud | Hedef API |
| exp | Bitiş zamanı |
| nbf | Bu zamandan önce geçerli değil |
| scope / role | İzin veya rol (sağlayıcı sözleşmesine göre) |

```mermaid
sequenceDiagram
 participant U as Kullanıcı
 participant C as İstemci
 participant I as Kimlik sağlayıcı
 participant A as API
 U->>C: Giriş başlat
 C->>I: Authorization Code + PKCE akışı
 I-->>C: Kod / token değişimi
 C->>A: Access token
 A->>A: İmza, issuer, audience, expiry
 A->>A: Policy ve kaynak sahipliği
 A-->>C: Veri veya 401/403
```

OAuth 2.0 yetki devri framework'üdür; OpenID Connect kimlik katmanı ekler. ID token istemciye kimlik bilgisini, access token API erişimini hedefler. API'ye ID token göndermek yerine doğru audience'a sahip access token kullan. Üretimde güvenilir OIDC sağlayıcısı ve resmî istemci kütüphanelerini tercih et. Kendi şifreleme veya token protokolünü yazma.

## Derinlemesine 2 — Token validation ve policy

Güvenilir sağlayıcı kullanıldığında örnek konfigürasyon:

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Auth:Authority"];
        options.Audience = builder.Configuration["Auth:Audience"];
        options.RequireHttpsMetadata = true;
        options.MapInboundClaims = false;
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CatalogWrite", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "catalog:write"));
});
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/catalog", () => "Public");
app.MapPost("/catalog", () => Results.NoContent())
    .RequireAuthorization("CatalogWrite");
app.Run();
```

Bu örnek gerçek issuer ve audience ayarı gerektirir. Sağlayıcının permission claim üretmesi gerekir; scope string biçiminde geliyorsa policy buna göre güvenli şekilde ayrıştırılmalıdır. Authority metadata ve signing key bilgisini sağlayabilir. İmza, issuer, audience ve lifetime kontrollerini kapatıp 401'i çözmeye çalışma.

### Kaynak bazlı yetki (IDOR/BOLA riskini önleme)

```csharp
app.MapGet("/orders/{id:int}", (int id,
    System.Security.Claims.ClaimsPrincipal user, OrderStore store) =>
{
    var order = store.Find(id);
    if (order is null) return Results.NotFound();
    var subject = user.FindFirst("sub")?.Value;
    if (subject is null || order.OwnerSubject != subject)
        return Results.NotFound(); // varlığını gizleme politikası
    return Results.Ok(order);
}).RequireAuthorization();
```

OrderStore ve Order entity bu endpoint'in domain bağımlılıklarıdır; sahte veriyle kendin oluştur. Örnek yalnız aynı issuer'daki benzersiz subject için tasarlanmıştır; çoklu issuer varsa issuer+subject veya dahili kullanıcı kimliği eşlemesi gerekir. URL'deki ID'yi veya JSON içindeki OwnerId'yi güvenilir varsayma. Admin erişimi varsa ayrı, açık policy ile tanımla.

## Derinlemesine 3 — Parola, secret ve refresh token

Parolalar plaintext veya geri çevrilebilir şifreleme ile saklanmamalı. ASP.NET Core Identity gibi güvenilir çözüm salt'lı ve iş faktörlü parola hashleme, hesap kilitleme ve token işlemleri sağlar. MFA ve brute-force sınırları ekle. Parolayı veya Authorization header'ını loglama. Secret'ları appsettings.json'a commit etme.

```bash
dotnet user-secrets init
dotnet user-secrets set "Auth:Authority" "https://identity.example.invalid"
dotnet user-secrets set "Auth:Audience" "books-api"
```

Yukarıdaki URL kurgusal placeholder; gerçek sağlayıcı ayarıyla değiştir. User secrets yerel geliştirmeye kolaylık sağlar, üretim secret kasası değildir. Environment variable hiyerarşik ayarlarda Auth__Audience gibi anahtarlar kullanılabilir.

Access token ömrünü kısa tut. Refresh token yalnız uygun istemci ve sağlayıcı akışında güvenli saklanmalı, gerektiğinde rotation/revocation kullanılmalı. JWT'nin süresi dolana kadar geçerli olabilmesi logout ve iptal tasarımını etkiler. Tarayıcı mimarisinde XSS, CSRF ve token saklama risklerini birlikte değerlendir; localStorage'a her koşulda token koyma gibi tek bir çözüm yok.

### Test matrisi ve çözümler

| Test | Sonuç |
|---|---|
| Token yok, korumalı endpoint | 401 |
| Süresi dolmuş token | 401 |
| Yanlış audience / issuer | 401 |
| Geçerli token, eksik rol/permission | 403 |
| Geçerli token, başkasının siparişi | 403 veya gizleme politikası 404 |
| Geçerli token, izinli kaynak | 200/201 |

Yerel user-jwts laboratuvarını yalnız Development ortamında kullan. Gerçek login sayfası için Identity veya OIDC sağlayıcı yapılandırması gerekir; token üretme komutunu production login servisi sanma.

### Mülakat
- JWT encrypted mı? Varsayılan imzalı JWT'nin payload'ı gizli değildir.
- Authentication ve authorization aynı mı? Hayır.
- CORS API'yi kötü niyetli curl çağrısından korur mu? Hayır.
- Access token ile refresh token farkı? API erişimi ile yeni token alma yetkisi/akışı farklıdır.
- İmzayı doğrulamak yeterli mi? Hayır, issuer, audience, süre ve yetki de kontrol edilir.

**Geçiş kriteri:** 401/403 ayrımını canlı labda göster, iki kullanıcıdan birinin diğerinin kaynağına erişemediğini test et ve hiçbir secret'ı Git'e gönderme.

---
[Sonraki ders →](12-microservices.md) · [İlerleme takibi](../PROGRESS.md)

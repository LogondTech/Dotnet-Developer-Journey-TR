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
[Sonraki ders →](12-microservices.md) · [İlerleme takibi](../PROGRESS.md)

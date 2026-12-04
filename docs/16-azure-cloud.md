# 16 — Cloud ve Azure

[🏠 Müfredat](../README.md) · [← Önceki ders](15-kubernetes.md)

## Bulut temel kavramları
IaaS sanal makine gibi altyapı, PaaS yönetilen uygulama platformu, SaaS hazır uygulama sunar. Azure bölgesi coğrafi konum, availability zone fiziksel hata alanı, resource group kaynakların yönetim grubudur.

| Hizmet | Kullanım |
|---|---|
| App Service | Web API barındırma |
| Container Apps | Yönetilen container uygulaması |
| AKS | Yönetilen Kubernetes |
| Azure SQL | Yönetilen ilişkisel DB |
| Key Vault | Gizli anahtar yönetimi |
| Application Insights | Telemetri |

```mermaid
flowchart LR
 U[HTTPS kullanıcı] --> A[Container Apps]
 A --> D[(Azure SQL)]
 A --> K[Key Vault]
 A --> M[Application Insights]
 R[Container Registry] --> A
```

## Dağıtım pratiği
Azure hesabı ve CLI gerekir. Bu işlemler ücret oluşturabilir; bütçe ve fiyatı önceden kontrol et. Uygulamanın Dockerfile'ı önceki derste hazır. Aşağıdaki yalnız örnek lab; benzersiz registry adı seç.
```bash
az login
az group create --name rg-books-lab --location westeurope
az extension add --name containerapp --upgrade
# BooksApi klasöründe:
az containerapp up --name books-lab --resource-group rg-books-lab --location westeurope --source . --ingress external --target-port 8080
```
Komut kaynak koddan container dağıtmayı dener. CLI sürümü, abonelik yetkileri, bölge kapasitesi ve kayıt sağlayıcıları sonucu etkileyebilir. Dönen HTTPS adresinden /books endpoint'ini dene. Üretim için kimlik doğrulama, kalıcı DB, ağ erişimi, güvenli konfigürasyon ve gözlemlenebilirlik tasarla.

## Gizli bilgiler ve maliyet
Connection string'i kod içine koyma. Managed Identity ile desteklenen Azure kaynaklarına parola saklamadan erişim kur. En az yetki ver. CPU, bellek, istek hacmi, log saklama, ağ çıkışı maliyet oluşturabilir. Bütçe uyarısı tek başına harcamayı durdurmaz.

## Temizlik ve alıştırma
Yalnız bu lab için oluşturduğun ve başka kaynak içermediğini doğruladığın grubu sil: `az group delete --name rg-books-lab --yes`. Dağıtımı yapmadan önce Azure maliyet hesaplayıcısında tahmin çıkar. App Service, Container Apps ve AKS seçimini operasyon yükü açısından karşılaştır.
Kaynak: [Azure Container Apps](https://learn.microsoft.com/azure/container-apps/).


---

## Derinlemesine 1 — Bulut mimarisini ihtiyaçtan seç

Bulut yalnız uzaktaki sunucu değildir; yönetilen hizmet, kimlik, ağ, izleme ve otomasyon seçenekleri sunar. Shared responsibility modelinde sağlayıcı altyapının belirli parçalarını yönetir, sen uygulama kodu, veri, erişim, konfigürasyon ve seçtiğin hizmete göre başka sorumlulukları taşırsın. IaaS'ta işletim sistemi yamaları çoğunlukla senin, PaaS'ta platform yönetimi daha çok sağlayıcının sorumluluğundadır.

| Seçenek | Ne zaman düşünülür? | Operasyon |
|---|---|---|
| App Service | Standart web API, sade deployment | Düşük |
| Container Apps | Container, event bazlı ölçek, yönetilen ingress | Orta |
| AKS | Kubernetes kontrolü ve özel gereksinim | Yüksek |
| VM | Özel OS/runtime kontrolü | Yüksek |
| Functions | Olay tetiklemeli kısa işler | İş modeline bağlı |

Her hizmetin ölçek, cold start, ağ, bölge ve fiyat özellikleri farklıdır; karar verirken güncel Azure dokümantasyonunu ve aboneliğini kontrol et. Küçük bir eğitim API'si için AKS şart değildir.

```mermaid
flowchart LR
 Dev[Developer] --> CI[CI build/test]
 CI --> ACR[Registry]
 ACR --> APP[App Service / Container Apps]
 USER[User] --> APP
 APP --> DB[(Managed database)]
 APP --> KV[Key Vault / identity]
 APP --> OBS[Logs metrics traces]
```

## Derinlemesine 2 — Kimlik ve yapılandırma

Microsoft Entra ID kimlik platformudur. Azure RBAC Azure kaynaklarına hangi kimliğin ne yapabileceğini belirler; API içindeki müşteri yetkisi ile aynı değildir. Managed Identity uygulamaya Azure kaynaklarına erişmek için kimlik sağlar. Key Vault secret, key ve certificate yönetir. Uygulamanın yalnız gereken secret'a okuma izni olsun; tüm subscription üzerinde Owner verme.

```csharp
// Azure.Identity ve Azure.Security.KeyVault.Secrets paketleri gerekir.
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
var uri = new Uri("https://YOUR-VAULT.vault.azure.net/");
var client = new SecretClient(uri, new DefaultAzureCredential());
var response = await client.GetSecretAsync("CatalogConnection");
string connection = response.Value.Value;
// Değeri loglama veya Git'e yazma.
```

YOUR-VAULT placeholder'dır. Yerelde Azure CLI kimliği, bulutta managed identity gibi credential zinciri kullanılabilir. Üretimde credential seçimini ve erişim politikasını açık tasarla; izin verilmemişse erişim başarısız olmalı. Mümkün olan durumlarda DB'ye parola yerine kimlik ile bağlanmayı değerlendir.

### Appsettings ve ortam farkı

Development ve Production için ayrı ayarlar kullan. ASP.NET Core configuration provider'ları dosyalar, environment variables ve başka kaynakları birleştirir. Environment variable `ConnectionStrings__Catalog` hiyerarşik anahtarı temsil eder. Aynı image farklı ortamlarda farklı ayarla çalışabilmeli. Secret'ı build sırasında image'a gömme.

## Derinlemesine 3 — CI/CD, network ve gözlemlenebilirlik

CI kodu restore/build/test eder. CD doğrulanmış artifact'i hedef ortama dağıtır. Ortam bazlı approval, immutable image tag, rollout ve rollback planı oluştur. GitHub Actions ile Azure erişiminde uzun ömürlü paroladan ziyade desteklenen federated OIDC kimliğini düşün; cloud tarafında trust ve sınırlı rol gerekir. Migration dağıtımını API rollout'tan ayrı kontrol et, eski ve yeni sürümün birlikte çalıştığı pencereyi düşün.

VNet sanal ağ, subnet ağın alt bölümü, private endpoint desteklenen servise özel ağ erişimi sağlayabilir. Firewall ve network policy erişimi sınırlar. Public API'de TLS, authentication, rate limiting ve DDoS gereksinimleri önemlidir. Veritabanını gereksiz genel internete açma. DNS ve private routing konfigürasyonunu test et.

Application Insights ve Azure Monitor gibi araçlar latency, request rate, error rate ve dependency sürelerini incelemeye yardımcı olur. OpenTelemetry ile trace üret; kullanıcı token'ı veya kişisel bilgiyi telemetry'ye dökme. Örnek SLO: uygun trafik altında başarılı HTTP isteklerinin %99.9'u ve p95 < 300 ms (hedef, ölçüm değil).

### Maliyet ve laboratuvar güvenliği

Bulut lab'ı ücret oluşturabilir. SKU, bölge, replica minimumu, DB, disk, log ingestion ve retention, ağ çıkışını kontrol et. Budget alert harcamayı otomatik durdurmaz. Sadece eğitim için ayrı resource group oluştur; silmeden önce `az resource list --resource-group rg-books-lab -o table` ile başka kaynak olmadığını doğrula. Resource group silme geri dönüşsüz kaynak kaybı oluşturabilir; DB backup/retention politikasını ayrıca kontrol et.

### Çözümlü tasarım

100 eşzamanlı kullanıcı bekleyen küçük kitapçı için önce yönetilen web/container hizmeti, managed DB, managed identity, secret yönetimi ve izleme seç. Trafik artınca ölçümle replica ve DB kapasitesi artır. Kubernetes ve ayrı broker ancak gereksinim bunu haklı çıkarırsa ekle. Bölgesel felaket için RPO/RTO hedefleri belirlenmeden multi-region maliyetine girme.

### Mülakat

Managed identity ne sağlar? Desteklenen Azure kaynaklarına kimlik tabanlı erişim. PaaS'ta güvenlik sağlayıcıya mı ait? Paylaşılan sorumluluk. CI ve CD farkı? Entegrasyon doğrulaması ile dağıtım. Budget alert limit midir? Hayır. Prod ve dev secret aynı mı olmalı? Hayır, ortam ayrımı ve en az yetki.

**Geçiş kriteri:** Bir API için Azure mimari çizimi, secret planı, dağıtım ve rollback adımları, maliyet kalemleri ve güvenlik kontrol listesi hazırla. Ücretli deployment isteğe bağlıdır.

---
[Sonraki ders →](17-system-design.md) · [İlerleme takibi](../PROGRESS.md)

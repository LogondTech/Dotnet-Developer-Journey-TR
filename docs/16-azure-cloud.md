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
[Sonraki ders →](17-system-design.md) · [İlerleme takibi](../PROGRESS.md)

# Sözlük ve sorun giderme

| Terim | Türkçe zihinsel model |
|---|---|
| CLR | .NET kodunu çalıştıran yönetilen runtime altyapısı |
| GC | erişilemeyen yönetilen nesnelerin belleğini geri kazanır |
| SDK | geliştirme araçları + runtime bileşenleri |
| NuGet | .NET paket dağıtımı |
| Namespace | türleri isim gruplarına ayırma |
| Interface | davranış sözleşmesi |
| Generic | tür parametresiyle yeniden kullanım |
| DTO | katmanlar/istemci için veri aktarım nesnesi |
| DI | bağımlılığı dışarıdan sağlama |
| Middleware | HTTP istek/cevap hattında çalışan bileşen |
| ORM | nesne-veritabanı eşlemesi |
| Migration | şema değişiklik kaydı |
| Claim | kimlik/yetki hakkında ifade |
| Scope | bir tokenin temsil ettiği erişim kapsamı (DI scope farklı kavram) |
| Broker | mesaj aktarım aracısı |
| Idempotency | tekrar aynı amaçlanan etkiyi üretir |
| Outbox | iş verisiyle olay kaydını aynı işlemde yazma |
| Container | image'dan çalışan izole süreç ortamı |
| Pod | Kubernetes zamanlama birimi |
| CI/CD | sürekli entegrasyon / teslim veya dağıtım |
| Observability | log, metric, trace ile iç durum hakkında çıkarım |

## Yaygın hata tablosu

| Belirti | Kontrol |
|---|---|
| dotnet bulunamadı | SDK ve PATH, terminali yeniden aç |
| NETSDK1045 | .NET 10 SDK kur, `dotnet --list-sdks` |
| NU1301 | NuGet kaynağına ağ, proxy, kurum sertifikası; TLS'i kapatma |
| CS0246 | namespace, using, proje veya paket referansı |
| Port already in use | eski lab'ı kapat veya farklı `--urls` portu seç |
| 401 | Bearer header, token exp/iss/aud/signature, Development ortamı |
| 403 | shop.write scope, doğru token |
| SQLite no such table | doğru DB yolu, demo EnsureCreated/migration ayrımı |
| SQLite locked | aynı anda yazma ve bağlantı ömrü; production DB gereksinimi |
| Docker daemon unavailable | Docker çalışıyor mu? |
| RabbitMQ connection refused | container hazır mı, port, kullanıcı ve parola |
| Kafka timeout | bootstrap adresi/advertised listener, topic var mı |
| K8s image çekilemiyor | kind load, doğru cluster ve image tag |
| Azure deployment başarısız | abonelik, yetki, region, sağlayıcı ve CLI extension |

Hata mesajını aynen oku, gizli bilgileri temizle, minimal tekrar üretilebilir örnek kur, log/stack trace incele. İnternetten kopyalanan rastgele `sudo`/silme komutlarını anlamadan çalıştırma.
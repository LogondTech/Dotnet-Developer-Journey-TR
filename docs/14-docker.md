# 14 — Docker: imaj ve container

[🏠 Müfredat](../README.md) · [← Önceki ders](13-message-brokers.md)

## Temel kavram
Image uygulamanın çalışması için dosyalar ve metadata içeren şablondur. Container bu image'ın çalışan örneğidir. Registry image saklar. Volume veriyi container ömründen bağımsız tutar.

```mermaid
flowchart LR
 A[Kaynak kod] --> B[Docker build]
 B --> C[Image]
 C --> D[Registry]
 C --> E[Container 1]
 C --> F[Container 2]
```

## .NET API'yi container yap
09. dersteki BooksApi klasöründe Dockerfile oluştur:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY *.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /out --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet","BooksApi.dll"]
```
Proje adı farklıysa DLL adını değiştir. .dockerignore içine bin/, obj/, .git/ ve yerel gizli dosyaları ekle.
```bash
docker build -t books-api:dev .
docker run --rm -p 127.0.0.1:5050:8080 --name books books-api:dev
curl http://localhost:5050/books
docker logs books
```
İlk port host, ikinci container portudur. EXPOSE tek başına port yayınlamaz. Multi-stage build SDK'yı son imajdan çıkarır.

## Compose
```yaml
services:
  api:
    build: .
    ports:
      - "127.0.0.1:5050:8080"
  rabbit:
    image: rabbitmq:4-management
    ports:
      - "127.0.0.1:15672:15672"
```
docker compose up --build ile başlat; docker compose down ile kaldır. Container'lar birbirine servis adıyla ulaşabilir. Örneğin api içinden RabbitMQ host adı rabbit olur, localhost değil. Veritabanı için volume ve yedekleme stratejisi gerekir.

## Alıştırma
Aynı image'dan farklı host portlarında iki container çalıştır. Bir container silinince bellek verisinin kaybolduğunu gözlemle. Image boyutunu docker images ile incele.
Kaynak: [Docker docs](https://docs.docker.com/).


---

## Derinlemesine 1 — Container ve VM arasındaki fark

Virtual machine kendi guest işletim sistemi çekirdeğini çalıştırır. Container'lar genellikle host kernel'ini paylaşır; namespace süreç, ağ ve dosya görünümünü ayırır, cgroups kaynak sınırlarına yardım eder. Bu izolasyon güvenlik sınırıdır fakat VM ile birebir aynı değildir. Windows/macOS Docker Desktop Linux container'lar için arka planda sanallaştırma kullanabilir.

Image katmanları değişmez dosya sistemi katmanlarıdır. Container image üstünde yazılabilir katmana sahiptir. Container silindiğinde yazılabilir katman da silinebilir. Named volume veriyi container dışında saklar; bind mount host yolunu bağlar. Image tag değişebilir, digest belirli içerik kimliğini gösterir.

```mermaid
flowchart TD
 A[Dockerfile] --> B[Build cache / layers]
 B --> C[Image]
 C --> D[Container]
 D --> E[Writable layer]
 D --> F[(Named volume)]
```

## Derinlemesine 2 — Dockerfile satır satır

FROM base image seçer. WORKDIR sonraki komutların çalışma dizini. COPY build context'ten dosyaları alır. RUN build sırasında komut çalıştırır. ENV çalışma ortamı değişkeni. ENTRYPOINT container başladığında çalışacak ana süreç. CMD varsayılan argüman/komut. EXPOSE dokümantasyon niteliğinde port; host'a yayınlamak için -p gerekir. Build context dışında dosya COPY edilemez.

Önceki Dockerfile'da csproj önce kopyalanır, restore yapılır, sonra kaynak kod gelir. Kod değişince paket bağımlılıkları değişmediyse restore katmanı cache'den kullanılabilir. Çok projeli solution'da proje referanslarının csproj dosyalarını da doğru konuma kopyala. .dockerignore build context'e gereksiz ve hassas dosyaların girmesini önler.

```text
**/bin/
**/obj/
.git/
.env
**/*.db
**/appsettings.Development.json
```

Development ayarı gerçekten gerekli ve secret içermiyorsa ignore politikasını düzenle. Secret'ı Dockerfile ARG/ENV veya image katmanlarına koyma; build secret mekanizması ve runtime secret yönetimi kullan. Container'ı mümkünse non-root kullanıcı ile çalıştır; gereksiz capability verme, Docker socket'i uygulamaya mount etme.

### Komutlar ve sonuçları

| Komut | İşlev |
|---|---|
| docker image ls | Yerel image'lar |
| docker ps -a | Çalışan ve durmuş container'lar |
| docker logs -f books | Logları izle |
| docker inspect books | Container yapılandırması |
| docker exec -it books sh | Shell varsa container içinde teşhis |
| docker stats | CPU/bellek kullanımını izle |
| docker stop books | Kontrollü durdur |
| docker rm books | Durmuş container'ı sil (veri kaybına dikkat) |

`docker run -p 127.0.0.1:5050:8080` yalnız loopback'e host portu yayınlar. API container içinde 8080 üzerinde dinlemeli. Port zaten kullanılıyorsa host tarafında farklı port seç. Container içindeki localhost aynı container'dır; başka compose servisine servis adıyla eriş.

## Derinlemesine 3 — Volume ve compose

```yaml
services:
  api:
    build: .
    environment:
      ConnectionStrings__Catalog: "Data Source=/data/books.db"
    ports:
      - "127.0.0.1:5050:8080"
    volumes:
      - books-data:/data
volumes:
  books-data:
```

Bu örnek SQLite kullanan ve ConnectionStrings:Catalog ayarını okuyan API için tasarlanmıştır. Non-root kullanıcının /data klasörüne yazma yetkisini kontrol et. Compose down varsayılan olarak named volume'u silmez; down -v veriyi silebilir, yalnız silmek istediğin lab için kullan. SQLite dosyasını birden çok dağıtık replica ile aynı disk gibi kullanmak genel production çözümü değildir.

### Build, run ve debug laboratuvarı

1. 09. ders API'sinin çalıştığını doğrula.
2. Dockerfile ve .dockerignore ekle.
3. Image build et: `docker build -t books-api:dev .`.
4. Container çalıştır, GET /books çağır.
5. Yanlış port eşlemesiyle neden bağlantının başarısız olduğunu incele.
6. Loglardan uygulamanın dinlediği portu bul.
7. Yeni endpoint ekleyip rebuild et; eski image ile yeni container'ın farklı olduğunu gör.
8. `docker stop` ile SIGTERM sonrası graceful shutdown kavramını öğren.

### Production kontrol listesi

Image'ı güvenilir tabandan düzenli güncelle, zafiyet taraması yap, immutable tag/digest stratejisi kullan, CPU/bellek limitleri belirle, health endpoint ekle, stdout/stderr logla, secret'ları dışarıdan al. Container içine SSH kurmak yerine yönetim araçları ve kontrollü teşhis kullan. Build ve runtime bağımlılıklarını ayır.

### Mülakat

Container ile image farkı? Şablon ve çalışan örnek. Dockerfile RUN ile ENTRYPOINT farkı? Build zamanı ve runtime. EXPOSE dış dünyaya port açar mı? Hayır. Volume neden var? Verinin container yaşam döngüsünden ayrılması. Docker bir orkestrasyon platformu mu? Container araçları sağlar; çok node'lu orkestrasyon için Kubernetes gibi sistemler kullanılabilir.

**Geçiş kriteri:** API'yi image'a paketle, iki farklı portta çalıştır, log ve inspect ile bir hatayı teşhis et, SQLite lab verisini volume ile koru.

---
[Sonraki ders →](15-kubernetes.md) · [İlerleme takibi](../PROGRESS.md)

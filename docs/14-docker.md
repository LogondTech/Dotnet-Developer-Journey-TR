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
[Sonraki ders →](15-kubernetes.md) · [İlerleme takibi](../PROGRESS.md)

# Yeni GitHub deposuna yayınlama

GitHub bağlantısının mevcut eylemleri dosya/commit/branch işlemlerine izin verse de yeni repository oluşturma eylemi bu oturumda yok. Bu klasör GitHub'a hazır şekilde hazırlanmıştır. Önceden mevcut depolar değiştirilmemiştir.

## GitHub CLI ile (önerilen)

1. Git ve [GitHub CLI](https://cli.github.com/) kur. ZIP'i aç, `dotnet-developer-journey-tr` klasöründe terminal aç.
2. Aşağıdaki komutları çalıştır. `--private` varsayımı eğitim dosyalarını önce sadece senin görmeni sağlar; public istersen açıkça `--public` seç.

```bash
gh auth login
gh auth status
git init -b main
git add .
git status
git commit -m "Türkçe .NET eğitimini ekle"
gh repo create dotnet-developer-journey-tr --private --source=. --remote=origin --push
```

`git status` çıktısında token, `.env`, DB dosyası ve kişisel bilgi olmadığını doğrula. Kullanıcı adı/e-posta istenirse Git ayarla. Aynı isimde depo varsa yeni isim seç; mevcut depoya zorla push etme. `gh repo view --web` ile aç. Actions sekmesinde build/test sonucunu incele.

## Tarayıcı ile

[GitHub New Repository](https://github.com/new) sayfasında `dotnet-developer-journey-tr` adı ve Private seç. CLI ile push yapacaksan README/.gitignore ekleme, çünkü bu pakette zaten var. Oluşturulan boş deponun HTTPS URL'sini kopyala. Terminalde önce `git init -b main`, `git add .`, `git commit -m "Initial course"`; ardından GitHub'ın gösterdiği `git remote add origin <URL>` ve `git push -u origin main` komutları. `.gitignore` dosyasını koru. Hesabın farklı ise URL'yi ona göre seç.

**Not:** Lisans tercihi belirtilmediğinden bir açık kaynak lisansı eklenmedi; herkese açık yapmadan önce hangi lisansı istediğine karar ver.
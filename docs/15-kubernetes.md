# 15 — Kubernetes: container orkestrasyonu

[🏠 Müfredat](../README.md) · [← Önceki ders](14-docker.md)

## Kubernetes neden var?
Birçok container'ın dağıtımını, yeniden başlatılmasını, servis keşfini ve ölçeklenmesini yönetir. Cluster node'lardan, node'lar pod'lardan oluşur. Pod bir veya birden fazla birlikte çalışan container içerir. Deployment istenen replica sayısını yönetir; Service pod'lara sabit ağ erişimi sunar.

```mermaid
flowchart TD
 U[İstemci] --> S[Service]
 S --> P1[Pod 1]
 S --> P2[Pod 2]
 D[Deployment] --> P1
 D --> P2
```

## Yerel kind lab
Docker, kubectl ve kind kurulu olmalı. Önce önceki dersin books-api:dev imajını oluştur.
```bash
kind create cluster --name books
kind load docker-image books-api:dev --name books
```
books.yaml:
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: books
spec:
  replicas: 2
  selector:
    matchLabels:
      app: books
  template:
    metadata:
      labels:
        app: books
    spec:
      containers:
        - name: api
          image: books-api:dev
          imagePullPolicy: IfNotPresent
          ports:
            - containerPort: 8080
          readinessProbe:
            httpGet:
              path: /books
              port: 8080
          resources:
            requests:
              cpu: 100m
              memory: 64Mi
            limits:
              cpu: 500m
              memory: 256Mi
---
apiVersion: v1
kind: Service
metadata:
  name: books
spec:
  selector:
    app: books
  ports:
    - port: 80
      targetPort: 8080
```
```bash
kubectl apply -f books.yaml
kubectl get pods
kubectl rollout status deployment/books
kubectl port-forward service/books 5050:80
# Başka terminal:
curl http://localhost:5050/books
kubectl scale deployment/books --replicas=3
```
Readiness hazır olmayan pod'a trafik gitmesini önler. Liveness takılan uygulamayı yeniden başlatmak için kullanılabilir. ConfigMap gizli olmayan ayar, Secret hassas değer içindir (base64 şifreleme değildir). HPA metrik altyapısına göre replica artırır.

Bu bellek tabanlı API, replica'lar arasında ortak veri tutmaz. Üretimde ortak kalıcı veri katmanı gerekir.

## Alıştırma
kubectl delete pod ile bir pod sil; Deployment yenisini oluşturur. kubectl describe ve logs ile sorun teşhis et. Lab sonunda kind delete cluster --name books.
Kaynak: [Kubernetes concepts](https://kubernetes.io/docs/concepts/).


---

## Derinlemesine 1 — Control plane nasıl çalışır?

Kubernetes deklaratif yönetim uygular: ne istediğini YAML ile tanımlarsın, controller mevcut durumu hedefe yaklaştırır. API server değişikliklerin giriş noktası, etcd cluster durumunun deposu, scheduler pod'un hangi node'a yerleşeceğini seçer, controller manager desired state'i takip eder. Node tarafında kubelet pod'ların çalışmasını sağlar; container runtime container'ları yürütür.

```mermaid
flowchart TD
 A[kubectl / manifest] --> B[API Server]
 B --> E[(etcd)]
 B --> C[Controllers]
 B --> S[Scheduler]
 S --> N1[Node 1 / kubelet]
 S --> N2[Node 2 / kubelet]
 N1 --> P1[Pod]
 N2 --> P2[Pod]
```

Pod geçici bir çalışma birimidir; silinip yeniden oluşturulabilir, IP değişebilir. Deployment ReplicaSet aracılığıyla replica sayısını ve rollout'u yönetir. StatefulSet kararlı kimlik ve storage ilişkisi gereken workload'larda, Job tamamlanacak işlerde, CronJob zamanlanmış işlerde, DaemonSet node başına işlerde kullanılır. Veritabanı için Kubernetes kullanmak mümkün olsa da yedek, disk ve failover operasyonu karmaşıktır.

### Ağ ve servis keşfi

ClusterIP cluster içi erişim, NodePort node üzerinde port, LoadBalancer sağlayıcı entegrasyonuyla dış yük dengeleyici isteyebilir. Ingress HTTP routing kuralı tanımlar ve uygun controller gerektirir; Gateway API başka bir yaklaşım sunar. Service selector label'lara göre pod'ları hedefler. Selector ile pod label eşleşmezse endpoint oluşmaz.

```mermaid
flowchart LR
 U[Client] --> G[Ingress / Gateway]
 G --> S[Service: books]
 S --> A[Pod A:8080]
 S --> B[Pod B:8080]
```

## Derinlemesine 2 — Health checks ve kaynaklar

Readiness başarısızsa pod trafik almamalı. Liveness başarısızsa kubelet container'ı yeniden başlatabilir. Startup probe yavaş başlayan uygulamaya zaman tanır. Liveness'i geçici DB kesintisine bağlamak toplu restart döngüsü yaratabilir; süreç canlılığı ile hizmet hazırlığını ayrı düşün.

```csharp
builder.Services.AddHealthChecks();
// app.Build sonrasında:
app.MapHealthChecks("/health/live");
```

```yaml
livenessProbe:
  httpGet:
    path: /health/live
    port: 8080
  initialDelaySeconds: 5
readinessProbe:
  httpGet:
    path: /health/live
    port: 8080
  periodSeconds: 5
```

Bu basit lab'da ikisi aynı endpoint; production readiness gerekli bağımlılıkları ayrı değerlendirmeli. Requests scheduler'ın yerleştirme hesabında kullanılır. CPU limit throttling oluşturabilir, bellek limit aşımında OOM kill olabilir. HPA CPU veya özel metriklere göre replica sayısını değiştirir; ilgili metrics altyapısı ve uygun requests gerekir.

### Rollout ve teşhis

```bash
kubectl get deploy,pods,svc
kubectl get endpointslices
kubectl describe deployment books
kubectl logs deployment/books
kubectl get events --sort-by=.metadata.creationTimestamp
kubectl rollout status deployment/books
kubectl rollout history deployment/books
kubectl rollout undo deployment/books
```

Rollout undo önceki Deployment revision'a döndürür; DB migration geri alınmış olmaz. Yeni image tag yükle, `kubectl set image deployment/books api=books-api:v2` ile rollout dene. kind'da yeni image'ı cluster'a önceden load et. Üretimde image registry ve immutable tag kullan.

| Belirti | Kontrol |
|---|---|
| Pending | Node kaynakları, scheduler events |
| ImagePullBackOff | Image adı, registry erişimi, pull secret |
| CrashLoopBackOff | logs --previous, env ve startup hatası |
| Service cevap vermiyor | Label selector, port, readiness |
| OOMKilled | Bellek limitleri ve kullanım |
| 503 gateway | Sağlıklı endpoint var mı, route doğru mu |

## Derinlemesine 3 — Konfigürasyon, güvenlik ve storage

ConfigMap gizli olmayan ayarları, Secret hassas değerleri temsil eder; base64 encryption değildir. RBAC kullanıcının/service account'un API yetkisini belirler. En az yetki, network policy (uyumlu CNI gerektirir), non-root, read-only root filesystem ve gerekli capability sınırlarını düşün. Namespace organizasyon ve bazı policy sınırları sunar; tek başına tam izolasyon değildir.

PersistentVolume depolama kaynağı, PVC talep, StorageClass sağlama biçimidir. Pod silinse bile volume korunabilir; reclaim policy ve yedekleme politikasını kontrol et. Stateless API replica'ları aynı process içi dictionary'yi paylaşmaz. HPA eklemeden önce uygulama state'ini harici DB/cache'e taşı.

### Çözümlü lab

Deployment 2 replica ile başlat. `kubectl get pods -w` izle. Bir pod adını get pods çıktısından seçip kendi lab cluster'ında sil. Deployment yeni pod üretir. Readiness path'i yanlış ayarla; pod running olsa da ready olmaz. Düzelt ve rollout'u izle. Service port-forward ile GET /books çağır. Sonra `kubectl scale deployment/books --replicas=3` çalıştır. Bu demo stok verisi paylaşmadığı için ölçeklenmiş CRUD için uygun değildir.

### Mülakat

Pod neden kalıcı kimlik değildir? Yeniden yaratılabilir. Deployment ve Service farkı? İş yükü desired state ile sabit ağ erişimi. Readiness ve liveness farkı? Trafik kabulü ile yeniden başlatma. Secret base64 güvenli şifreleme mi? Hayır. Kubernetes kullanmak otomatik yüksek erişilebilirlik sağlar mı? Hayır; cluster, uygulama, veri ve hata alanı tasarımı gerekir.

**Geçiş kriteri:** Yerel cluster'da API dağıt, service ile eriş, replica artır, yanlış image ve readiness hatasını teşhis et, lab cluster'ını temizle.

---
[Sonraki ders →](16-azure-cloud.md) · [İlerleme takibi](../PROGRESS.md)

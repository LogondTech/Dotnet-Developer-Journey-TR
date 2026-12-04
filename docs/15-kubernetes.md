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
[Sonraki ders →](16-azure-cloud.md) · [İlerleme takibi](../PROGRESS.md)

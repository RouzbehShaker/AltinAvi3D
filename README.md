# Altın Avı 3D (Siber Kaçış)

**Ders:** BİL 423 – Oyun Programlama (2026–2027 Güz Dönemi)  
**Öğretim Elemanı:** Dr. İbrahim Şanlıalp  
**Öğrenci:** Rouzbeh Shaker (230206917)  
**Kurum:** OSTİM Teknik Üniversitesi – Bilgisayar Mühendisliği  

---

## 1. Proje Özeti
**Altın Avı 3D (Siber Kaçış)**, oyuncunun kapalı bir arena içerisinde bariyerlerin etrafından dolaşarak devriye gezen ve yaklaştığında takip eden bir güvenlik dronundan kaçtığı, 60 saniye içinde enerji kristallerini toplayarak 50/50 enerjiye ulaşmaya çalıştığı 3B bir aksiyon-kaçış oyunudur.

## 2. Teknik Ortam ve Bağımlılıklar
* **Unity Sürümü:** Unity 6 (`6000.6.7f1`)
* **Render Pipeline:** Universal Render Pipeline (URP)
* **Programlama Dili:** C#
* **Kullanılan Unity Paketleri:**
  * `AI Navigation` (NavMesh / NavMeshAgent)
  * `TextMeshPro` (UI metinleri)
  * `Universal RP`
* **Kullanılan Ücretsiz Varlıklar (Unity Asset Store – Standard EULA):**
  * *Starter Assets – Third Person Character Controller* (Unity Technologies) – Oyuncu 3B modeli
  * *VoodooPlay – Drone* – Düşman güvenlik dronu 3B modeli
  * *Trim Sheet Texture & Materials* – Arena duvar dokuları

## 3. Kurulum ve Çalıştırma Adımları

### A. Çalıştırılabilir Derleme (Build) Üzerinden Oynama
1. Teslim paketi içerisindeki `AltinAvi3D_Build` klasörünü açın.
2. Hedef platforma ait uygulama dosyasını (`AltinAvi3D.app` / `AltinAvi3D.exe`) çalıştırın.

### B. Unity Editör Üzerinden Açma
1. **Unity Hub** üzerinden **Unity 6 (`6000.6.7f1`)** sürümünün kurulu olduğundan emin olun.
2. **Add > Add project from disk** seçeneği ile `AltinAvi3D_Proje` klasörünü seçin (`Assets`, `Packages` ve `ProjectSettings` klasörlerini içerir).
3. Proje açıldıktan sonra `Assets/Scenes/GameScene.unity` sahnesini çift tıklayarak açın.
4. Üst araç çubuğundaki **Play (▶)** butonuna basarak oyunu başlatın.

## 4. Kontroller ve Oynanış
* **W / A / S / D veya Yön Tuşları:** Karakteri dört yönde hareket ettirir ve gidiş yönüne yumuşak biçimde döndürür.
* **Space:** Zıplama (yalnızca `Ground` etiketli zemindeyken `Physics.Raycast` doğrulamasıyla çalışır).
* **Kazanma Koşulu:** 60 saniye dolmadan 50/50 enerji toplamak (`KACIS BASARILI!`).
* **Kaybetme Koşulu:** Sürenin dolması (`Sure Bitti!`) veya güvenlik dronuna yakalanmak (`Drona Yakalandin!`).
* **Yeniden Başlatma:** Oyun sonu ekranındaki **Tekrar Oyna** butonuna tıklayarak sahne yeniden başlatılır.

## 5. Proje Klasör Düzeni
* `Assets/Scenes/` — `GameScene.unity`
* `Assets/Scripts/` — `PlayerController.cs`, `DroneNPC.cs`, `CrystalSpawner.cs`, `CrystalItem.cs`, `GameManager.cs`, `CameraFollow.cs`
* `Assets/Prefabs/` — `CrystalPrefab`, `CrystalEffectPrefab`
* `Assets/Materials/` — Zemin, bariyer ve kristal materyalleri

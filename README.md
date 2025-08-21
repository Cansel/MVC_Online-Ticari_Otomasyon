# 🏢 Online Ticari Otomasyon (ASP.NET MVC5)

Bu proje **ASP.NET MVC5** ile geliştirilmiş, şirketlerin ticari süreçlerini (ürün, cari, personel, satış, fatura) yönetmesini sağlayan bir **Ticari Otomasyon Web Uygulaması**dır.

## 🚀 Özellikler
- 🔑 **Girişler:** Admin, Personel, Cari kullanıcı girişleri
- 📦 **Ürünler:** Listele, ekle, sil, güncelle; stok/alış/satış fiyatı takibi
- 👥 **Cariler:** Ekle–güncelle–sil, **satış geçmişi** görüntüleme
- 👨‍💼 **Personeller:** Departman eşleştirme, detay/satışlar
- 📊 **Grafikler:** Pie / Line / Column stok & satış görselleştirmeleri
- 💰 **Satış & Fatura:** Dinamik fatura oluşturma, satış işlemleri
- 📑 **Raporlama:** PDF ve Excel çıktıları
- 🔒 **Roller/Yetki:** (Admin / Personel / Cari) temel yetkilendirme

---

## 🖼️ Ekran Görüntüleri
> Görselleri repo kök dizinine ekleyip aşağıdaki adlarda tutun.

### Giriş
<img width="300" height="250" alt="Girisekranı" src="https://github.com/user-attachments/assets/e6ab09e9-80db-4dff-91a0-4a683441524a" />


### Cariler
<img width="300" height="250" alt="CarilerSayfasi" src="https://github.com/user-attachments/assets/a38db88a-30d3-4c4f-b383-02761482730e" />


### Ürünler
<img width="300" height="250" alt="Ürünlersayfasi" src="https://github.com/user-attachments/assets/e2bebf92-69af-48df-aae7-93757d34b093" />

### Personeller
<img width="300" height="250" alt="Personeller" src="https://github.com/user-attachments/assets/79951ec4-9c99-4e3d-b677-03233aa26901" />


### Grafik Seçimi

<img width="300" height="280" alt="grafiksecme" src="https://github.com/user-attachments/assets/a088a8bb-e5de-415c-9b6c-7a857feb38a2" />

### Ürün Stok Grafiği (Pie)
<img width="300" height="250" alt="grafikgosterim" src="https://github.com/user-attachments/assets/8c045870-1ccf-4dcf-b03e-03d10f62a800" />


---

## ⚙️ Teknolojiler
- **ASP.NET MVC5**, **Entity Framework (Code First + Migrations)**
- **SQL Server** (LocalDB/Express/Remote)
- **Bootstrap**, **jQuery**
- **Chart.js / Google Charts** (grafikler)
- **IIS Express** (geliştirme)

---

## 📂 Dizin Yapısı (özet)

/Controllers -> İş mantığı ve yönlendirmeler
/Models -> Veritabanı tabloları ve ViewModel sınıfları
/Views -> Razor görünümleri
/Migrations -> EF Code First migration dosyaları
/Content, /Scripts -> Statik dosyalar (css/js/img)
/web.config -> Uygulama & connection string ayarları



---

## 🔧 Kurulum
1. **Projeyi klonla**
   ```bash
   git clone https://github.com/<kullanici-adin>/MVC_Online-Ticari_Otomasyon.git
2. Visual Studio 2022 ile aç

   -MVC_Online-Ticari_Otomasyon.sln dosyasını çift tıkla.

3. NuGet paketlerini geri yükle

   -Çözüm → sağ tık → NuGet Paketlerini Geri Yükle

4. Veritabanını güncelle (EF Migrations)

   -Tools > NuGet Package Manager > Package Manager Console aç →
         Update-Database
5. Projeyi çalıştır

   -F5 tuşuna bas → IIS Express üzerinde açılır.


👤 Roller ve Yetkiler

Admin: Tüm modüllere erişim, yönetimsel işlemler

Personel: Kendi satışlarını ve bağlı olduğu departmanı görür

Cari: Kendi satış/fatura geçmişini görüntüler

🛠️ Sık Karşılaşılan Sorunlar

NuGet paketleri eksik/hatalı → NuGet Paketlerini Geri Yükle

Veritabanı bağlantı hatası → web.config içindeki connection string’i kontrol edin

Migration çakışmaları → Update-Database -Verbose ile logları inceleyin

📜 Lisans

Bu proje eğitim amaçlıdır. Dilerseniz MIT Lisansı ile paylaşabilirsiniz.




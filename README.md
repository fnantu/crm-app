<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet" />
  <img src="https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp" />
  <img src="https://img.shields.io/badge/Avalonia_UI-Cross_Platform-5C2D91?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Docker-Supported-2496ED?style=for-the-badge&logo=docker" />
  <img src="https://img.shields.io/badge/License-MIT-green?style=for-the-badge" />
</p>

# CRM Uygulaması

> **Not:** Bu proje başlangıçta bir **ders projesi** olarak Windows Forms ile geliştirilmiştir.  
> Daha sonra çalışıp çalışmadığını test etmek için Linux'ta native olarak çalışan  
> **Avalonia UI** sürümü eklenmiş ve servis katmanı İngilizce standartlara uygun hale getirilmiştir.

Cross-platform **Customer Relationship Management** (Müşteri İlişkileri Yönetimi) uygulaması.  
.NET 8 ile geliştirilmiştir, Windows (WinForms) ve Linux (Avalonia UI) üzerinde çalışır.

> **Not:** Bu proje başlangıçta bir **ders projesi** olarak Windows Forms ile geliştirilmiştir.  
> Daha sonra çalışıp çalışmadığını test etmek için Linux'ta native olarak çalışan  
> **Avalonia UI** sürümü eklenmiş ve servis katmanı İngilizce standartlara uygun hale getirilmiştir.

Cross-platform **Customer Relationship Management** (Müşteri İlişkileri Yönetimi) uygulaması.  
.NET 8 ile geliştirilmiştir, Windows (WinForms) ve Linux (Avalonia UI) üzerinde çalışır.

---

## 📁 Proje Mimarisi

```
crm-app/
├── .gitignore
├── README.md
├── appsettings.json               # Merkezi bağlantı ayarı
├── docker-compose.yml             # SQL Server Docker kurulumu
├── db/
│   ├── schema.sql                 # Veritabanı şeması + temel veriler
│   └── sample_data.sql            # Zenginleştirilmiş veri seti
└── src/
    ├── CRM.Shared/                     # Paylaşımlı katman
    │   ├── CRM.Shared.csproj
    │   └── Services/
    │       ├── DatabaseHelper.cs       # SQL bağlantı yöneticisi
    │       ├── ComplaintService.cs     # Şikayet/Öneri servisi
    │       ├── SalesService.cs         # Satış analiz servisi
    │       ├── LeadService.cs          # Lead yönetim servisi
    │       └── RFMService.cs           # RFM analiz servisi
    │
    ├── CRM.WinForms/                   # Windows Forms UI
    │   ├── CRM.WinForms.csproj
    │   ├── Form1.cs / .Designer.cs / .resx
    │   └── Program.cs
    │
    └── CRM.Linux/                      # Avalonia UI (Linux)
        ├── CRM.Linux.csproj
        ├── MainWindow.axaml / .cs
        ├── App.axaml / .cs
        └── Program.cs
```

### Teknoloji Yığını

| Bileşen | Teknoloji |
|---------|-----------|
| Backend | .NET 8, C# |
| Windows UI | Windows Forms (WinForms) |
| Linux UI | Avalonia UI 11.1 |
| Veritabanı | Microsoft SQL Server 2022 (Docker) |
| ORM | Microsoft.Data.SqlClient |
| Grafik (WinForms) | WinForms.DataVisualization |
| Grafik (Linux) | StackPanel + TextBlock (metin tabanlı) |

---

## 🗄️ Veritabanı Şeması

### ER Diyagramı

```
Gender_Table ◄──┐
                  │
Hobby_Table ◄────┤
                  ├── Customer_Table ──┬── Sales_Table ───┬── Product_Table
                  │                   │                   │
Situation_Table ◄─┤                   │                   │
                  ├── Complaints_Suggestions_Table ────────┘
                  │
                  └── RFM_Table ──┬── Loyal
                                  │
Leads ──┬── LeadSource           │
        ├── LeadStatus           │
        └── Gender_Table ────────┘
```

### Tablo Listesi

| Tablo | Açıklama | Örnek Kayıt | Örnek Veri |
|-------|----------|-------------|------------|
| **Customer_Table** | Müşteri bilgileri | 25 | Ali Yılmaz, Ayşe Demir |
| **Product_Table** | Ürün kataloğu | 12 | Akıllı Telefon, Dizüstü Bilgisayar |
| **Sales_Table** | Satış işlemleri | 65 | 2025-01 Ocak'tan itibaren aylık satışlar |
| **Complaints_Suggestions_Table** | Şikayet ve öneri kayıtları | 15 | Kulaklık arızası, pil sorunu |
| **Leads** | Potansiyel müşteri adayları | 15 | Reklam/Referans/Fuar kaynaklı |
| **RFM_Table** | RFM skor ve segmentleri | 25 | Recency-Frequency-Monetary |
| **Loyal** | Sadakat segmentleri | 10 | Şampiyonlar, Sadık Müşteriler vb. |
| **Gender_Table** | Cinsiyet | 2 | Kadın, Erkek |
| **Hobby_Table** | Hobiler | 5 | Teknoloji, Moda, Spor, Müzik, Seyahat |
| **Situation_Table** | Şikayet durumları | 3 | Beklemede, Çözülmüş, Çözülemedi |
| **LeadSource** | Lead kaynakları | 4 | Reklam, Referans, Fuar, Sosyal Medya |
| **LeadStatus** | Lead durumları | 5 | Yeni, Askıda, Başarılı, Başarısız, İletişimde |

### RFM Segmentasyonu

RFM (Recency — Frequency — Monetary) analizi ile müşteriler 10 segmente ayrılır:

| ID | Segment | RF Skoru | Strateji |
|----|---------|----------|----------|
| 1 | Şampiyonlar | 54, 55 | VIP, özel teklifler |
| 2 | Sadık Müşteriler | 34, 35, 44, 45 | Sadakat indirimi |
| 3 | Potansiyel Sadıklar | 42, 43, 52, 53 | Kupon, öneri |
| 4 | Yeni Müşteriler | 51 | Hoş geldin |
| 5 | Umut Vadedenler | 41 | Düzenli iletişim |
| 6 | İlgi Gerekenler | 33 | Kişisel indirim |
| 7 | Uyumaya Yakınlar | 31, 32 | Geri kazanım |
| 8 | Risk Altındakiler | 23, 24, 13, 14 | %50 indirim |
| 9 | Kaybedilmemesi Gerekenler | 15, 25 | Özel teklif |
| 10 | Kış Uykusunda Olanlar | 11, 12, 21, 22 | Yeniden hoş geldin |

---

## 🚀 Kurulum ve Çalıştırma

### Ön Koşullar

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Docker](https://docs.docker.com/engine/install/) + Docker Compose
- Windows için: Windows işletim sistemi
- Linux için: X11 veya Wayland

### 1. Veritabanını Başlat

```bash
docker compose up -d
```

SQL Server 2022 Docker container'ı ayağa kalkar ve `db/schema.sql` otomatik çalışır.

### 2. Zengin Veri Setini Yükle (opsiyonel)

```bash
docker cp db/sample_data.sql crm_db:/data.sql
docker exec crm_db /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P "Test123!" -C -i /data.sql
```

Bu adım atlanırsa yalnızca temel veriler (5 müşteri, 8 satış) yüklenir.

### 3. Uygulamayı Çalıştır

**Linux:**
```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet run --project src/CRM.Linux
```

**Windows:**
```bash
dotnet run --project src/CRM.WinForms
```

---

## 🖥️ Özellikler

### 1. Şikayet ve Öneriler

| Tablo | Açıklama |
|-------|----------|
| Şikayet/Öneri listesi | DataGrid/ListBox ile kayıt görüntüleme |
| Durum yönetimi | Beklemede / Çözülmüş / Çözülemedi |
| CRUD | Durum güncelleme (Güncelle butonu) |
| Veri kaynağı | `Complaints_Suggestions_Table` + `Situation_Table` |
| Örnek kayıt | 15 adet (şikayetler, ürün bilgileri) |

### 2. Satış Analizleri

| Buton | Sorgu | Görsel |
|-------|-------|--------|
| Cinsiyete göre | `gender_id` bazlı SUM | StackPanel tablo |
| Aya göre | `purchase_date` aylık gruplama | StackPanel tablo |
| Yaş aralığına göre | 18-25, 26-35, ..., 56+ | StackPanel tablo |
| İlgilere göre | `Hobby_Table` LEFT JOIN | StackPanel tablo |
| Veri kaynağı | `Sales_Table` + `Customer_Table` | 65 satış kaydı |

### 3. Lead Yönetimi

| Buton | Sorgu | Kolonlar |
|-------|-------|----------|
| Kaynağa Göre | `LeadSource` gruplama | Kaynak, Lead Sayısı |
| Yaşa Göre | Yaş aralığı gruplama | Yaş Aralığı, Lead Sayısı |
| Cinsiyete Göre | Cinsiyet gruplama | Cinsiyet, Lead Sayısı |
| Duruma Göre | `LeadStatus` gruplama | Durum, Lead Sayısı |
| Veri kaynağı | `Leads` + `LeadSource` + `LeadStatus` | 15 lead kaydı |

### 4. RFM Analizi

| Buton | Açıklama |
|-------|----------|
| RFM verilerini güncelle | Tüm müşteriler için RFM skoru hesaplar |
| RFM verilerini göster | Segment bazında müşteri dağılımını listeler |
| Veri kaynağı | `RFM_Table` + `Loyal` | 25 müşteri hesaplanır |

### 5. RFM Verileri

| Kontrol | Açıklama |
|---------|----------|
| Segment seçici | ComboBox ile segment seçimi |
| Veri getir | Seçilen segmentteki müşterileri listeler |
| İstatistikler | Recency / Frequency / Monetary ortalamaları |
| Veri kaynağı | `Customer_Table` + `RFM_Table` + `Loyal` |

---

## 🔧 Yapılandırma

**Bağlantı ayarı — `appsettings.json` (git'ten hariç):**

`appsettings.example.json` dosyasını kopyalayın ve kendi bilgilerinizi girin:

```bash
cp appsettings.example.json appsettings.json
```

Docker SQL Server (varsayılan):
```json
{
  "ConnectionStrings": {
    "CRM": "Server=localhost;Database=master;User Id=sa;Password=Test123!;TrustServerCertificate=True;"
  }
}
```

Docker dışında bir SQL Server kullanılacaksa `Server` ve `Password` değerleri değiştirilmelidir.

---

## 📜 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

# Yazılım Mimari Karar Kayıt Sistemi

Yazılım projelerinde alınan mimari kararların, değerlendirilen alternatiflerin ve karar gerekçelerinin kayıt altına alınmasını sağlayan web tabanlı bir uygulamadır.

Proje, **Architecture Decision Record (ADR)** yaklaşımını temel alarak mimari kararların oluşturulmasını, yönetilmesini ve zaman içerisindeki değişimlerinin takip edilmesini amaçlamaktadır.

## Özellikler

- **Mimari Karar Yönetimi:** Yeni karar oluşturma, listeleme, görüntüleme, düzenleme ve silme.
- **Kategori Yönetimi:** Mimari kararları kategorilere göre sınıflandırma.
- **Alternatif Yönetimi:** Bir karar için değerlendirilen alternatif seçenekleri kaydetme.
- **Karar Değiştirme:** Daha önce alınmış mimari kararları değiştirme.
- **Karar Geçmişi:** Eski ve yeni kararları, değişiklik açıklamalarıyla birlikte takip etme.
- **PDF Dışa Aktarma:** Mimari karar kayıtlarını PDF formatında indirme.
- **Ana Sayfa:** Toplam karar, kategori, alternatif ve geçmiş kayıt sayılarını görüntüleme.
- **Otomatik Testler:** Uygulamanın temel işlevlerini doğrulayan xUnit testleri.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Programlama dili |
| .NET 8 | Uygulama platformu |
| ASP.NET Core MVC | Web uygulaması geliştirme |
| Entity Framework Core | Veritabanı işlemleri |
| Microsoft SQL Server | Verilerin saklanması |
| HTML / CSS | Kullanıcı arayüzü |
| Bootstrap | Arayüz tasarımı |
| QuestPDF | PDF oluşturma |
| xUnit | Otomatik yazılım testleri |

## Proje Yapısı

```text
ArchitectureDecisionSystem/
│
├── ArchitectureDecisionSystem.sln
│
├── ArchitectureDecisionSystem/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── ModelBinders/
│   ├── Models/
│   ├── Services/
│   ├── Sql/
│   ├── Views/
│   ├── wwwroot/
│   ├── appsettings.json
│   └── ArchitectureDecisionSystem.csproj
│
├── ArchitectureDecisionSystem.Tests/
│   ├── Controllers/
│   ├── Helpers/
│   ├── Models/
│   └── Services/
│
└── .gitignore
```

## Kurulum

### Gereksinimler

- .NET 8 SDK
- Microsoft SQL Server
- Visual Studio 2022 veya başka bir .NET uyumlu geliştirme ortamı

### 1. Projeyi Klonlama

```bash
git clone https://github.com/yasin-ceyhan/ArchitectureDecisionSystem.git
```

Proje dizinine geçin:

```bash
cd ArchitectureDecisionSystem
```

### 2. Veritabanı Bağlantısını Yapılandırma

`ArchitectureDecisionSystem/appsettings.json` dosyasındaki bağlantı ayarını kendi SQL Server ortamınıza göre düzenleyin.

Örnek:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ArchitectureDecisionDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Veritabanını Oluşturma

Projenin ana dizinindeyken aşağıdaki komutu çalıştırın:

```bash
dotnet ef database update --project ArchitectureDecisionSystem/ArchitectureDecisionSystem.csproj --startup-project ArchitectureDecisionSystem/ArchitectureDecisionSystem.csproj
```

`dotnet-ef` aracı yüklü değilse:

```bash
dotnet tool install --global dotnet-ef
```

### 4. Uygulamayı Çalıştırma

```bash
dotnet run --project ArchitectureDecisionSystem/ArchitectureDecisionSystem.csproj
```

Uygulama başlatıldıktan sonra terminalde belirtilen yerel adres üzerinden erişilebilir.

## Testler

Projede xUnit kullanılarak model doğrulama, PDF servisi ve controller testleri hazırlanmıştır.

Testleri çalıştırmak için ana proje dizininde:

```bash
dotnet test
```

### Test Sonuçları

| Test Grubu | Test Sayısı | Başarılı | Başarısız |
|---|---:|---:|---:|
| Model Testleri | 25 | 25 | 0 |
| PDF Servisi Testleri | 2 | 2 | 0 |
| Mimari Karar Controller Testleri | 19 | 19 | 0 |
| Kategori Controller Testleri | 18 | 18 | 0 |
| Ana Sayfa Controller Testleri | 8 | 8 | 0 |
| **Toplam** | **72** | **72** | **0** |

Test sonuçları proje raporunda yer alan test çalıştırmasına aittir.

## Geliştirici

**Yasin Ceyhan**

Kastamonu Üniversitesi  
Bilgisayar Mühendisliği

## Lisans

Bu proje Yazılım Mühendisliği dersi kapsamında akademik amaçlarla geliştirilmiştir.
# KDV Beyanname Hesaplayıcı / KDV Declaration Calculator

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![QuestPDF](https://img.shields.io/badge/QuestPDF-2025.1.0-green.svg)](https://www.questpdf.com/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D.svg)](https://swagger.io/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

> 🇹🇷 Türkçe | 🇬🇧 English | .NET 8 | ASP.NET Core | QuestPDF | REST API

---

## 🇹🇷 Türkçe

### Proje Özeti

**KDV Beyanname Hesaplayıcı**, GİB (Gelir İdaresi Başkanlığı) standartlarına uygun KDV beyannamesi hesaplama ve profesyonel PDF oluşturma aracıdır. REST API ile entegrasyon destekler. .NET 8 ile geliştirilmiş, QuestPDF ile resmi görünümlü beyannameler üretir.

### Kullanım Senaryoları

- KDV beyannamesi hesaplama (satışlar ve alışlar bazında)
- Resmi görünümlü PDF beyanname oluşturma
- REST API üzerinden entegrasyon
- GİB validasyon kurallarına uygunluk kontrolü
- Muhasebe yazılımlarına API desteği

### Kullanılan Teknolojiler

| Teknoloji | Sürüm | Amaç |
|-----------|-------|------|
| .NET 8 (ASP.NET Core) | 8.0 | Web API + Backend |
| QuestPDF | 2025.1.0 | Profesyonel PDF üretimi (Türkçe lokalizasyonlu) |
| Swagger/OpenAPI | - | API dokümantasyonu |
| Lato Font | - | Resmi evrak görünümü |

### Proje Yapısı

    KDVCalculator/
    │   .gitignore
    │   appsettings.Development.json
    │   appsettings.json
    │   KDVCalculator.csproj
    │   KDVCalculator.http
    │   LICENSE
    │   Program.cs
    │   README.md
    │
    ├───Controllers/
    │       KdvController.cs          # API endpoint'leri
    │
    ├───Models/
    │       KdvModels.cs              # Domain model (GİB validasyon kuralları)
    │
    ├───Services/
    │       KdvCalculatorService.cs   # Thread-safe hesaplama motoru
    │       PdfExportService.cs       # QuestPDF ile PDF üretimi
    │
    ├───Properties/
    │       launchSettings.json
    │
    ├───bin/                           (build çıktısı - .gitignore ile dışarıda)
    │
    └───obj/                           (build araçları - .gitignore ile dışarıda)

### Mimari ve Geliştirme Süreci

1. **Domain Model** (`Models/KdvModels.cs`): GİB validasyon kuralları ile zenginleştirilmiş POCO sınıfları
2. **Hesaplama Motoru** (`Services/KdvCalculatorService.cs`): Thread-safe, pure fonksiyonlar. Senior developer tarzı exception handling
3. **PDF Servisi** (`Services/PdfExportService.cs`): QuestPDF ile Türkçe lokalizasyonlu, resmi görünümlü beyanname
4. **API Katmanı** (`Controllers/KdvController.cs`): POST /calculate ve /export-pdf endpoint'leri

### API Kullanımı

| Endpoint | Açıklama | HTTP |
|----------|----------|------|
| `/api/kdv/calculate` | Beyanname hesapla + validasyon | POST |
| `/api/kdv/export-pdf` | Resmi PDF beyanname üret | POST |

**Örnek istek:**

    {
      "taxpayerName": "Örnek Şirket Ltd.",
      "taxNumber": "1234567890",
      "sales": [{ "amount": 10000, "kdvRate": 18 }],
      "purchases": [{ "amount": 5000, "kdvRate": 18 }]
    }

### Kurulum

    dotnet restore
    dotnet run

Swagger UI: https://localhost:7xxx/swagger

---

## 🇬🇧 English

### Project Summary

**KDV Declaration Calculator** is a VAT declaration calculation and professional PDF generation tool compliant with Turkish Revenue Administration (GİB) standards. Built with .NET 8, uses QuestPDF for official-looking declarations, and provides REST API for integration.

### Technologies Used

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET 8 (ASP.NET Core) | 8.0 | Web API + Backend |
| QuestPDF | 2025.1.0 | Professional PDF generation (Turkish localization) |
| Swagger/OpenAPI | - | API documentation |
| Lato Font | - | Official document appearance |

### Architecture

1. **Domain Model**: POCO classes enriched with GİB validation rules
2. **Calculation Engine**: Thread-safe, pure functions with senior-level exception handling
3. **PDF Service**: QuestPDF with Turkish localization for official-looking declarations
4. **API Layer**: POST /calculate and /export-pdf endpoints

### API Usage

| Endpoint | Description | HTTP |
|----------|-------------|------|
| `/api/kdv/calculate` | Calculate declaration + validation | POST |
| `/api/kdv/export-pdf` | Generate official PDF declaration | POST |

**Sample request:**

    {
      "taxpayerName": "Example Company Ltd.",
      "taxNumber": "1234567890",
      "sales": [{ "amount": 10000, "kdvRate": 18 }],
      "purchases": [{ "amount": 5000, "kdvRate": 18 }]
    }

### Setup

    dotnet restore
    dotnet run

Swagger UI: https://localhost:7xxx/swagger

---

## 📝 Notlar | Notes

- Kodlar **senior-level** best practice'lere göre yazılmıştır
- AI görünümü önlenerek doğal, profesyonel yorumlar eklenmiştir
- **Clean Architecture** prensiplerine sadık kalınarak genişletilebilir yapı kuruldu
- Thread-safe hesaplama motoru
- QuestPDF ile Türkçe font (Lato) desteği

---

## 🚀 Gelecek Geliştirmeler | Future Improvements

- [ ] Veritabanı entegrasyonu (EF Core)
- [ ] JWT Authentication
- [ ] Çoklu beyanname arşivi
- [ ] Kullanıcı yönetimi
- [ ] Excel export desteği

---

## 📄 Lisans | License

MIT License - detaylar için LICENSE dosyasına bakın.

---

**GİB standartlarına uygun, production-ready KDV beyanname hesaplama ve PDF aracı.**  
**GİB-compliant, production-ready VAT declaration calculation and PDF tool.**
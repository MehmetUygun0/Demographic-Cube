# Demographic Cube

## Proje Özeti
**Demographic Cube**, MSSQL üzerinde önceden özetlenmiş küp tablolarıyla kurulmuş salt-okunur **ROLAP (Relational OLAP)** demografik veri yapısı üzerinde doğal dilde (Türkçe) soru sorarak otomatik sorgu üreten ve sonuçları görselleştiren yapay zeka destekli bir veri analizi uygulamasıdır. Backend tarafı **.NET 11**, frontend tarafı **Next.js** ile geliştirilmektedir.

## Canlı Erişim
- **Canlı Uygulama:** *(Canlıya alındıktan sonra eklenecektir)*
- **Health Check:** *(Canlıya alındıktan sonra eklenecektir — yerel adres: `http://localhost:5208/api/health`)*

## Dizin Yapısı
- `backend/` — .NET 11 Web API (`Domain`, `Application`, `Infrastructure`, `Api`)
- `frontend/` — Next.js arayüzü
- `tests/` — xUnit birim testleri
- `docs/` — Proje dokümantasyonu (`01_PRD.md`, `02_ARCHITECTURE.md`, `03_AI_WORKFLOW.md`, `04_TEST_REPORT.md`)

## Kurulum ve Çalıştırma

### 1. Ortam Değişkenleri
```bash
cp .env.example .env
cp backend/.env.example backend/.env
```
> `.env` dosyalarını kesinlikle Git'e eklemeyin.

### 2. Backend (Yerel)
```bash
dotnet build backend/DemographicCube.slnx
dotnet test backend/DemographicCube.slnx
dotnet run --project backend/src/DemographicCube.Api
```

### 3. Docker Compose ile Çalıştırma
```bash
docker compose up --build
```

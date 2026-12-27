# Demographic Cube

## Proje Özeti
**Demographic Cube**, MSSQL üzerinde önceden özetlenmiş küp tablolarıyla kurulmuş salt-okunur **ROLAP (Relational OLAP)** demografik veri yapısı üzerinde doğal dilde (Türkçe) soru sorarak otomatik sorgu üreten ve sonuçları görselleştiren yapay zeka destekli bir veri analizi uygulamasıdır. Backend tarafı **.NET 11**, frontend tarafı **Next.js** ile geliştirilmektedir.

## Canlı Erişim
- **Canlı Uygulama:** https://demograph-cube.duckdns.org/
- **Health Check:** https://demograph-cube.duckdns.org/api/health

## Dizin Yapısı
- `backend/` — .NET 11 Web API (`Domain`, `Application`, `Infrastructure`, `Api`)
- `frontend/` — Next.js arayüzü
- `tests/` — xUnit birim testleri
- `docs/` — Proje dokümantasyonu (`01_PRD.md`, `02_ARCHITECTURE.md`, `03_AI_WORKFLOW.md`, `04_TEST_REPORT.md`)

## Kurulum ve Çalıştırma

### 1. Veritabanı Kurulumu (`TrCube`)
Anonimleştirilmiş SQL Server veritabanı yedeğini (`TrCube.bak`, ~1,76 GB) indirip MSSQL'e geri yükleyin:
- **Doğrudan İndir:** [TrCube.bak (`db-v1.0`)](https://github.com/MehmetUygun0/Demograph-Cube/releases/download/db-v1.0/TrCube.bak)
- **Release Sayfası:** [GitHub Releases — `db-v1.0`](https://github.com/MehmetUygun0/Demograph-Cube/releases/tag/db-v1.0)

Geri yükleme için iki yöntemden birini kullanabilirsiniz:
- **SSMS ile:** *Databases* → sağ tık → **Restore Database...** → *Device* üzerinden `TrCube.bak` dosyasını seçip **OK** deyin.
- **T-SQL ile:**
  ```sql
  RESTORE DATABASE TrCube
  FROM DISK = N'C:\dosya\yolu\TrCube.bak'
  WITH RECOVERY;
  ```

### 2. Ortam Değişkenleri
```bash
cp .env.example .env
cp backend/.env.example backend/.env
```
> `.env` dosyalarını kesinlikle Git'e eklemeyin.

### 3. Backend (Yerel)
```bash
dotnet build backend/DemographicCube.slnx
dotnet test backend/DemographicCube.slnx
dotnet run --project backend/src/DemographicCube.Api
```

### 4. Docker Compose ile Çalıştırma
```bash
docker compose up --build
```

# Test ve Kalite Güvencesi Raporu

## Test Stratejisi
Backend tarafında xUnit ve Moq kullanılarak dış bağımlılıklardan (veritabanı ve OpenAI API) izole edilmiş temel birim testleri yazılmıştır:
- **Domain Testleri (`DomainEntityTests`):** `EntityTypes` enum değerlerinin eksiksizliği ile temel varlık (`DimCity`, `FactPopulation`) özellik atamaları.
- **Controller Testleri (`HealthControllerTests`, `PromptControllerTests`):** Veritabanı açık/kapalı durumlarında `200 OK` / `503` dönüşleri, başarılı prompt akışı, başarısız prompt durumunda sorgunun çalıştırılmaması ve sorgu hatası yönetimi.
- **Hata Yönetimi Testleri (`GlobalExceptionHandlerTests`):** `ValidationException` (400), `HttpRequestException` (502), `TimeoutException` (504) ve üretim ortamında genel hata (500) yanıtlarının kontrolü.

## Çalıştırma Komutları
```bash
# Çözümü derleme
dotnet build backend/DemographicCube.slnx

# Tüm birim testlerini çalıştırma
dotnet test backend/DemographicCube.slnx
```

## Test Sonuçları
Yerel doğrulama sonuçları (`.NET 11.0`):
- **Derleme (`dotnet build`):** Başarılı — `0 Uyarı`, `0 Hata`
- **Testler (`dotnet test`):** **13 / 13 Başarılı** (`Başarısız: 0`, `Atlanan: 0`, `Süre: ~657 ms`)

## Bilinen Kısıtlar
- Mevcut testler yalnızca birim (unit) testleridir; gerçek MSSQL veritabanı ve canlı OpenAI API ile uçtan uca entegrasyon testleri henüz eklenmemiştir.
- `Application` servisleri (`MainService`, `FindModelService`, `GenerateQueryWithAIService`, `PromptRequestValidator`) ve `QueryAuditingService` için ek birim testleri bir sonraki aşamada eklenecektir.
- Frontend testleri ve GitHub Actions CI hattı bir sonraki aşamada tamamlanacaktır.

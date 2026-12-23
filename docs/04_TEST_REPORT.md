# Test ve Kalite Güvencesi Raporu

## Test Stratejisi
Backend tarafında xUnit ve Moq kullanılarak dış bağımlılıklardan (veritabanı ve OpenAI API) izole edilmiş temel birim testleri yazılmıştır:
- **Domain Testleri (`DomainEntityTests`):** `EntityTypes` enum değerlerinin eksiksizliği ile temel varlık (`DimCity`, `FactPopulation`) özellik atamaları.
- **Controller Testleri (`HealthControllerTests`, `PromptControllerTests`):** Veritabanı açık/kapalı durumlarında `200 OK` / `503` dönüşleri, başarılı prompt akışı, başarısız prompt durumunda sorgunun çalıştırılmaması ve sorgu hatası yönetimi.
- **Hata Yönetimi Testleri (`GlobalExceptionHandlerTests`):** `ValidationException` (400), `HttpRequestException` (502), `TimeoutException` (504) ve üretim ortamında genel hata (500) yanıtlarının kontrolü.
- **Doğrulama Testleri (`PromptRequestValidatorTests`):** Boş, çok kısa, 3 kelimeden az ve geçerli Türkçe soruların doğrulama kuralları.
- **Servis ve Güvenlik Denetimi Testleri (`MainServiceTests`, `QueryAuditingServiceTests`):** Salt-okunur LINQ sorgularının onaylanması, tehlikeli/izinsiz çağrıların (`SaveChangesAsync`, `System.IO.File.Delete`) reddedilmesi ve `MainService` temel akışları.

## Çalıştırma Komutları
```bash
# Çözümü Release modunda derleme
dotnet build backend/DemographicCube.slnx --configuration Release

# Tüm birim testlerini çalıştırma
dotnet test backend/DemographicCube.slnx --configuration Release --no-build
```

## Test Sonuçları
Yerel doğrulama sonuçları (`.NET 11.0`, Release):
- **Derleme (`dotnet build`):** Başarılı — `0 Uyarı`, `0 Hata`
- **Testler (`dotnet test`):** **24 / 24 Başarılı** (`Başarısız: 0`, `Atlanan: 0`, `Süre: ~1 sn`)
- **CI/CD:** `.github/workflows/ci.yml` hattı her `push` (`main`, `dev/*`) ve `pull_request` (`main`) işleminde otomatik derleme ve test çalıştırır.

## Bilinen Kısıtlar
- Mevcut testler birim (unit) testleridir; gerçek MSSQL veritabanı ve canlı OpenAI API ile uçtan uca entegrasyon testleri henüz eklenmemiştir.
- Frontend kodları eklendikten sonra CI hattına frontend lint ve build adımları da dahil edilecektir.

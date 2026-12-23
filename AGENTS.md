# Yapay Zeka Kodlama Asistanı Kuralları (AGENTS.md)

Bu dosya, projede çalışan tüm yapay zeka kodlama araçlarının uyması gereken temel kuralları tanımlar.

## 1. Proje ve Klasör Düzeni
- Backend kodları `backend/src/` altında 4 katmanda tutulur: `DemographicCube.Domain`, `DemographicCube.Application`, `DemographicCube.Infrastructure`, `DemographicCube.Api`.
- Frontend kodları `frontend/src/` altında yer alır.
- Tüm otomatik testler `tests/` klasöründe tutulur.
- Dokümantasyon dosyaları `docs/` altında ve ödev yönergesindeki adlarla (`01_PRD.md`, `02_ARCHITECTURE.md`, `03_AI_WORKFLOW.md`, `04_TEST_REPORT.md`) bulunur.

## 2. Geliştirme ve Test Kuralları
- Yeni bir özellik, servis veya API uç noktası eklendiğinde `tests/` altında en az bir birim testi yazılmalıdır.
- Kod sade, okunabilir ve katman sorumluluklarına uygun olmalıdır.
- Değişikliklerden sonra şu komutlar çalıştırılıp hatasız geçtiği doğrulanmalıdır:
  - `dotnet build backend/DemographicCube.slnx`
  - `dotnet test backend/DemographicCube.slnx`

## 3. Güvenlik ve Git Hijyeni
- API anahtarları (OpenAI API Key vb.) ve veritabanı şifreleri asla koda veya `appsettings.json` içine yazılmamalı, yalnızca `.env` üzerinden okunmalıdır.
- Doğrudan `main` dalına push yapılmaz; tüm geliştirmeler kendi geliştirici dalında (`dev/...` veya `feature/...`) yapılıp Pull Request ile birleştirilir.
- Commit mesajları kısa, açıklayıcı ve Türkçe yazılır.

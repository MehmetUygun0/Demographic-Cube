# Sistem Mimarisi ve Tasarım

## Sistem Mimarisi
Sistem, Clean Architecture yaklaşımıyla katmanlı olarak tasarlanmıştır. Kullanıcıdan gelen Türkçe soru önce doğrulanır, ardından yapay zeka yardımıyla uygun veri küpü bulunur, sorgu üretilir, güvenlik denetiminden geçer ve veritabanında çalıştırılır.

```mermaid
graph LR
    User[Tarayıcı / Next.js Frontend] --> API[DemographicCube.Api]
    API --> App[DemographicCube.Application]
    App --> Domain[DemographicCube.Domain]
    App --> Infra[DemographicCube.Infrastructure]
    Infra --> OpenAI[OpenAI Responses API]
    Infra --> Roslyn[QueryAuditing & Roslyn Executor]
    Roslyn --> DB[(MSSQL - TrCube)]
```

## Veritabanı Şeması (ERD)
Veritabanı, merkezi boyut tabloları (`DimCity`, `DimDate`), ana olgu tablosu (`FactPopulation`) ve önceden özetlenmiş demografik küp/görünüm tablolarından oluşur.

```mermaid
erDiagram
    DimCity {
        smallint CityKey PK
        string CityName
    }
    DimDate {
        int DateKey PK
        smallint Year
        tinyint Month
        tinyint Day
    }
    FactPopulation {
        int BirthDateKey FK
        int DeathDateKey FK
        smallint HomelandCityKey FK
        smallint AddressCityKey FK
        string Gender
        boolean IsAlive
    }
    CubeCityAgeSummary {
        smallint CityKey FK
        decimal AvgAge
        int TotalPopulation
    }
    CubeMigrationMatrix {
        smallint HomelandCityKey FK
        smallint AddressCityKey FK
        int PersonCount
    }

    DimCity ||--o{ FactPopulation : "kütük/ikamet"
    DimDate ||--o{ FactPopulation : "doğum/ölüm"
    DimCity ||--o{ CubeCityAgeSummary : "özetler"
    DimCity ||--o{ CubeMigrationMatrix : "göç ilişkisi"
```

## API Özeti
- `GET /api/health` — Veritabanı bağlantısı ve AI anahtarı durumunu döner (`200 OK` veya `503 Service Unavailable`).
- `POST /api/prompt` — Türkçe soruyu alır, doğrular, uygun modeli seçip sorguyu çalıştırır ve JSON sonuç döner.
- `POST /api/prompt/stream` — Aynı süreci Server-Sent Events (SSE) ile adım adım durum mesajları göndererek çalıştırır.
- `GET /api/test` — Örnek bir soruyla API akışını hızlı test etmek için kullanılır.

## Mimari Kararlar (ADR)

### ADR-01: Katmanlı Mimari (Clean Architecture) ve .NET 11 Seçimi
- **Bağlam:** Proje birden fazla geliştirici tarafından paralel olarak geliştirilmektedir (Domain, Application, Infrastructure, Api).
- **Karar:** Backend tarafı 4 ayrı projeye (`Domain`, `Application`, `Infrastructure`, `Api`) bölünmüştür.
- **Gerekçe:** Arayüzler (`Application/Interfaces`) ile somut uygulamalar (`Infrastructure`) ayrıldığı için ekip üyeleri birbirini engellemeden çalışabilmekte ve servisler kolayca mock'lanarak test edilebilmektedir.

### ADR-02: Üretilen Sorgular İçin Güvenlik Denetimi ve Roslyn Çalıştırıcısı
- **Bağlam:** Yapay zeka tarafından üretilen sorguların doğrudan çalıştırılması güvenlik riski taşır.
- **Karar:** Üretilen sorgular çalıştırılmadan önce `QueryAuditingService` ile denetlenir ve yalnızca izin verilen salt-okunur işlemler `RoslynQueryExecutor` üzerinden yürütülür.
- **Gerekçe:** İstenmeyen kod çalıştırma veya veri değiştirme risklerini en aza indirerek sistemi güvenli tutar.

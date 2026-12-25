# Sistem Mimarisi ve Tasarım

## Sistem Mimarisi
Sistem, katmanlı mimari yaklaşımıyla tasarlanmıştır. Kullanıcıdan gelen Türkçe soru önce doğrulanır, ardından yapay zeka yardımıyla uygun veri küpü bulunur, sorgu üretilir, güvenlik denetiminden geçer ve veritabanında çalıştırılır.

```mermaid
graph LR
    User["Tarayıcı / Next.js Frontend"] --> API[DemographicCube.Api]
    API --> App[DemographicCube.Application]
    App --> Domain[DemographicCube.Domain]
    App --> Infra[DemographicCube.Infrastructure]
    Infra --> OpenAI[OpenAI Responses API]
    Infra --> Roslyn["QueryAuditing ve Roslyn Executor"]
    Roslyn --> DB[(MSSQL - TrCube)]
```

## Veritabanı Şeması (ERD)
`TrCube` veritabanı, MSSQL üzerinde önceden özetlenmiş küp tablolarıyla kurulmuş salt-okunur bir **ROLAP (Relational OLAP)** yapısıdır ve **13 tablo** (2 boyut tablosu, 1 ana olgu tablosu, 10 önceden özetlenmiş küp tablosu) ile **4 görünüm (view)** içerir.

```mermaid
erDiagram
    DimCity {
        smallint CityKey PK
        string CityName UK
    }
    DimDate {
        int DateKey PK
        date FullDate
        smallint Year
        tinyint Month
        string Season
    }
    FactPopulation {
        int BirthDateKey FK
        int DeathDateKey FK
        smallint HomelandCityKey FK
        smallint AddressCityKey FK
        string Gender
        string MartialStatus
        boolean IsAlive
        decimal CurrentAgeYears
    }
    Cube_BirthDeathMonthly {
        smallint EventYear
        tinyint EventMonth
        string Season
        string Gender
        bigint BirthCount
        bigint DeathCount
    }
    Cube_BirthdayDayOfYear {
        tinyint BirthMonth
        tinyint BirthDay
        bigint TotalBornCount
        int AliveCount
        int DeceasedCount
    }
    Cube_CityAgeSummary {
        string AddressCity
        string Gender
        bigint AliveCount
        decimal AvgAgeYears
    }
    Cube_CityMigrationSummary {
        string Scope
        string CityName
        bigint TotalHomelandCount
        bigint TotalResidentCount
        bigint NetMigration
    }
    Cube_FertilityByYearCity {
        string YearType
        smallint CohortYear
        string CityName
        bigint MotherCount
        decimal AvgChildrenPerMother
    }
    Cube_LifeExpectancy {
        smallint DeathYear
        string HomelandCity
        string Gender
        bigint DeceasedCount
        decimal AvgLifespanYears
    }
    Cube_MigrationMatrix {
        string HomelandCity
        string AddressCity
        boolean IsSameCity
        bigint TotalCount
        int AliveCount
    }
    Cube_NameTrendsByYear {
        smallint BirthYear
        string FirstName
        string Gender
        bigint PersonCount
    }
    Cube_NameTrendsByYearCity {
        string CityType
        string CityName
        smallint BirthYear
        string FirstName
        string Gender
        bigint PersonCount
    }
    Cube_ParentAgeByYear {
        int BirthYear
        bigint MotherSampleCount
        decimal AvgMotherAgeAtBirth
        bigint FatherSampleCount
        decimal AvgFatherAgeAtBirth
    }

    DimCity ||--o{ FactPopulation : "kütük/ikamet"
    DimDate ||--o{ FactPopulation : "doğum/ölüm"
    DimCity ||--o{ Cube_CityAgeSummary : "il bazlı yaş özeti"
    DimCity ||--o{ Cube_CityMigrationSummary : "il göç özeti"
    DimCity ||--o{ Cube_FertilityByYearCity : "il doğurganlık"
    DimCity ||--o{ Cube_LifeExpectancy : "il yaşam süresi"
    DimCity ||--o{ Cube_MigrationMatrix : "göç matrisi"
    DimCity ||--o{ Cube_NameTrendsByYearCity : "il isim trendi"
    DimDate ||--o{ Cube_BirthDeathMonthly : "aylık doğum/ölüm"
    DimDate ||--o{ Cube_BirthdayDayOfYear : "yılın günü"
    DimDate ||--o{ Cube_NameTrendsByYear : "yıllık isim trendi"
    DimDate ||--o{ Cube_ParentAgeByYear : "yıllık ebeveyn yaşı"
```

### Görünümler (Views — 4 Adet)
- `vw_CityAgeOverall` — İl bazında genel yaş ortalaması ve yaş grubu dağılımı
- `vw_LifeExpectancySummary` — Cinsiyete göre ortalama yaşam süresi özeti
- `vw_PeakBirthDeathSeasons` — Mevsim ve aylara göre doğum/ölüm yoğunluğu
- `vw_TopNamesByYear` — Yıllara göre en popüler isim sıralaması

## API Özeti
- `GET /api/health` — Veritabanı bağlantısı ve AI anahtarı durumunu döner (`200 OK` veya `503 Service Unavailable`).
- `POST /api/prompt` — Türkçe soruyu alır, doğrular, uygun modeli seçip sorguyu çalıştırır ve JSON sonuç döner.
- `POST /api/prompt/stream` — Aynı süreci Server-Sent Events (SSE) ile adım adım durum mesajları göndererek çalıştırır.
- `GET /api/test` — Örnek bir soruyla API akışını hızlı test etmek için kullanılır.

## Mimari Kararlar (ADR)

### ADR-01: Katmanlı Mimari ve .NET 11 Seçimi
- **Bağlam:** Proje birden fazla geliştirici tarafından paralel olarak geliştirilmektedir (Domain, Application, Infrastructure, Api).
- **Karar:** Backend tarafı 4 ayrı projeye (`Domain`, `Application`, `Infrastructure`, `Api`) bölünmüştür.
- **Gerekçe:** Arayüzler (`Application/Interfaces`) ile somut uygulamalar (`Infrastructure`) ayrıldığı için ekip üyeleri birbirini engellemeden çalışabilmekte ve servisler kolayca mock'lanarak test edilebilmektedir.

### ADR-02: Üretilen Sorgular İçin Güvenlik Denetimi ve Roslyn Çalıştırıcısı
- **Bağlam:** Yapay zeka tarafından üretilen sorguların doğrudan çalıştırılması güvenlik riski taşır.
- **Karar:** Üretilen sorgular çalıştırılmadan önce `QueryAuditingService` ile denetlenir ve yalnızca izin verilen salt-okunur işlemler `RoslynQueryExecutor` üzerinden yürütülür.
- **Gerekçe:** İstenmeyen kod çalıştırma veya veri değiştirme risklerini en aza indirerek sistemi güvenli tutar.

# Yapay Zeka Kullanım ve Hata Günlüğü

## Kullanılan YZ Araçları
- **Antigravity / Gemini:** Proje iskeletinin hazırlanması, GitHub repo ve kural (ruleset) kurulumu, birim testlerinin yazılması, derleme/test doğrulaması ve dokümantasyon oluşturma.
- **Cursor / GitHub Copilot:** Katmanlı backend kodlarının (Api, Application, Domain, Infrastructure) yazılması ve düzenlenmesi.

## Başarılı Prompt Örnekleri
1. **Repo ve Kısıtlama Kurulumu:** *"GitHub CLI ile yeni repo oluştur, önceki repodaki MainRule kısıtlamalarını birebir uygula ve geliştirme dalında klasörleri parça parça commitle."*  
   - **Sonuç:** `MainRule` (PR zorunluluğu, force-push engeli, silme engeli) otomatik olarak uygulandı ve temiz bir dal yapısı kuruldu.
2. **Basit Birim Testleri Yazımı:** *"tests klasöründe karmaşık olmayan, sadece backend için temel birim testleri yaz ve Türkçe mesajlarla commitle."*  
   - **Sonuç:** `Domain`, `HealthController`, `PromptController` ve `GlobalExceptionHandler` için 13 sade xUnit testi oluşturuldu ve tamamı ilk çalıştırmada geçti.

## YZ Hataları ve İnsan Müdahalesi
1. **Vaka 1 — `appsettings.json` İçinde Kalan API Anahtarı:**
   - **Sorun:** İlk yapılandırma dosyaları pushlanırken `backend/src/DemographicCube.Api/appsettings.json` içinde eski bir OpenAI API anahtarı unutulmuştu ve GitHub Push Protection push işlemini engelledi.
   - **Müdahale:** Anahtar dosyadan tamamen silindi, commit geçmişi temizlenerek yeniden oluşturuldu ve güvenli şekilde pushlandı.
2. **Vaka 2 — Üretilen Sorgularda Basit Metin Kontrolünün Yetersiz Kalması:**
   - **Sorun:** İlk aşamada yapay zekanın ürettiği sorguların güvenliği yalnızca temel metin/anahtar kelime kontrolleriyle yapılıyordu; bu yaklaşım farklı C# yazım biçimleriyle veya beklenmeyen metod çağrılarıyla aşılma riski taşıyordu.
   - **Müdahale:** Basit metin kontrolü kaldırılarak `QueryAuditingService` içinde **Roslyn sözdizimi ağacı (AST)** tabanlı denetime geçildi. Artık yalnızca izin verilen salt-okunur `_context` küp sorguları ve güvenli LINQ metodları kabul ediliyor; `SaveChangesAsync`, dosya/sistem çağrıları veya izinsiz sözdizimleri doğrudan engelleniyor.

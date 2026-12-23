# Ürün Gereksinim Dokümanı (PRD)

## Problem
Demografik veri küpleri (nüfus, doğum/ölüm, göç, yaş ortalamaları, isim trendleri vb.) genellikle büyük SQL tablolarında tutulur. Teknik bilgisi olmayan kullanıcıların bu tablolardan SQL yazmadan hızlıca özet ve grafik çıkarması zordur.

## Hedef Kitle
- Demografik verileri hızlıca incelemek isteyen araştırmacılar ve öğrenciler
- SQL bilmeden Türkçe soru sorarak tablo ve grafik görmek isteyen analistler
- Kurum içi karar destek raporları hazırlayan ekipler

## Kullanıcı Hikayeleri
- Bir kullanıcı olarak, Türkçe bir soru yazıp (ör. *"İllere göre yaş ortalaması en yüksek 10 şehir nedir?"*) sistemin doğru veri kümesini seçip sonucu getirmesini istiyorum.
- Bir kullanıcı olarak, sorgu işlenirken aşamaları canlı (stream) olarak görmek istiyorum; böylece sistemin ne yaptığını takip edebilirim.
- Bir sistem yöneticisi olarak, `/api/health` uç noktasından veritabanı ve yapay zeka yapılandırmasının durumunu kontrol etmek istiyorum.
- Bir sistem yöneticisi olarak, yapay zekanın ürettiği sorguların yalnızca salt-okunur ve güvenli olmasını istiyorum.

## MVP Kapsamı
- Türkçe doğal dil sorularını kabul eden REST API (`POST /api/prompt` ve `POST /api/prompt/stream`)
- Soruya en uygun demografik veri küpünü (EntityType) seçen yapay zeka servisi
- Seçilen küp için LINQ/sorgu üreten, güvenlik denetiminden geçiren ve çalıştıran altyapı
- Doğrulama (FluentValidation), hız sınırlama (Rate Limiting) ve merkezi hata yönetimi
- Sistem durumu kontrolü (`GET /api/health`)
- Sonuçları gösteren web arayüzü (Next.js)

## Kapsam Dışı
- Kullanıcı üyelik, rol ve oturum yönetim sistemi
- Veritabanında ekleme, güncelleme veya silme (CRUD) işlemleri
- Mobil uygulama (iOS / Android)
- E-posta veya SMS ile zamanlanmış rapor gönderimi

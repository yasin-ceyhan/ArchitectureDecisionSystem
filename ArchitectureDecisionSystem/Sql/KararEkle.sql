
USE ArchitectureDecisionDb;
GO

DECLARE @Seed TABLE
(
    Title NVARCHAR(200),
    CategoryName NVARCHAR(100),
    ProblemAndNeed NVARCHAR(MAX),
    DecisionName NVARCHAR(200),
    DecisionDescription NVARCHAR(MAX)
);

INSERT INTO @Seed VALUES
(N'İlişkisel Veritabanı Kullanımı', N'Veritabanı',
 N'Uygulamanın verileri güvenli ve tutarlı biçimde saklaması gerekmektedir.',
 N'SQL Server Kullanılması', N'İlişkisel veri modeli ve güçlü sorgulama desteği nedeniyle SQL Server tercih edilmiştir.'),

(N'Kullanıcı Şifrelerinin Saklanması', N'Güvenlik',
 N'Kullanıcı parolalarının güvenli biçimde saklanması gerekmektedir.',
 N'Hash Kullanılması', N'Parolalar güvenli parola hash mekanizmasıyla saklanacaktır.'),

(N'Önbellekleme Mekanizması', N'Performans',
 N'Sık erişilen verilerin tekrar tekrar veritabanından alınması performansı düşürmektedir.',
 N'Bellek İçi Önbellekleme', N'Sık kullanılan veriler bellekte tutularak yanıt süreleri azaltılacaktır.'),

(N'MVC Mimarisinin Kullanılması', N'Mimari Tasarım',
 N'Uygulama kodunun bakımının kolay olması ve sorumlulukların ayrılması gerekmektedir.',
 N'ASP.NET Core MVC', N'İş mantığı, veri ve arayüz sorumluluklarını ayırmak için MVC kullanılacaktır.'),

(N'ORM Teknolojisi Seçimi', N'Teknoloji ve Altyapı',
 N'Veritabanı işlemlerinin kolay yönetilmesi ve SQL kodu tekrarının azaltılması gerekmektedir.',
 N'Entity Framework Core', N'Veri erişimi için Entity Framework Core kullanılacaktır.'),

(N'Dosya Depolama Altyapısı', N'Bulut Bilişim',
 N'Yüklenen dosyaların güvenilir ve ölçeklenebilir biçimde saklanması gerekmektedir.',
 N'Bulut Nesne Depolama', N'Dosyalar bulut tabanlı nesne depolama hizmetinde tutulacaktır.'),

(N'Kullanıcı Arayüzü Tasarımı', N'Kullanıcı Arayüzü',
 N'Kullanıcıların işlemleri kolayca gerçekleştirebileceği bir arayüz gerekmektedir.',
 N'Bootstrap Kullanılması', N'Duyarlı ve tutarlı bir arayüz için Bootstrap kullanılacaktır.'),

(N'API Hata Yönetimi', N'Mimari Tasarım',
 N'Uygulamadaki hataların merkezi ve tutarlı biçimde yönetilmesi gerekmektedir.',
 N'Global Exception Middleware', N'Hatalar merkezi middleware üzerinden yakalanacaktır.'),

(N'Veritabanı Sorgu Optimizasyonu', N'Performans',
 N'Veritabanı sorgularının daha hızlı çalışması gerekmektedir.',
 N'İndeks Kullanılması', N'Sık sorgulanan alanlara uygun indeksler eklenecektir.'),

(N'Yetkilendirme Mekanizması', N'Güvenlik',
 N'İşlemlere yalnızca gerekli yetkiye sahip kullanıcıların erişmesi gerekmektedir.',
 N'Role Based Authorization', N'Kullanıcıların rollerine göre erişim izinleri tanımlanacaktır.');


DECLARE @Alternatives TABLE
(
    Title NVARCHAR(200),
    Name NVARCHAR(200),
    Description NVARCHAR(MAX)
);

INSERT INTO @Alternatives VALUES
-- 1. karar: 3 alternatif
(N'İlişkisel Veritabanı Kullanımı', N'MongoDB Kullanılması', N'Belge tabanlı veri saklama yaklaşımı tercih edilebilir.'),
(N'İlişkisel Veritabanı Kullanımı', N'PostgreSQL Kullanılması', N'Açık kaynaklı ilişkisel veritabanı sistemi kullanılabilir.'),
(N'İlişkisel Veritabanı Kullanımı', N'MySQL Kullanılması', N'Hafif ve yaygın kullanılan ilişkisel veritabanı tercih edilebilir.'),

-- 2. karar: 2 alternatif
(N'Kullanıcı Şifrelerinin Saklanması', N'Şifreleme Kullanılması', N'Parolalar geri çözülebilir biçimde şifrelenebilir.'),
(N'Kullanıcı Şifrelerinin Saklanması', N'Düz Metin Saklama', N'Parolalar doğrudan veritabanında tutulabilir.'),

-- 3. karar: 1 alternatif
(N'Önbellekleme Mekanizması', N'Redis Kullanılması', N'Önbellek verileri Redis üzerinde tutulabilir.'),

-- 5. karar: 2 alternatif
(N'ORM Teknolojisi Seçimi', N'Dapper Kullanılması', N'Hafif ve performans odaklı veri erişimi sağlanabilir.'),
(N'ORM Teknolojisi Seçimi', N'ADO.NET Kullanılması', N'Veri erişimi doğrudan SQL komutlarıyla gerçekleştirilebilir.'),

-- 6. karar: 3 alternatif
(N'Dosya Depolama Altyapısı', N'Yerel Sunucu Depolama', N'Dosyalar uygulama sunucusunun diskinde tutulabilir.'),
(N'Dosya Depolama Altyapısı', N'NAS Kullanılması', N'Ağ üzerinden erişilebilen depolama sistemi kullanılabilir.'),
(N'Dosya Depolama Altyapısı', N'Veritabanında Saklama', N'Dosyalar veritabanında ikili veri olarak saklanabilir.'),

-- 8. karar: 1 alternatif
(N'API Hata Yönetimi', N'Controller Bazlı Hata Yönetimi', N'Hatalar her controller içerisinde ayrı ayrı yönetilebilir.'),

-- 9. karar: 2 alternatif
(N'Veritabanı Sorgu Optimizasyonu', N'Sorgu Önbellekleme', N'Tekrarlanan sorgu sonuçları önbellekte tutulabilir.'),
(N'Veritabanı Sorgu Optimizasyonu', N'Sorgu Yapısını İyileştirme', N'Sorgular daha verimli çalışacak şekilde düzenlenebilir.'),

-- 10. karar: 1 alternatif
(N'Yetkilendirme Mekanizması', N'Policy Based Authorization', N'Yetkilendirme kuralları politikalar üzerinden yönetilebilir.');


DECLARE
    @Title NVARCHAR(200),
    @CategoryName NVARCHAR(100),
    @ProblemAndNeed NVARCHAR(MAX),
    @DecisionName NVARCHAR(200),
    @DecisionDescription NVARCHAR(MAX),
    @CategoryId INT,
    @DecisionId INT,
    @SelectedOptionId INT,
    @RecordNo INT = 0,
    @BaseTime DATETIME = GETDATE(),
    @CreatedAt DATETIME,
    @UpdatedAt DATETIME;

DECLARE decision_cursor CURSOR LOCAL FAST_FORWARD FOR
SELECT Title, CategoryName, ProblemAndNeed,
       DecisionName, DecisionDescription
FROM @Seed;

OPEN decision_cursor;

FETCH NEXT FROM decision_cursor INTO
    @Title, @CategoryName, @ProblemAndNeed,
    @DecisionName, @DecisionDescription;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @RecordNo = @RecordNo + 1;

    -- Her kayıt için farklı tarih oluştur.
    SET @CreatedAt = DATEADD(MINUTE, -((11 - @RecordNo) * 9), @BaseTime);
    SET @UpdatedAt = @CreatedAt;

    SET @CategoryId = NULL;

    SELECT @CategoryId = Id
    FROM Categories
    WHERE Name = @CategoryName;

    IF @CategoryId IS NULL
        THROW 50001, 'Kategori bulunamadi.', 1;

    INSERT INTO ArchitectureDecisions
    (
        Title, CategoryId, ProblemAndNeed,
        SelectedDecisionId, CreatedAt, UpdatedAt
    )
    VALUES
    (
        @Title, @CategoryId, @ProblemAndNeed,
        NULL, @CreatedAt, @UpdatedAt
    );

    SET @DecisionId = SCOPE_IDENTITY();

    -- Alınan kararı oluştur
    INSERT INTO DecisionOptions
    (
        ArchitectureDecisionId,
        Name,
        InitialDescription,
        CurrentDescription
    )
    VALUES
    (
        @DecisionId,
        @DecisionName,
        @DecisionDescription,
        @DecisionDescription
    );

    SET @SelectedOptionId = SCOPE_IDENTITY();

    -- Kararın alternatiflerini oluştur
    INSERT INTO DecisionOptions
    (
        ArchitectureDecisionId,
        Name,
        InitialDescription,
        CurrentDescription
    )
    SELECT
        @DecisionId,
        Name,
        Description,
        Description
    FROM @Alternatives
    WHERE Title = @Title;

    -- Alınan kararı ana kayda bağla
    UPDATE ArchitectureDecisions
    SET SelectedDecisionId = @SelectedOptionId
    WHERE Id = @DecisionId;

    FETCH NEXT FROM decision_cursor INTO
        @Title, @CategoryName, @ProblemAndNeed,
        @DecisionName, @DecisionDescription;
END;

CLOSE decision_cursor;
DEALLOCATE decision_cursor;
GO

-- Sonuçları kontrol et
SELECT
    d.Id,
    d.Title,
    c.Name AS Category,
    selected.Name AS SelectedDecision,
    COUNT(options.Id) - 1 AS AlternativeCount,
    d.CreatedAt,
    d.UpdatedAt
FROM ArchitectureDecisions d
INNER JOIN Categories c ON d.CategoryId = c.Id
LEFT JOIN DecisionOptions selected
    ON d.SelectedDecisionId = selected.Id
LEFT JOIN DecisionOptions options
    ON d.Id = options.ArchitectureDecisionId
GROUP BY
    d.Id, d.Title, c.Name, selected.Name,
    d.CreatedAt, d.UpdatedAt
ORDER BY d.Id;
GO

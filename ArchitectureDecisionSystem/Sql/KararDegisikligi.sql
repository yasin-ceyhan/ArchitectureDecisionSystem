
USE ArchitectureDecisionDb;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @Changes TABLE
    (
        Title NVARCHAR(200),
        NewDecisionName NVARCHAR(200),
        NewDescription NVARCHAR(MAX)
    );

    INSERT INTO @Changes (Title, NewDecisionName, NewDescription)
    VALUES
    (
        N'İlişkisel Veritabanı Kullanımı',
        N'PostgreSQL Kullanımı',
        N'Başlangıçta değerlendirilen veritabanı yaklaşımı yerine PostgreSQL tercih edilmiştir. Açık kaynak yapısı ve gelişmiş özellikleri nedeniyle bu karar alınmıştır.'
    ),
    (
        N'Kullanıcı Şifrelerinin Saklanması',
        N'Argon2id ile Şifreleme',
        N'Şifre güvenliğini artırmak amacıyla Argon2id algoritmasının kullanılması kararlaştırılmıştır.'
    ),
    (
        N'Önbellekleme Mekanizması',
        N'Redis Kullanımı',
        N'Performans gereksinimleri doğrultusunda önbellekleme işlemlerinin Redis üzerinden gerçekleştirilmesine karar verilmiştir.'
    ),
    (
        N'MVC Mimarisinin Kullanılması',
        N'Katmanlı Mimariye Geçiş',
        N'Bakım kolaylığı ve sorumlulukların ayrılması amacıyla uygulamanın katmanlı mimari yaklaşımıyla geliştirilmesi kararlaştırılmıştır.'
    ),
    (
        N'ORM Teknolojisi Seçimi',
        N'Entity Framework Core Kullanımı',
        N'Veri erişim işlemlerini kolaylaştırmak ve geliştirme sürecini hızlandırmak amacıyla Entity Framework Core tercih edilmiştir.'
    ),
    (
        N'Dosya Depolama Altyapısı',
        N'Bulut Tabanlı Dosya Depolama',
        N'Dosyaların merkezi ve ölçeklenebilir biçimde saklanması için bulut tabanlı depolama altyapısına geçilmiştir.'
    ),
    (
        N'Kullanıcı Arayüzü Tasarımı',
        N'Bootstrap Kullanımı',
        N'Duyarlı ve farklı ekran boyutlarına uyumlu bir arayüz oluşturmak amacıyla Bootstrap tercih edilmiştir.'
    ),
    (
        N'API Hata Yönetimi',
        N'Merkezi Hata Yönetimi',
        N'API hata yanıtlarının standartlaştırılması ve yönetimin kolaylaştırılması için merkezi hata yönetimi yaklaşımı benimsenmiştir.'
    ),
    (
        N'Veritabanı Sorgu Optimizasyonu',
        N'İndeksleme ve Sorgu Optimizasyonu',
        N'Sorgu performansını artırmak amacıyla uygun indekslerin oluşturulması ve sorguların optimize edilmesi kararlaştırılmıştır.'
    ),
    (
        N'Yetkilendirme Mekanizması',
        N'Rol Tabanlı Yetkilendirme',
        N'Kullanıcı erişimlerinin daha kontrollü yönetilmesi için rol tabanlı yetkilendirme yaklaşımına geçilmiştir.'
    );

    DECLARE
        @Title NVARCHAR(200),
        @NewDecisionName NVARCHAR(200),
        @NewDescription NVARCHAR(MAX),
        @ArchitectureDecisionId INT,
        @PreviousDecisionOptionId INT,
        @NewDecisionOptionId INT,
        @PreviousDescription NVARCHAR(MAX);

    DECLARE change_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT Title, NewDecisionName, NewDescription
        FROM @Changes;

    OPEN change_cursor;

    FETCH NEXT FROM change_cursor
    INTO @Title, @NewDecisionName, @NewDescription;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @ArchitectureDecisionId = NULL;
        SET @PreviousDecisionOptionId = NULL;
        SET @PreviousDescription = NULL;

        SELECT
            @ArchitectureDecisionId = Id,
            @PreviousDecisionOptionId = SelectedDecisionId
        FROM ArchitectureDecisions
        WHERE Title = @Title;

        IF @ArchitectureDecisionId IS NULL
            THROW 50001, 'Karar kaydı bulunamadı. Başlıkları kontrol edin.', 1;

        IF @PreviousDecisionOptionId IS NULL
            THROW 50002, 'Kararın mevcut seçilmiş seçeneği bulunamadı.', 1;

        -- Aynı karar için daha önce değişiklik oluşturulmuş mu?
        IF EXISTS
        (
            SELECT 1
            FROM DecisionHistory
            WHERE ArchitectureDecisionId = @ArchitectureDecisionId
        )
            THROW 50003, 'Bu karar için zaten değişiklik geçmişi bulunuyor.', 1;

        -- Önceki kararın güncel açıklamasını al
        SELECT @PreviousDescription = CurrentDescription
        FROM DecisionOptions
        WHERE Id = @PreviousDecisionOptionId;

        -- Yeni karar seçeneğini oluştur
        INSERT INTO DecisionOptions
        (
            ArchitectureDecisionId,
            Name,
            InitialDescription,
            CurrentDescription
        )
        VALUES
        (
            @ArchitectureDecisionId,
            @NewDecisionName,
            @NewDescription,
            @NewDescription
        );

        SET @NewDecisionOptionId = SCOPE_IDENTITY();

        -- Karar değişiklik geçmişini kaydet
        INSERT INTO DecisionHistory
        (
            ArchitectureDecisionId,
            PreviousDecisionOptionId,
            PreviousDescription,
            NewDecisionOptionId,
            NewDescription,
            ChangedAt
        )
        VALUES
        (
            @ArchitectureDecisionId,
            @PreviousDecisionOptionId,
            @PreviousDescription,
            @NewDecisionOptionId,
            @NewDescription,
            DATEADD(DAY, -7, GETDATE())
        );

        -- Güncel kararı değiştir
        UPDATE ArchitectureDecisions
        SET
            SelectedDecisionId = @NewDecisionOptionId,
            UpdatedAt = DATEADD(DAY, -7, GETDATE())
        WHERE Id = @ArchitectureDecisionId;

        FETCH NEXT FROM change_cursor
        INTO @Title, @NewDecisionName, @NewDescription;
    END;

    CLOSE change_cursor;
    DEALLOCATE change_cursor;

    COMMIT TRANSACTION;

    PRINT N'10 karar için değişiklik geçmişi başarıyla oluşturuldu.';
END TRY
BEGIN CATCH
    IF CURSOR_STATUS('local', 'change_cursor') >= 0
        CLOSE change_cursor;

    IF CURSOR_STATUS('local', 'change_cursor') >= -1
        DEALLOCATE change_cursor;

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

-- Sonuçları kontrol et
SELECT
    AD.Id,
    AD.Title,
    PreviousOption.Name AS PreviousDecision,
    H.PreviousDescription,
    NewOption.Name AS NewDecision,
    H.NewDescription,
    H.ChangedAt
FROM DecisionHistory H
INNER JOIN ArchitectureDecisions AD
    ON AD.Id = H.ArchitectureDecisionId
LEFT JOIN DecisionOptions PreviousOption
    ON PreviousOption.Id = H.PreviousDecisionOptionId
LEFT JOIN DecisionOptions NewOption
    ON NewOption.Id = H.NewDecisionOptionId
ORDER BY AD.Id;
GO

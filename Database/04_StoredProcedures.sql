USE KargoTakipDB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SehirListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT Sehir
    FROM dbo.Subeler
    WHERE AktifMi = 1
    ORDER BY Sehir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SubeListele
    @Sehir NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SubeId, SubeAdi, Sehir
    FROM dbo.Subeler
    WHERE AktifMi = 1
      AND (@Sehir IS NULL OR @Sehir = N'' OR Sehir = @Sehir)
    ORDER BY Sehir, SubeAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DurumListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DurumId, DurumAdi
    FROM dbo.KargoDurumlari
    ORDER BY DurumId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoListele
    @Sehir   NVARCHAR(50)  = NULL,
    @DurumId INT           = NULL,
    @Arama   NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Like NVARCHAR(105) = NULL;
    IF @Arama IS NOT NULL AND LTRIM(RTRIM(@Arama)) <> N''
        SET @Like = N'%' + LTRIM(RTRIM(@Arama)) + N'%';

    SELECT
        k.KargoId,
        k.TakipNo,
        s.Sehir,
        s.SubeId,
        s.SubeAdi,
        d.DurumId,
        d.DurumAdi,
        k.AliciAd,
        k.Ucret,
        k.Desi,
        k.Oncelik,
        k.GuncellemeTarihi
    FROM dbo.Kargolar k
    INNER JOIN dbo.Subeler s ON s.SubeId = k.SubeId
    INNER JOIN dbo.KargoDurumlari d ON d.DurumId = k.DurumId
    WHERE (@Sehir IS NULL OR @Sehir = N'' OR @Sehir = N'Tümü' OR s.Sehir = @Sehir)
      AND (@DurumId IS NULL OR @DurumId = 0 OR k.DurumId = @DurumId)
      AND (@Like IS NULL OR k.TakipNo LIKE @Like OR k.AliciAd LIKE @Like)
    ORDER BY k.GuncellemeTarihi DESC, k.KargoId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoEkle
    @TakipNo NVARCHAR(30),
    @SubeId  INT,
    @DurumId INT,
    @AliciAd NVARCHAR(100),
    @Ucret   DECIMAL(10,2),
    @Desi    DECIMAL(6,2),
    @Oncelik NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        INSERT INTO dbo.Kargolar (TakipNo, SubeId, DurumId, AliciAd, Ucret, Desi, Oncelik, GuncellemeTarihi)
        VALUES (@TakipNo, @SubeId, @DurumId, @AliciAd, @Ucret, @Desi, @Oncelik, SYSDATETIME());

        COMMIT TRAN;
        SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniKargoId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoGuncelle
    @KargoId INT,
    @TakipNo NVARCHAR(30),
    @SubeId  INT,
    @DurumId INT,
    @AliciAd NVARCHAR(100),
    @Ucret   DECIMAL(10,2),
    @Desi    DECIMAL(6,2),
    @Oncelik NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        UPDATE dbo.Kargolar
        SET TakipNo = @TakipNo,
            SubeId = @SubeId,
            DurumId = @DurumId,
            AliciAd = @AliciAd,
            Ucret = @Ucret,
            Desi = @Desi,
            Oncelik = @Oncelik,
            GuncellemeTarihi = SYSDATETIME()
        WHERE KargoId = @KargoId;

        IF @@ROWCOUNT = 0
        BEGIN
            ;THROW 50010, N'Güncellenecek kargo bulunamadı.', 1;
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoSil
    @KargoId INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        DELETE FROM dbo.Kargolar WHERE KargoId = @KargoId;

        IF @@ROWCOUNT = 0
        BEGIN
            ;THROW 50011, N'Silinecek kargo bulunamadı.', 1;
        END

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DashboardOzet
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM dbo.Subeler WHERE AktifMi = 1) AS AktifSubeSayisi,
        (SELECT COUNT(*) FROM dbo.KargoDurumlari) AS DurumSayisi,
        (SELECT COUNT(*) FROM dbo.Kargolar) AS ToplamKargoSayisi,
        (SELECT CAST(ISNULL(SUM(Ucret), 0) AS DECIMAL(18,2)) FROM dbo.Kargolar) AS ToplamCiro,
        (SELECT CAST(AVG(Ucret) AS DECIMAL(10,2)) FROM dbo.Kargolar) AS OrtalamaUcret,
        (SELECT MAX(GuncellemeTarihi) FROM dbo.Kargolar) AS SonGuncelleme;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_LogOzeti
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (10)
        LogId,
        KargoId,
        EskiUcret,
        YeniUcret,
        EskiDurum,
        YeniDurum,
        Islem,
        LogTarihi
    FROM dbo.KargoLog
    ORDER BY LogTarihi DESC, LogId DESC;
END
GO

/* v2.0: Yeni şehir özeti SP'si (view üzerinden) */
CREATE OR ALTER PROCEDURE dbo.sp_SehirRaporu
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Sehir,
        ToplamKargo,
        TeslimEdilen,
        ToplamCiro,
        OrtalamaUcret
    FROM dbo.vw_SehirOzetRaporu
    ORDER BY ToplamCiro DESC, Sehir;
END
GO

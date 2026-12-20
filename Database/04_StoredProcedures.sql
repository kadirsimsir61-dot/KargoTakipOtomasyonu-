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
    @Sehir NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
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
        k.GuncellemeTarihi
    FROM dbo.Kargolar k
    INNER JOIN dbo.Subeler s ON s.SubeId = k.SubeId
    INNER JOIN dbo.KargoDurumlari d ON d.DurumId = k.DurumId
    WHERE (@Sehir IS NULL OR @Sehir = N'' OR s.Sehir = @Sehir)
    ORDER BY k.GuncellemeTarihi DESC, k.KargoId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoEkle
    @TakipNo NVARCHAR(30),
    @SubeId  INT,
    @DurumId INT,
    @AliciAd NVARCHAR(100),
    @Ucret   DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        INSERT INTO dbo.Kargolar (TakipNo, SubeId, DurumId, AliciAd, Ucret, GuncellemeTarihi)
        VALUES (@TakipNo, @SubeId, @DurumId, @AliciAd, @Ucret, SYSDATETIME());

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
    @Ucret   DECIMAL(10,2)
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

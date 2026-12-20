USE KargoTakipDB;
GO

/* Demo: trigger log üretimi için örnek güncelleme ve geçersiz ücret denemesi (yorumlu) */
DECLARE @HedefKargoId INT = (SELECT TOP 1 KargoId FROM dbo.Kargolar ORDER BY KargoId);

IF @HedefKargoId IS NOT NULL
BEGIN
    DECLARE @DurumYolda INT = (SELECT TOP 1 DurumId FROM dbo.KargoDurumlari WHERE DurumAdi = N'Yolda');

    UPDATE dbo.Kargolar
    SET DurumId = @DurumYolda,
        Ucret = Ucret + 10,
        GuncellemeTarihi = SYSDATETIME()
    WHERE KargoId = @HedefKargoId;
END
GO

-- Geçersiz ücret denemesi (trigger THROW 50001 üretir). Demo için yorumu kaldırın:
-- UPDATE dbo.Kargolar SET Ucret = -5 WHERE KargoId = 1;
-- GO

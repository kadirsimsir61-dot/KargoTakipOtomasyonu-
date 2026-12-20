USE KargoTakipDB;
GO

CREATE OR ALTER TRIGGER dbo.trg_Kargolar_Kontrol
ON dbo.Kargolar
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Ucret <= 0)
    BEGIN
        ;THROW 50001, N'Ücret 0 veya negatif olamaz. İşlem geri alındı.', 1;
    END

    /* UPDATE sırasında ücret veya durum değiştiyse logla */
    IF EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO dbo.KargoLog (KargoId, EskiUcret, YeniUcret, EskiDurum, YeniDurum, Islem, LogTarihi)
        SELECT
            i.KargoId,
            d.Ucret,
            i.Ucret,
            dd.DurumAdi,
            di.DurumAdi,
            N'Güncelleme',
            SYSDATETIME()
        FROM inserted i
        INNER JOIN deleted d ON d.KargoId = i.KargoId
        LEFT JOIN dbo.KargoDurumlari dd ON dd.DurumId = d.DurumId
        LEFT JOIN dbo.KargoDurumlari di ON di.DurumId = i.DurumId
        WHERE (ISNULL(d.Ucret, -1) <> ISNULL(i.Ucret, -1))
           OR (ISNULL(d.DurumId, -1) <> ISNULL(i.DurumId, -1));
    END
    ELSE
    BEGIN
        /* INSERT için bilgilendirme logu (demo/sunum için faydalı) */
        INSERT INTO dbo.KargoLog (KargoId, EskiUcret, YeniUcret, EskiDurum, YeniDurum, Islem, LogTarihi)
        SELECT
            i.KargoId,
            NULL,
            i.Ucret,
            NULL,
            di.DurumAdi,
            N'Ekleme',
            SYSDATETIME()
        FROM inserted i
        LEFT JOIN dbo.KargoDurumlari di ON di.DurumId = i.DurumId;
    END
END
GO

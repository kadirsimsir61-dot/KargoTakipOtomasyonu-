USE KargoTakipDB;
GO

/* v2.0: AFTER INSERT, UPDATE, DELETE + Desi kontrolü + Silme logu */
CREATE OR ALTER TRIGGER dbo.trg_Kargolar_Kontrol
ON dbo.Kargolar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Ucret <= 0)
    BEGIN
        ;THROW 50001, N'Ücret 0 veya negatif olamaz. İşlem geri alındı.', 1;
    END

    IF EXISTS (SELECT 1 FROM inserted WHERE Desi <= 0)
    BEGIN
        ;THROW 50002, N'Desi 0 veya negatif olamaz. İşlem geri alındı.', 1;
    END

    /* DELETE: silinen kargonun son durum ve ücretini logla (FK yok, log kalır) */
    IF EXISTS (SELECT 1 FROM deleted) AND NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        INSERT INTO dbo.KargoLog (KargoId, EskiUcret, YeniUcret, EskiDurum, YeniDurum, Islem, LogTarihi)
        SELECT
            d.KargoId,
            d.Ucret,
            NULL,
            dd.DurumAdi,
            NULL,
            N'Silme',
            SYSDATETIME()
        FROM deleted d
        LEFT JOIN dbo.KargoDurumlari dd ON dd.DurumId = d.DurumId;
    END

    /* UPDATE: ücret veya durum değiştiyse logla (v2: Desi/Oncelik değişimi de loglanır) */
    IF EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted)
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
           OR (ISNULL(d.DurumId, -1) <> ISNULL(i.DurumId, -1))
           OR (ISNULL(d.Desi, -1) <> ISNULL(i.Desi, -1))
           OR (ISNULL(d.Oncelik, N'') <> ISNULL(i.Oncelik, N''));
    END

    /* INSERT: bilgilendirme logu */
    IF EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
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

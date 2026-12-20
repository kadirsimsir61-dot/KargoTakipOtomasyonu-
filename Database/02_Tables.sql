USE KargoTakipDB;
GO

IF OBJECT_ID(N'dbo.KargoLog', N'U') IS NOT NULL DROP TABLE dbo.KargoLog;
IF OBJECT_ID(N'dbo.Kargolar', N'U') IS NOT NULL DROP TABLE dbo.Kargolar;
IF OBJECT_ID(N'dbo.KargoDurumlari', N'U') IS NOT NULL DROP TABLE dbo.KargoDurumlari;
IF OBJECT_ID(N'dbo.Subeler', N'U') IS NOT NULL DROP TABLE dbo.Subeler;
GO

CREATE TABLE dbo.Subeler
(
    SubeId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subeler PRIMARY KEY,
    SubeAdi  NVARCHAR(100)     NOT NULL,
    Sehir    NVARCHAR(50)      NOT NULL,
    AktifMi  BIT               NOT NULL CONSTRAINT DF_Subeler_AktifMi DEFAULT (1),
    CONSTRAINT UQ_Subeler_SubeAdi_Sehir UNIQUE (SubeAdi, Sehir)
);
GO

CREATE TABLE dbo.KargoDurumlari
(
    DurumId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KargoDurumlari PRIMARY KEY,
    DurumAdi NVARCHAR(50)      NOT NULL CONSTRAINT UQ_KargoDurumlari_DurumAdi UNIQUE
);
GO

CREATE TABLE dbo.Kargolar
(
    KargoId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kargolar PRIMARY KEY,
    TakipNo        NVARCHAR(30)      NOT NULL CONSTRAINT UQ_Kargolar_TakipNo UNIQUE,
    SubeId         INT               NOT NULL,
    DurumId        INT               NOT NULL,
    AliciAd        NVARCHAR(100)     NOT NULL,
    Ucret          DECIMAL(10,2)     NOT NULL,
    GuncellemeTarihi DATETIME2(0)    NOT NULL CONSTRAINT DF_Kargolar_GuncellemeTarihi DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Kargolar_Subeler FOREIGN KEY (SubeId) REFERENCES dbo.Subeler(SubeId),
    CONSTRAINT FK_Kargolar_Durumlar FOREIGN KEY (DurumId) REFERENCES dbo.KargoDurumlari(DurumId),
    CONSTRAINT CK_Kargolar_Ucret CHECK (Ucret > 0)
);
GO

CREATE TABLE dbo.KargoLog
(
    LogId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KargoLog PRIMARY KEY,
    KargoId    INT               NOT NULL,
    EskiUcret  DECIMAL(10,2)     NULL,
    YeniUcret  DECIMAL(10,2)     NULL,
    EskiDurum  NVARCHAR(50)      NULL,
    YeniDurum  NVARCHAR(50)      NULL,
    Islem      NVARCHAR(30)      NOT NULL,
    LogTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_KargoLog_LogTarihi DEFAULT (SYSDATETIME())
);
GO

CREATE INDEX IX_Kargolar_SubeId ON dbo.Kargolar(SubeId);
CREATE INDEX IX_Kargolar_DurumId ON dbo.Kargolar(DurumId);
CREATE INDEX IX_Kargolar_GuncellemeTarihi ON dbo.Kargolar(GuncellemeTarihi DESC);
CREATE INDEX IX_Subeler_Sehir ON dbo.Subeler(Sehir);
CREATE INDEX IX_KargoLog_KargoId_LogTarihi ON dbo.KargoLog(KargoId, LogTarihi DESC);
GO

IF OBJECT_ID(N'dbo.ExpeditionSave', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExpeditionSave
    (
        SaveId int IDENTITY(1,1) PRIMARY KEY,
        ExplorerName nvarchar(80) NOT NULL,
        Energy int NOT NULL,
        Inventory nvarchar(1000) NOT NULL,
        SavedAt datetime2 NOT NULL CONSTRAINT DF_ExpeditionSave_SavedAt DEFAULT SYSUTCDATETIME()
    );
END;


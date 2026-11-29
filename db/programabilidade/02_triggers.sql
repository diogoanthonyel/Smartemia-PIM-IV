IF OBJECT_ID('dbo.AssinaturasHistorico', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AssinaturasHistorico (
        Id             bigint IDENTITY(1,1) PRIMARY KEY,
        AssinaturaId   int           NOT NULL,
        StatusAnterior int           NOT NULL,
        StatusNovo     int           NOT NULL,
        Motivo         nvarchar(300) NULL,
        AlteradoEm     datetime2     NOT NULL DEFAULT SYSDATETIME()
    );
    CREATE INDEX IX_AssinaturasHistorico_Assinatura
        ON dbo.AssinaturasHistorico (AssinaturaId, AlteradoEm);
END
GO

CREATE OR ALTER TRIGGER dbo.TR_Mensalidade_DesbloqueioAutomatico
ON dbo.Mensalidades
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Status) RETURN;

    UPDATE a
       SET a.Status = 1,
           a.BloqueadaEm = NULL,
           a.MotivoBloqueio = NULL
    FROM dbo.Assinaturas a
    INNER JOIN inserted i ON i.AssinaturaId = a.Id
    INNER JOIN deleted  d ON d.Id = i.Id
    WHERE i.Status = 2
      AND d.Status <> 2
      AND a.Status IN (2, 4)
      AND NOT EXISTS (
            SELECT 1
            FROM dbo.Mensalidades m
            WHERE m.AssinaturaId = a.Id
              AND m.Status IN (1, 3));
END
GO

CREATE OR ALTER TRIGGER dbo.TR_Assinatura_Auditoria
ON dbo.Assinaturas
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Status) RETURN;

    INSERT INTO dbo.AssinaturasHistorico (AssinaturaId, StatusAnterior, StatusNovo, Motivo)
    SELECT d.Id, d.Status, i.Status, i.MotivoBloqueio
    FROM inserted i
    INNER JOIN deleted d ON d.Id = i.Id
    WHERE i.Status <> d.Status;
END
GO

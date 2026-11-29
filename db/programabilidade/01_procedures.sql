CREATE OR ALTER PROCEDURE dbo.sp_GerarMensalidades
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Hoje date = CAST(GETDATE() AS date);
    DECLARE @Competencia date = DATEFROMPARTS(YEAR(@Hoje), MONTH(@Hoje), 1);
    DECLARE @UltimoDiaDoMes int = DAY(EOMONTH(@Hoje));

    INSERT INTO dbo.Mensalidades (AssinaturaId, Competencia, Vencimento, Valor, Status, PagaEm, FormaPagamento)
    SELECT
        a.Id,
        @Competencia,
        DATEADD(DAY,
            CASE WHEN DAY(a.InicioEm) > @UltimoDiaDoMes
                 THEN @UltimoDiaDoMes ELSE DAY(a.InicioEm) END - 1,
            @Competencia),
        p.PrecoMensal,
        1,
        NULL,
        NULL
    FROM dbo.Assinaturas a
    INNER JOIN dbo.Planos p ON p.Id = a.PlanoId
    WHERE a.Status = 1
      AND NOT EXISTS (
            SELECT 1
            FROM dbo.Mensalidades m
            WHERE m.AssinaturaId = a.Id
              AND m.Competencia = @Competencia);

    SELECT @@ROWCOUNT AS MensalidadesGeradas;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_BloquearInadimplentes
    @DiasTolerancia int = 5
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Hoje date = CAST(GETDATE() AS date);
    DECLARE @LimiteTolerancia date = DATEADD(DAY, -@DiasTolerancia, @Hoje);

    UPDATE dbo.Mensalidades
       SET Status = 3
     WHERE Status = 1
       AND Vencimento < @Hoje;

    UPDATE a
       SET a.Status = 2,
           a.BloqueadaEm = GETDATE(),
           a.MotivoBloqueio = CONCAT('Mensalidade vencida ha mais de ', @DiasTolerancia,
                                     ' dias (bloqueio automatico)')
    FROM dbo.Assinaturas a
    WHERE a.Status = 1
      AND EXISTS (
            SELECT 1
            FROM dbo.Mensalidades m
            WHERE m.AssinaturaId = a.Id
              AND m.Status IN (1, 3)
              AND m.Vencimento < @LimiteTolerancia);

    SELECT @@ROWCOUNT AS AssinaturasBloqueadas;
END
GO

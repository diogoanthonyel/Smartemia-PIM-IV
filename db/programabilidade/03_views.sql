CREATE OR ALTER VIEW dbo.vw_PresentesAgora
AS
SELECT al.AcademiaId, al.Id AS AlunoId, al.Nome, ult.DataHora AS EntradaEm
FROM dbo.Alunos al
CROSS APPLY (
    SELECT TOP 1 r.Sentido, r.DataHora
    FROM dbo.RegistrosAcesso r
    WHERE r.AlunoId = al.Id
      AND r.Resultado = 1
      AND r.DataHora >= DATEADD(HOUR, -16, GETDATE())
    ORDER BY r.DataHora DESC
) ult
WHERE ult.Sentido = 1;
GO

CREATE OR ALTER VIEW dbo.vw_FluxoDiario
AS
SELECT
    r.AcademiaId,
    CAST(r.DataHora AS date) AS Dia,
    SUM(CASE WHEN r.Resultado = 1 AND r.Sentido = 1 THEN 1 ELSE 0 END) AS Entradas,
    SUM(CASE WHEN r.Resultado = 1 AND r.Sentido = 2 THEN 1 ELSE 0 END) AS Saidas,
    SUM(CASE WHEN r.Resultado = 2 THEN 1 ELSE 0 END) AS AcessosNegados
FROM dbo.RegistrosAcesso r
GROUP BY r.AcademiaId, CAST(r.DataHora AS date);
GO

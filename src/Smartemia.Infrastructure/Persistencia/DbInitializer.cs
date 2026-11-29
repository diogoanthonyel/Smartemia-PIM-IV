using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Smartemia.Application.Comum;
using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;

namespace Smartemia.Infrastructure.Persistencia;

public static class DbInitializer
{
    public static async Task InicializarAsync(
        SmartemiaDbContext db, IHashSenha hash, ILogger logger, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);
        await ExecutarScriptsAsync(db, logger, ct);
        await SemearAsync(db, hash, logger, ct);
    }

    private static async Task ExecutarScriptsAsync(SmartemiaDbContext db, ILogger logger, CancellationToken ct)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var scripts = assembly.GetManifestResourceNames()
            .Where(n => n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n)
            .ToList();

        foreach (var nome in scripts)
        {
            await using var stream = assembly.GetManifestResourceStream(nome)!;
            using var reader = new StreamReader(stream);
            var conteudo = await reader.ReadToEndAsync(ct);

            var lotes = conteudo.Split(["\r\nGO", "\nGO"], StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => l.Length > 0);

            foreach (var lote in lotes)
                await db.Database.ExecuteSqlRawAsync(lote, ct);

            logger.LogInformation("Script de banco aplicado: {Script}", nome);
        }
    }

    private static async Task SemearAsync(SmartemiaDbContext db, IHashSenha hash, ILogger logger, CancellationToken ct)
    {
        if (!await db.Usuarios.AnyAsync(u => u.Perfil == PerfilUsuario.Administrador, ct))
        {
            db.Usuarios.Add(new Usuario
            {
                Nome = "Administrador Smartemia",
                Email = "admin@smartemia.com.br",
                SenhaHash = hash.Gerar("Admin@123"),
                Perfil = PerfilUsuario.Administrador,
                CriadoEm = DateTime.Now
            });
            logger.LogInformation("Usuário administrador criado (admin@smartemia.com.br).");
        }

        if (!await db.Academias.AnyAsync(ct))
        {
            var pulso = new Academia
            {
                Nome = "Academia Pulso",
                Cnpj = "12345678000190",
                Cep = "16010000",
                Logradouro = "Rua Marechal Deodoro, 950",
                Bairro = "Centro",
                Cidade = "Araçatuba",
                Uf = "SP",
                EmailContato = "contato@academiapulso.com.br",
                Telefone = "(18) 3600-0000",
                CriadaEm = DateTime.Now
            };
            pulso.Aprovar(DateTime.Now);

            pulso.Usuarios.Add(new Usuario
            {
                Nome = "Gestor da Pulso",
                Email = "gestor@academiapulso.com.br",
                SenhaHash = hash.Gerar("Gestor@123"),
                Perfil = PerfilUsuario.Gestor,
                CriadoEm = DateTime.Now
            });

            pulso.Catracas.AddRange(
            [
                new Catraca { Codigo = "CAT-001-01", Descricao = "Catraca principal — recepção", ChaveApi = "dev-chave-catraca-01" },
                new Catraca { Codigo = "CAT-001-02", Descricao = "Catraca anexo — musculação", ChaveApi = "dev-chave-catraca-02" },
            ]);

            pulso.Planos.AddRange(
            [
                new Plano
                {
                    Nome = "Essencial",
                    Descricao = "1 treino por semana. Para começar a criar o hábito.",
                    PrecoMensal = 59.90m,
                    AcessosPorSemana = 1
                },
                new Plano
                {
                    Nome = "Equilíbrio",
                    Descricao = "2 treinos por semana. Constância sem pesar no bolso.",
                    PrecoMensal = 79.90m,
                    AcessosPorSemana = 2
                },
                new Plano
                {
                    Nome = "Livre",
                    Descricao = "Treine todos os dias, quantas vezes quiser, e traga um amigo.",
                    PrecoMensal = 109.90m,
                    AcessosPorSemana = null,
                    PermiteAmigoTreino = true
                },
            ]);

            db.Academias.Add(pulso);
            logger.LogInformation("Academia Pulso criada e aprovada (gestor@academiapulso.com.br).");
        }

        await db.SaveChangesAsync(ct);
    }
}

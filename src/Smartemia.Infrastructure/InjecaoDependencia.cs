using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Smartemia.Application.Comum;
using Smartemia.Application.Servicos;
using Smartemia.Infrastructure.Persistencia;
using Smartemia.Infrastructure.Servicos;

namespace Smartemia.Infrastructure;

public static class InjecaoDependencia
{
    public static IServiceCollection AddSmartemia(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SmartemiaDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Smartemia")));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<SmartemiaDbContext>());
        services.AddScoped<IProceduresBanco, ProceduresBanco>();
        services.AddSingleton<IHashSenha, HashSenhaBCrypt>();
        services.AddSingleton<IDataHora, DataHoraSistema>();

        services.AddScoped<AcademiaService>();
        services.AddScoped<FaturaService>();
        services.AddScoped<FuncionarioService>();
        services.AddScoped<AcessoService>();
        services.AddScoped<AuthService>();
        services.AddScoped<AlunoService>();
        services.AddScoped<AssinaturaService>();
        services.AddScoped<PagamentoService>();
        services.AddScoped<DashboardService>();

        return services;
    }
}

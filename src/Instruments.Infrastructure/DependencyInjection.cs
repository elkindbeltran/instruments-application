using Instruments.Application.Abstractions;
using Instruments.Infrastructure.Parsing;
using Instruments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Instruments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("InstrumentsDatabase")
            ?? throw new InvalidOperationException("No se configuró ConnectionStrings:InstrumentsDatabase.");

        services.AddDbContext<InstrumentsDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IInstrumentImportRepository, InstrumentImportRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IInstrumentFileParser, InstrumentFileParser>();
        return services;
    }
}

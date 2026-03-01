using Microsoft.Extensions.DependencyInjection;
using TaxCalculator.Service.Implementations;
using TaxCalculator.Service.Interfaces;
using TaxCalculator.Service.TaxCalculators;

namespace TaxCalculator.Service;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTaxServices(this IServiceCollection services)
    {
        // Typed calculators (stateless — singleton is safe)
        services.AddSingleton<FixedTaxCalculator>();
        services.AddSingleton<FlatRateTaxCalculator>();
        services.AddSingleton<ProgressiveTaxCalculator>();

        // Typed tax services — each owns its DB scope (scoped matches DbContext lifetime)
        services.AddScoped<IFixedTaxService, FixedTaxService>();
        services.AddScoped<IFlatRateTaxService, FlatRateTaxService>();
        services.AddScoped<IProgressiveTaxService, ProgressiveTaxService>();

        // Orchestrators
        services.AddScoped<ITaxConfigurationService, TaxConfigurationService>();
        services.AddScoped<ITaxCalculationService, TaxCalculationService>();

        return services;
    }
}

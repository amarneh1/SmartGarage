using Asp.Versioning;
using Asp.Versioning.Builder;

namespace SmartGarage.Api.Endpoints;

public static class EndpointExtensions
{
    public static void MapSmartGarageEndpoints(this WebApplication app)
    {
        ApiVersionSet apiVersionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1.0))
            .ReportApiVersions()
            .Build();

        // Versioned endpoints
        app.MapCustomerEndpoints(apiVersionSet);
        app.MapWorkOrdersEndpoints(apiVersionSet);
        app.MapRepairTaskEndpoints(apiVersionSet);
        app.MapLaborEndpoints(apiVersionSet);
        app.MapBillingEndpoints(apiVersionSet);
        app.MapDashboardEndpoints(apiVersionSet);
        app.MapTokenEndpoints(apiVersionSet);

        // Non-versioned endpoints
        app.MapSettingsEndpoints();
    }
}
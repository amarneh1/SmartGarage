
using SmartGarage.Api.Components;
using SmartGarage.Infrastructure.Data;
using SmartGarage.Infrastructure.RealTime;
using QuestPDF.Infrastructure;

using Scalar.AspNetCore;

using Serilog;
using SmartGarage.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig.ReadFrom.Configuration(context.Configuration));

QuestPDF.Settings.License = LicenseType.Community;
var app = builder.Build();

//Test Logger For Aspire
app.Logger.LogInformation("SmartGarage API started");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "SmartGarage API V1");

        options.EnableDeepLinking();
        options.DisplayRequestDuration();
        options.EnableFilter();
    });

    app.MapScalarApiReference();

    await app.InitialiseDatabaseAsync();

    app.UseWebAssemblyDebugging();
}
else
{
    app.UseHsts();
}

app.UseCoreMiddlewares(builder.Configuration);

app.MapControllers();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>().AllowAnonymous()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(SmartGarage.Client._Imports).Assembly);

app.MapHub<WorkOrderHub>("/hubs/workorders");

app.MapDefaultEndpoints();

//Active Minimal Api EndPoints
//app.MapSmartGarageEndpoints();

app.Run();
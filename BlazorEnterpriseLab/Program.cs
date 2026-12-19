using BlazorEnterpriseLab.Components;
using BlazorEnterpriseLab.Data;
using BlazorEnterpriseLab.Features.Patients;
using BlazorEnterpriseLab.Infrastructure;
using BootstrapBlazor.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Framework services: Razor Components + interactive server rendering.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddBootstrapBlazor();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.Configure<DemoOptions>(builder.Configuration.GetSection(DemoOptions.SectionName));

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Host=localhost;Port=5432;Database=blazor_lab;Username=postgres;Password=postgres";
builder.Services.AddDbContext<LabDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<TimeProvider>(_ => TimeProvider.System);
builder.Services.AddMemoryCache();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Demo convenience only. Production systems should use reviewed EF Core migrations.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<LabDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapHealthChecks("/health");
app.MapPatientEndpoints();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

public partial class Program { }

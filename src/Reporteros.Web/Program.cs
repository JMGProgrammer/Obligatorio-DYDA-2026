using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Reporteros.Web.Components;
using Reporteros.Web.Services;
using Reporteros.Web.Services.ApiClients;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<TokenStorage>();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<SesionStorage>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<SeoService>();

var apiBaseUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("La configuración Api:BaseUrl es obligatoria.");

builder.Services.AddHttpClient<ReporterosApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

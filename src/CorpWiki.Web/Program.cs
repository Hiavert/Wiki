using CorpWiki.Application.Interfaces;
using CorpWiki.Application.Services;
using CorpWiki.Infrastructure.MockData;
using CorpWiki.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Datos (Mock Data sustituible por implementación real sin tocar la UI).
builder.Services.AddSingleton<IWikiDataService, MockWikiDataService>();

// SearchService: Scoped = una instancia por circuito de Blazor Server
// (equivalente a "por sesión de usuario"), así el historial de búsqueda
// es personal y no se comparte entre usuarios.
builder.Services.AddScoped<SearchService>();

// Estado de UI compartido.
builder.Services.AddScoped<CorpWiki.Web.State.UiStateService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

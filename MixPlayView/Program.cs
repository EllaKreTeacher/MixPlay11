using MixPlayView.Components;
using MixPlayView.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// The View never talks to MySQL — only to the API. Its address is in appsettings.json.
string? apiBaseUrl = builder.Configuration["ApiBaseUrl"];
if (apiBaseUrl == null)
{
    throw new InvalidOperationException("ApiBaseUrl not found in appsettings.json");
}
// AddScoped with a lambda: the one place where the framework needs it (like in Guy's project)
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
builder.Services.AddScoped<UserSession>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

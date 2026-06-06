using BlazorApp.Components;
using BlazorApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Typed HTTP client – all API calls go through StudentApiClient
builder.Services.AddHttpClient<StudentApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5169");
});

// Scoped = one instance per circuit (never Singleton in Blazor Server!)
builder.Services.AddScoped<ObservedStudentsState>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

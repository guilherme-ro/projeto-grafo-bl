using projeto_grafos_bl.Components;
using projeto_grafos_bl.Services;

var builder = WebApplication.CreateBuilder(args);

// Adiciona suporte a componentes Razor com interatividade no servidor (SignalR)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Registra o grafo em memória como Singleton
builder.Services.AddSingleton<NetworkGraphService>();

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
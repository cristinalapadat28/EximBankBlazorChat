using EximBankBlazorChat.Client.Pages;
using EximBankBlazorChat.Components;

var builder = WebApplication.CreateBuilder(args);

// ✅ Adaugă un HttpClient cu adresa de bază a serverului
builder.Services.AddHttpClient("ServerAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7272/"); // <-- adresa ta locală (verifică portul)
});

// ✅ Face HttpClient-ul disponibil prin @inject HttpClient Http
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("ServerAPI"));

// ✅ Activează controller-ele API
builder.Services.AddControllers();

// ✅ Activează componentele Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

// ✅ Configurează pipeline-ul HTTP
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// ✅ Mapează rutele controllerelor API (inclusiv /api/chat)
app.MapControllers();

// ✅ Mapează componentele Blazor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(EximBankBlazorChat.Client._Imports).Assembly);

app.Run();

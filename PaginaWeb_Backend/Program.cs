using PaginaWeb_Backend.Components;
using System;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddScoped(sp =>
{
    var handler = new HttpClientHandler();

    // SOLO PARA DESARROLLO - NO USAR EN PRODUCCIÓN
    handler.ServerCertificateCustomValidationCallback =
        (HttpRequestMessage message, X509Certificate2? certificate,
         X509Chain? chain, SslPolicyErrors sslErrors) =>
        {
            return true; // Aceptar todos los certificados
        };
    return new HttpClient(handler)
    {

        BaseAddress = new Uri("http://localhost:5110/") // La URL donde corre tu API
    };
}
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

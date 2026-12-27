using System.Net.Http.Headers;


var builder = WebApplication.CreateBuilder(args);


// Serviços Razor Pages

builder.Services.AddRazorPages();


// Obter a chave de acesso

var apiKey = builder.Configuration[
    "RestCountries:ApiKey"];


if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException(
        "A chave da REST Countries não está configurada.");
}


// Configurar o HttpClient

builder.Services.AddHttpClient("RestCountries", client =>

{
    client.BaseAddress = new Uri(
        "https://api.restcountries.com/");
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue(
            "Bearer", apiKey);
});


var app = builder.Build();

// Configuração da aplicação

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
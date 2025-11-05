var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var baseUrl = builder.Configuration["GeminiApi:BaseUrl"] ?? "http://geminiserver:8090";

builder.Services.AddHttpClient("GeminiApi", c =>
{
    c.BaseAddress = new Uri(baseUrl);
    c.DefaultRequestHeaders.Accept.ParseAdd("application/json");
});

var app = builder.Build();

app.UseRouting();
app.MapRazorPages();
app.Run();

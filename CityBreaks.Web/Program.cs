using CityBreaks.Web.Data;
using CityBreaks.Web.Services;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages()
    .AddMvcOptions(options =>
    {
        var mensagens = options.ModelBindingMessageProvider;
        mensagens.SetValueMustBeANumberAccessor(campo => $"O campo {campo} deve ser um número.");
        mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
        mensagens.SetValueMustNotBeNullAccessor(campo => $"O campo {campo} é obrigatório.");
    });

builder.Services.AddDbContext<CityBreaksContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CityBreaksContext")));

builder.Services.AddScoped<ICityService, CityService>();

builder.Services.AddScoped<IPropertyService, PropertyService>();

var culturaBrasil = new CultureInfo("pt-BR");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(culturaBrasil);
    options.SupportedCultures = new[] { culturaBrasil };
    options.SupportedUICultures = new[] { culturaBrasil };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRequestLocalization();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

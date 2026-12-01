using academicoAula.Validators;
using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Repositories;
using Aplicação_SOLID.Services;
using Aplicação_SOLID.Validators;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllersWithViews()
    .AddControllersAsServices();

builder.Services.AddSingleton<
    IValidateOptions<ArmazenamentoJsonOptions>,
    ArmazenamentoJsonOptionsValidator>();

builder.Services
    .AddOptions<ArmazenamentoJsonOptions>()
    .Bind(builder.Configuration.GetSection("ArmazenamentoJson"))
    .ValidateOnStart();

builder.Services.AddSingleton(
    serviceProvider => new RepositorioJson<Instituicao>(
        serviceProvider.GetRequiredService<
            IOptions<ArmazenamentoJsonOptions>>(),
        serviceProvider.GetRequiredService<IHostEnvironment>(),
        serviceProvider.GetRequiredService<
            ILogger<RepositorioJson<Instituicao>>>(),
        "instituicoes.json",
        instituicao => instituicao.InstituicaoID));

builder.Services.AddSingleton<IRepositorio<Instituicao>>(
    serviceProvider =>
        serviceProvider.GetRequiredService<
            RepositorioJson<Instituicao>>());

builder.Services.AddSingleton<ILeituraRepository<Instituicao>>(
    serviceProvider =>
        serviceProvider.GetRequiredService<
            RepositorioJson<Instituicao>>());

builder.Services.AddSingleton(
    serviceProvider => new RepositorioJson<Departamento>(
        serviceProvider.GetRequiredService<
            IOptions<ArmazenamentoJsonOptions>>(),
        serviceProvider.GetRequiredService<IHostEnvironment>(),
        serviceProvider.GetRequiredService<
            ILogger<RepositorioJson<Departamento>>>(),
        "departamentos.json",
        departamento => departamento.DepartamentoID));

builder.Services.AddSingleton<IRepositorio<Departamento>>(
    serviceProvider =>
        serviceProvider.GetRequiredService<
            RepositorioJson<Departamento>>());

builder.Services.AddSingleton<ILeituraRepository<Departamento>>(
    serviceProvider =>
        serviceProvider.GetRequiredService<
            RepositorioJson<Departamento>>());

builder.Services.AddScoped<
    IInstituicaoConsultaService,
    InstituicaoConsultaService>();

builder.Services.AddScoped<
    IDepartamentoConsultaService,
    DepartamentoConsultaService>();

builder.Services.AddScoped<
    IInstituicaoComandoService,
    InstituicaoComandoService>();

builder.Services.AddScoped<
    IDepartamentoComandoService,
    DepartamentoComandoService>();

builder.Services.AddScoped<
    IValidadorAsync<Instituicao>,
    ValidadorAsync<Instituicao>>();

builder.Services.AddScoped<
    IValidadorAsync<Departamento>,
    ValidadorAsync<Departamento>>();

builder.Services.AddScoped<
    IRegraValidacaoAsync<Instituicao>,
    NomeObrigatorioInstituicaoRule>();

builder.Services.AddScoped<
    IRegraValidacaoAsync<Instituicao>,
    EnderecoObrigatorioRule>();

builder.Services.AddScoped<
    IRegraValidacaoAsync<Instituicao>,
    NomeDuplicadoInstituicaoRule>();

builder.Services.AddScoped<
    IRegraValidacaoAsync<Departamento>,
    NomeObrigatorioDepartamentoRule>();

builder.Services.AddScoped<
    IRegraValidacaoAsync<Departamento>,
    NomeDuplicadoDepartamentoRule>();

builder.Services.AddScoped<IGeradorDeId<Instituicao>>(
    _ => new GeradorDeId<Instituicao>(
        instituicao => instituicao.InstituicaoID));

builder.Services.AddScoped<IGeradorDeId<Departamento>>(
    _ => new GeradorDeId<Departamento>(
        departamento => departamento.DepartamentoID));


builder.Services.AddScoped<
    IRegraValidacaoAsync<Instituicao>,
    NomeMaximoInstituicaoRule>();

builder.Services.AddScoped<
    IRegraValidacaoAsync<Departamento>,
    NomeMaximoDepartamentoRule>();

builder.Services.AddScoped<
    IInstituicaoViewModelMapper,
    InstituicaoViewModelMapper>();

builder.Services.AddScoped<
    IDepartamentoViewModelMapper,
    DepartamentoViewModelMapper>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program
{
}
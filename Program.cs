using System.Net;
using LightAndVibe.ApiGateway.DAL;
using LightAndVibe.ApiGateway.Services;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Serviços
// ---------------------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexão Supabase (singleton: reaproveita o client inicializado)
builder.Services.AddSingleton<SupabaseClient>();

// Criptografia (AES-256-GCM) e serviços de integração/auditoria
builder.Services.AddSingleton<CryptoService>();
builder.Services.AddScoped<IntegracaoSupabaseService>();
builder.Services.AddScoped<ControleIntegracaoService>();

// Confiar nos headers de proxy (EasyPanel) para obter o IP real do chamador.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Em produção o gateway roda atrás do proxy do EasyPanel; limpamos as listas
    // conhecidas para aceitar o X-Forwarded-For repassado pelo proxy interno.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// Pipeline
// ---------------------------------------------------------------------------
app.UseForwardedHeaders();

if (app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

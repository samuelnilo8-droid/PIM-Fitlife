using System.Text;
using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Banco de dados (string de conexão vem do appsettings.json)
builder.Services.AddDbContext<GymHubContext>(opcoes =>
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("GymHub")));

// Serviços da aplicação
builder.Services.AddScoped<IAlunoService, AlunoService>();
builder.Services.AddScoped<IPlanoService, PlanoService>();
builder.Services.AddScoped<IMatriculaService, MatriculaService>();
builder.Services.AddScoped<IPagamentoService, PagamentoService>();
builder.Services.AddScoped<IFrequenciaService, FrequenciaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();

builder.Services.AddScoped<IAlunoAreaService, AlunoAreaService>();
builder.Services.AddScoped<IAcessoAlunoService, AcessoAlunoService>();

// CORS: só libera as origens listadas em Cors:Origins (vazio = nenhuma).
// O front web é servido pela própria API (mesma origem) e o app mobile nativo não usa CORS.
var origens = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();
if (origens.Length > 0)
{
    builder.Services.AddCors(o => o.AddPolicy("front", p =>
        p.WithOrigins(origens).AllowAnyHeader().AllowAnyMethod()));
}

// Autenticação JWT. A chave NÃO fica no código: vem do appsettings.Development.json (só em
// desenvolvimento) ou de variável de ambiente (Jwt__Key) em produção.
var jwt = builder.Configuration.GetSection("Jwt");
var chaveJwt = jwt["Key"];
if (string.IsNullOrWhiteSpace(chaveJwt) || chaveJwt.Length < 32)
    throw new InvalidOperationException(
        "Configure Jwt:Key com pelo menos 32 caracteres (appsettings.Development.json ou variável de ambiente Jwt__Key).");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveJwt)),
            RoleClaimType = "role",
            NameClaimType = "email"
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcoes =>
{
    // botão "Authorize" no Swagger, para testar as rotas protegidas
    opcoes.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole aqui o token recebido no login (somente o token, sem a palavra Bearer).",
    });
    opcoes.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = new List<string>(),
    });
});

var app = builder.Build();

// Tratamento central de erros: dado inválido -> 400, regra de negócio / duplicidade -> 409
app.Use(async (contexto, proximo) =>
{
    try
    {
        await proximo();
    }
    catch (ArgumentException ex)
    {
        contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
        await contexto.Response.WriteAsJsonAsync(new { erro = ex.Message });
    }
    catch (RegraNegocioException ex)
    {
        contexto.Response.StatusCode = StatusCodes.Status409Conflict;
        await contexto.Response.WriteAsJsonAsync(new { erro = ex.Message });
    }
    catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
    {
        // violação de UNIQUE no banco (ex.: duas requisições com o mesmo CPF ao mesmo tempo)
        contexto.Response.StatusCode = StatusCodes.Status409Conflict;
        await contexto.Response.WriteAsJsonAsync(new { erro = "Registro duplicado (CPF, e-mail ou nome já cadastrado)." });
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Só em desenvolvimento: troca o marcador "HASH_TEMPORARIO" do script SQL
    // por um hash BCrypt real. Senha de teste dos usuários: Fitlife@123
    using var escopo = app.Services.CreateScope();
    var db = escopo.ServiceProvider.GetRequiredService<GymHubContext>();
    var pendentes = await db.Usuarios.Where(u => u.SenhaHash == "HASH_TEMPORARIO").ToListAsync();
    foreach (var usuario in pendentes)
        usuario.DefinirSenhaHash(BCrypt.Net.BCrypt.HashPassword("Fitlife@123"));
    if (pendentes.Count > 0)
        await db.SaveChangesAsync();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

if (origens.Length > 0)
    app.UseCors("front");

app.UseAuthentication();   // lê o token: quem é você?
app.UseAuthorization();    // confere o perfil: você pode fazer isso?

app.MapControllers();

app.Run();

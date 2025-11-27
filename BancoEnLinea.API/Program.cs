using BancoEnLinea.BW.CU;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Acciones;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// CORS para Ionic
var corsPolicyName = "AllowIonic";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName,
        policy =>
        {
            policy
                .WithOrigins("http://localhost:8100")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// =====================================
//  Servicios base
// =====================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddScoped<ITransferenciaDA, TransferenciaDA>();
builder.Services.AddScoped<ITransferenciaBW, TransferenciaBW>();

builder.Services.AddScoped<IProveedorDA, ProveedorDA>();
builder.Services.AddScoped<IPagoServicioDA, PagoServicioDA>();
builder.Services.AddScoped<IPagoServicioBW, PagoServicioBW>();


// =====================================
//  Swagger + JWT (para botón Authorize)
// =====================================
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BancoEnLinea.API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese: Bearer {su token JWT}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// =====================================
//  DbContext  (cadena: "DefaultConnection")
// =====================================
builder.Services.AddDbContext<BancoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =====================================
//  Inyecciones de dependencias (DA + BW)
// =====================================

// Capa DA
builder.Services.AddScoped<IUsuarioDA, UsuarioDA>();
builder.Services.AddScoped<IClienteDA, ClienteDA>();
builder.Services.AddScoped<ICuentaDA, CuentaDA>();
builder.Services.AddScoped<ITerceroDA, TerceroDA>();

// Capa BW
builder.Services.AddScoped<IUsuarioBW, GestionUsuarioBW>();
builder.Services.AddScoped<IClienteBW, GestionClienteBW>();
builder.Services.AddScoped<ICuentaBW, GestionCuentaBW>();
builder.Services.AddScoped<ITerceroBW, GestionTerceroBW>();

// =====================================
//  JWT
// =====================================
var claveJwt = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(claveJwt) || claveJwt.Length < 32)
{
    throw new Exception("La llave Jwt:Key no está configurada o es muy corta. Debe tener al menos 32 caracteres.");
}

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveJwt));

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            IssuerSigningKey = key
        };
    });

builder.Services.AddAuthorization();

// =====================================
//  Pipeline HTTP
// =====================================
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(corsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

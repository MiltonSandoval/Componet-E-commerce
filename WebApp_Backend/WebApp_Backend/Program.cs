using WebApp_Backend.Services.Carritos;
using WebApp_Backend.Services.Categorias;
using WebApp_Backend.Services.Negocios;
using WebApp_Backend.Services.Pedidos;
using WebApp_Backend.Services.Productos;
using WebApp_Backend.Services.Resenas;
using WebApp_Backend.Services.Dashboard;
using WebApp_Backend.Services.MetodosPagos;
using WebApp_Backend.Services.Trabajadores;

var builder = WebApplication.CreateBuilder(args);

// Registro de DbContext en el programa
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<WebAppContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Agregamos mas servicios
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<INegocioService, NegocioService>();
builder.Services.AddScoped<ITrabajadorService, TrabajadorService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IResenaService, ResenaService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IMetodoPagoService, MetodoPagoService>();

// Registramos los servicios de FluentValidation en el inyector de dependencias
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

// Se añade el servicio de Autenticación y se configura Cookies como esquema principal y Google como proveedor externo
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "WebApp.Auth";
        options.LoginPath = "/api/usuarios/login"; // Ruta a la que se redirige si no está autenticado (informativo)
        options.AccessDeniedPath = "/access-denied";

        // Políticas para permitir cookies entre sitios diferentes (localhost:5173 -> localhost:7258)
        options.Cookie.SameSite = SameSiteMode.None;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    })
    .AddGoogle(options =>
    {
        var googleAuthNSection = builder.Configuration.GetSection("Authentication:Google");
        options.ClientId = googleAuthNSection["ClientId"];
        options.ClientSecret = googleAuthNSection["ClientSecret"];
        options.CallbackPath = "/signin-google"; // Endpoint que gestionará el callback de Google
    });

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173") // Origen del frontend
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials(); // << INDISPENSABLE para autenticación con cookies
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("AllowSpecificOrigins");

app.UseAuthentication(); // Activar el middleware de autenticación
app.UseAuthorization(); // Activar el middleware de autorización

app.MapControllers();

app.Run();

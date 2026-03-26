using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using DataApi;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Ensure the app binds to a non-conflicting port by default
builder.WebHost.UseUrls(builder.Configuration["ASPNETCORE_URLS"] ?? "http://localhost:5002");

// Connection string from env or fallback to local postgres
var pgConn = builder.Configuration.GetConnectionString("DefaultConnection")
           ?? builder.Configuration["DATABASE_URL"];
var sqliteConn = builder.Configuration.GetConnectionString("Sqlite")
           ?? builder.Configuration["SQLITE_PATH"];

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    // Priority: explicit SQLite connection -> Postgres -> InMemory
    if (!string.IsNullOrEmpty(sqliteConn))
    {
        opt.UseSqlite(sqliteConn);
    }
    else if (!string.IsNullOrEmpty(pgConn))
    {
        try
        {
            using var probe = new NpgsqlConnection(pgConn);
            probe.Open();
            probe.Close();
            opt.UseNpgsql(pgConn);
        }
        catch
        {
            opt.UseInMemoryDatabase("bankdb");
        }
    }
    else
    {
        opt.UseInMemoryDatabase("bankdb");
    }
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Fix #7: Restrict CORS — allow only known origins in production
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
{
    if (builder.Environment.IsDevelopment())
        p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    else
        p.WithOrigins("https://yourdomain.com").AllowAnyMethod().AllowAnyHeader();
}));

// Fix #3: JWT authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "BankAppointment-SuperSecret-Key-Min32Chars!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "BankAppointmentAPI",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "BankAppointmentClient",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Initialize sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

app.Run();

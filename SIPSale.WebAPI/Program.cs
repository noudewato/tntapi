using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using SIPSale.Application.Common.Interfaces;
using SIPSale.Application.Helpers;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;
using SIPSale.Insfrastructure.Hubs;
using SIPSale.Insfrastructure.Repositories;
using SIPSale.Insfrastructure.Services;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// -------------------- Services --------------------

// Database
var connectionString = builder.Configuration.GetConnectionString("WebAPIConnection");
builder.Services.AddDbContext<SIPSaleDbContext>(options => options.UseSqlServer(connectionString));

// File storage
builder.Services.AddScoped<IFileStorageService, FileStorageService>();

// SignalR
builder.Services.AddSignalR();

// Controllers + Newtonsoft for JSON
builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(typeof(DomainToResponse).Assembly);
builder.Services.AddAutoMapper(typeof(RequestToDomain).Assembly);

// Scoped services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IBookingNotificationService, BookingNotificationService>();

// -------------------- CORS --------------------
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins(
                    "http://localhost:8080",
                    "https://preview--tnt-lakeside-retreat.lovable.app",
                    "https://tntbeachhouse.vercel.app",
                    "https://www.tntbeachhouse.com",
                    "https://tntbeachhouse.com"
                    )
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

// -------------------- Build App --------------------
var app = builder.Build();
var env = app.Environment;

// ✅ Add QuestPDF license declaration
QuestPDF.Settings.License = LicenseType.Community; 

// Swagger in development
if (env.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// -------------------- Middleware --------------------
app.UseHttpsRedirection();

// **CORS must come before routing / endpoints**
app.UseCors(MyAllowSpecificOrigins);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Uploads")),
    RequestPath = "/Uploads"
});

app.UseAuthorization();

// -------------------- Endpoints --------------------
app.MapControllers();
app.MapHub<BookingHub>("/hubs/booking");

app.Run();

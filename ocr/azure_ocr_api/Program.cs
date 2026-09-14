using Analysis_Document.Services.Impl;
using azure_ocr_api.src.Analysis_Document.DTOs;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using Analysis_Document.Controllers;
using azure_ocr_api.src.Analysis_Document.Services;
using azure_ocr_api.src.Analysis_Document.Services.Impl;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using System.Security.Claims;
using Analysis_Document.Utilities;
using azure_ocr_api.src.Analysis_Document.Respositories;
using System.Net;
using Analysis_Document.Services;
using Analysis_Document.Respositories;
using Microsoft.AspNetCore.Diagnostics;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
// 設置日誌級別
builder.Logging.SetMinimumLevel(LogLevel.Debug);
// 添加JWT驗證服務
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
       // Console.WriteLine("AddJwtBearer");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "wistron",
            ValidAudience = "wistron_ocr",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("wistronocrjlfogedlfrnvpsirigruepeiruwegd"))
        };
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine("Authentication failed: " + context.Exception.Message);
                context.NoResult();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "text/plain";
                return context.Response.WriteAsync("Invalid token.");
            },
            OnTokenValidated = context =>
            {
              /*  Console.WriteLine("Token validated successfully!");
                if (context.Principal.Identity is ClaimsIdentity claimsIdentity)
                {
                    foreach (var claim in claimsIdentity.Claims)
                    {
                        Console.WriteLine($"Claim Type: {claim.Type}, Claim Value: {claim.Value}");
                        //  claim.Properties.ToList().ForEach(p => Console.WriteLine($"\tProperty: {p.Key} - {p.Value}"));
                        if (claim.Type.EndsWith("name"))
                        {
                            Console.WriteLine("sub: " + claim.Value);
                          UserNameRestore.SetUserName(claim.Value);
                      }
                    }
                }*/
                return Task.CompletedTask;
            }
        };
    });



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DatabaseConnection")
    //options.UseNpgsql(builder.Configuration.GetConnectionString("DatabaseConnection_dev")
    //,npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "dining")
    ));

// Add services to the container.

builder.Services.AddControllers()
 .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });
builder.Services.AddScoped<IDoucmentHandle, DocumentHandle>();
builder.Services.AddScoped<IDIAnalysisService, DIAnalysisService>();
builder.Services.AddScoped<IMinioService, MinioService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ClientIDVerfify>();
builder.Services.AddScoped<DIAnalysisDbHandle>();
builder.Services.AddScoped<IUIPermissionService, UIPermissionService>();
builder.Services.AddScoped<UIPermissionDbHandle>();
builder.Services.AddScoped<IDataFormatService, DataFormatService>();
builder.Services.AddScoped<DataFormatDbHandle>();
builder.Services.AddScoped<DataFormatting>();

builder.Services.AddMemoryCache();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "diapi",
        Version = "v1",
        Description = "This is a Web API for DI Analysis",
        Contact = new OpenApiContact
        {
            Name = "Oscar Zang",
            Email = "Oscar_Zang@wistron.com"
        },
    });
    // 添加XML注释支持
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);

    #region 開啓JWT驗證
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT授权(数据将在请求头中进行传输)直接在下框中输入Bearer { token } (注意两者之间是一个空格)",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });
    var securityScheme = new OpenApiSecurityScheme
		{
			Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
		};
		var securityRequirement = new OpenApiSecurityRequirement { { securityScheme, new string[] { } } };
		c.AddSecurityRequirement(securityRequirement);
    #endregion
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAllOrigins");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RateLimitingMiddleware>();

app.MapControllers();
app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    if (response.StatusCode == (int)HttpStatusCode.NotFound)
    {
        await response.WriteAsync("Resource not found.");
    }
});

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var exceptionHandlerPathFeature =
            context.Features.Get<IExceptionHandlerPathFeature>();

        if (exceptionHandlerPathFeature?.Error != null)
        {
            // Log the exception (you can use a logging framework instead)
            Console.WriteLine($"Unhandled exception: {exceptionHandlerPathFeature.Error}");

            // Optionally, return a JSON error response
            await context.Response.WriteAsync(new
            {
                error = "An internal server error has occurred."
            }.ToString());
        }
    });
});

//app.Urls.Add("http://10.66.144.82:5000");
app.Run();


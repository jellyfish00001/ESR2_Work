using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Http.Features;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ERSAPP.API.Services.Impl;
using ERSAPP.API.Configuration;
using ERSAPP.API.Utilities;
using ERSAPP.API.Services;
using System.Reflection;
using ERSAPP.API.DTOs;


var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<KestrelServerOptions>(options =>
{
	options.Limits.MaxRequestBodySize = 104857600; // 设置为100MB
});

builder.Services.Configure<FormOptions>(options =>
{
	options.MultipartBodyLengthLimit = 104857600; // 设置为100MB
});

builder.Services
	.AddMemoryCache()
	.AddDbContext<AppDbContext>(options =>
		options.UseNpgsql(builder.Configuration.GetConnectionString("DatabaseConnection"))
	)
	.AddCors(options =>
	{
		#region 跨域设置
		options.AddPolicy(name: "AllowAll",
						  policy => policy.AllowAnyOrigin()
										  .AllowAnyHeader()
										  .AllowAnyMethod());
		#endregion
	})
	.AddHttpClient()
	.AddLogging(loggingBuilder =>
	{
		loggingBuilder.AddConsole();
	})
	.AddControllers()
		.AddJsonOptions(options =>
		{
			options.JsonSerializerOptions.PropertyNamingPolicy = null;
			options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
		});

builder.Services
	.AddScoped<IDIService, DIService>()
	.AddScoped<IERSService, ERSService>()
	.AddScoped<IJWTService, JWTService>()
	.AddEndpointsApiExplorer()
	.AddSwaggerGen(c =>
	{
		#region Suagger信息
		c.SwaggerDoc("v1", new OpenApiInfo
		{
			Version = "Ver:1.0.0",
			Title = "ers app-api",
			Description = "ers app-api",
			Contact = new OpenApiContact
			{
				Name = "Lyon Li",
				Email = "Lyon_Li@Wistron.com"
			}
		});
		#endregion

		#region 读取xml信息
		// 启用xml注释，该方法第二个参数启用控制器的注释，默认为false.
		c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"), true);
		#endregion

		#region 开启JWT
		// 配置 JWT Bearer 授权
		c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
		{
			Description = "WT授权(数据将在请求头中进行传输)直接在下框中输入Bearer { token } (注意两者之间是一个空格)",
			Name = "Authorization",
			In = ParameterLocation.Header,
			Type = SecuritySchemeType.Http,
			Scheme = "bearer"
		});
		var securityScheme = new OpenApiSecurityScheme
		{
			Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
		};
		var securityRequirement = new OpenApiSecurityRequirement { { securityScheme, new string[] { } } };
		c.AddSecurityRequirement(securityRequirement);
		#endregion
	})
	.AddMvcCore(options =>
	{
		#region 启用Token拦截器
		options.Filters.Add(typeof(AuthFilter));
		#endregion
	});

builder.Logging
	.ClearProviders()
	.AddConsole();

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
app.UseCors("AllowAll"); // 确保在 UseRouting 和 UseAuthorization 之间
app.UseAuthorization();
app.MapControllers();

#region 启用访问次数限制拦截器
app.UseMiddleware<PerMinuteLimit>();
#endregion

app.Run();
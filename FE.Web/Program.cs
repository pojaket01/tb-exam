using FE.Domain.Interfaces.AuthInterfaces;
using FE.Service.Implements.Core.AuthenticationService;
using FE.Web.RegisterService;
using System.Reflection;
using DB.Domain.Models;
using Microsoft.EntityFrameworkCore;
using FE.Web.ExceptionHandler;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();

Console.WriteLine(builder.Configuration.GetConnectionString("SQL"));
// Add DbContext
builder.Services.AddDbContext<ThaiBevContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SQL")));


builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder.AllowCredentials().SetIsOriginAllowed(origin => true)
        .AllowAnyMethod()
        .AllowAnyHeader());

});

builder.Services.AddAuthentication(auth =>
{
    auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    auth.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(token =>
{
    token.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
    };
    token.RequireHttpsMetadata = false;
    token.SaveToken = true;
});

RegisterService.RegisterDIForSharedCOREService(builder);

var app = builder.Build();
app.UseCustomExceptionHandler(builder);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("CorsPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();


//using DB.Domain.Models;
//using FE.Domain.Interfaces.AuthInterfaces;
//using FE.Service.Implements.Core.AuthenticationService;
//using FE.Web.Utils;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Diagnostics;
//using Microsoft.IdentityModel.Tokens;
//using System.Reflection;
//using System.Text;

//namespace FE.Web
//{
//    internal class Program
//    {
//        public const bool CONFIG_SPA_FILE = true;
//        private static void Main(string[] args)
//        {

//            var builder = WebApplication.CreateBuilder(args);
//            PreparingDependency(builder)
//                .Build();
//                //.SetupApplicationPipeline(builder);


//        }
//        private static WebApplicationBuilder PreparingDependency(WebApplicationBuilder builder)
//        {
//            builder.Services.AddControllers().AddJsonOptions(options =>
//            {
//                options.JsonSerializerOptions.Converters.Add(new StringTrimmingConverter());
//            });

//            // Add services to the container.
//            builder.Services.AddControllers();
//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen();
//            builder.Services.AddMemoryCache();
//            builder.Services.AddHttpContextAccessor();
//            builder.Services.AddHttpClient();


//            var configCOR = true;
//            if (configCOR)
//            {
//                builder.Services.AddCors(options =>
//                {
//                    options.AddPolicy("CorsPolicy",
//                        builder => builder.AllowCredentials().SetIsOriginAllowed(origin => true)
//                        .AllowAnyMethod()
//                        .AllowAnyHeader());

//                });

//            }

//            builder.Services.AddAuthentication(auth =>
//            {
//                auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//                auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//                auth.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//            }).AddJwtBearer(token =>
//            {
//                token.TokenValidationParameters = new TokenValidationParameters
//                {
//                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
//                    ValidAudience = builder.Configuration["Jwt:Audience"],
//                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
//                    ValidateIssuer = true,
//                    ValidateAudience = true,
//                    ValidateLifetime = true,
//                    ValidateIssuerSigningKey = true,
//                };
//                token.RequireHttpsMetadata = false;
//                token.SaveToken = true;
//            });

//            var configTimeOutMin = builder.Configuration.GetValue<int>("DataBaseTimeOut:TimeOutMin", 10);
//            int timeOutMin = (int)TimeSpan.FromMinutes(configTimeOutMin).TotalSeconds;

//            builder.Services.AddDbContext<ThaiBevContext>(options =>
//            {
//                options
//                .UseSqlServer(builder.Configuration.GetConnectionString("ConnectionStrings:SQL"), sqlOptions =>
//                {
//                    sqlOptions.CommandTimeout((int)TimeSpan.FromMinutes(timeOutMin).TotalSeconds);
//                })
//                .ConfigureWarnings(w => w.Ignore(SqlServerEventId.SavepointsDisabledBecauseOfMARS, RelationalEventId.MultipleCollectionIncludeWarning));
//            });

//            RegisterDIForSharedCOREService(builder);

//            return builder;
//        }
//        private static void RegisterDIForSharedCOREService(WebApplicationBuilder builder)
//        {
//            var interfaceAssemblyDATShared = Assembly.GetAssembly(typeof(IAuthenticationService)).GetTypes().Where(x => x.Name.EndsWith("Service"));
//            var assemblyDATShared = Assembly.GetAssembly(typeof(AuthenticationService)).GetTypes().Where(x => x.Name.EndsWith("Service"));
//            foreach (var @interface in interfaceAssemblyDATShared)
//            {
//                var interfaceName = @interface.Name;
//                var implement = assemblyDATShared.FirstOrDefault(c => c.IsClass && interfaceName.Substring(1) == c.Name);
//                if (implement != null)
//                    builder.Services.AddScoped(@interface, implement);
//            }
//        }

//    }
//}
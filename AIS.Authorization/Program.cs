using AIS.Authorization.Data;
using AIS.Authorization.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));

builder.Services.AddDbContext<ApplicationDbContext>(config =>
{
    config.UseSqlServer(connectionString);
});

builder.Services.AddIdentity<IdentityUser, IdentityRole>(config =>
{
    config.Password.RequireDigit = false;
    config.Password.RequireLowercase = false;
    config.Password.RequireUppercase = false;
    config.Password.RequireNonAlphanumeric = false;
    config.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(config =>
{
    //config.LoginPath = "/Auth/Login";
    //config.LogoutPath = "/Auth/Logout";
    config.Cookie.Name = "IdentityServer.Cookies";
});

var migrationsAssembly = typeof(ApplicationDbContext).Assembly.GetName().Name;

builder.Services.AddIdentityServer(
    options =>
    {
        options.IssuerUri = "https://localhost:8081";
        //options.UserInteraction.ErrorUrl = "/Auth/Error";
    })
    .AddAspNetIdentity<IdentityUser>()
    .AddConfigurationStore(options =>
    {
        options.ConfigureDbContext = b => b.UseSqlServer(connectionString,
            sql => sql.MigrationsAssembly(migrationsAssembly));
    })
    .AddOperationalStore(options =>
    {
        options.ConfigureDbContext = b => b.UseSqlServer(connectionString,
            sql => sql.MigrationsAssembly(migrationsAssembly));
    })
    .AddDeveloperSigningCredential()
    .AddProfileService<ProfileService>();

var redis = ConnectionMultiplexer.Connect("redis:6379");

builder.Services.AddDataProtection()
    .PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys")
    .SetApplicationName("AIS");

//builder.Services.AddSerilog(lc => lc
//            .MinimumLevel.Debug()
//            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Information)
//            .Enrich.FromLogContext()
//            .WriteTo.File("/app/logs/log.txt"));

builder.Services.AddSerilog(lc => lc
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Information)
            .Enrich.FromLogContext()
            .WriteTo.Console());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    //DatabaseInitializer.Init(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseRouting();

app.UseHttpsRedirection();

app.UseIdentityServer();

app.UseAuthorization();
app.MapRazorPages().RequireAuthorization();

app.Run();

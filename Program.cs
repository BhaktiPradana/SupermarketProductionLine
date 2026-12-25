using InventoryProduction.DbContext;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Microsoft.Data.SqlClient;
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting up InventoryProduction Web Host...");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    );
    builder.Services.AddControllersWithViews();

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString,
            sqlServerOptions => sqlServerOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
        ));

    var app = builder.Build();
    app.UsePathBase("/InventoryProduction");
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }
    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthorization();
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Inventory}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    if (ex is SqlException)
    {
        Log.Fatal(ex, "Database connection error during startup.");
    }
    else
    {
        Log.Fatal(ex, "Host terminated unexpectedly during startup.");
    }
}
finally
{
    Log.CloseAndFlush();
}

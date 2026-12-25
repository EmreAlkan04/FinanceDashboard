using AspNet.Security.OAuth.Apple;
using FinanceDashboard;
using FinanceDashboard.Client.Pages;
using FinanceDashboard.Client.Services;
using FinanceDashboard.Components;
using FinanceDashboard.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        })
        .AddCookie(options =>
        {
            options.LoginPath = "/login";
        })
        .AddApple(options =>
        {
            options.ClientId = "com.myFinanceDashProj.si";
            options.KeyId = "LV8H5ZL85F";
            options.TeamId = "RT8G2GTBVD";

            options.UsePrivateKey(keyId =>
                builder.Environment.ContentRootFileProvider.GetFileInfo($"AuthKey_{keyId}.p8"));

            // Apple's handler always uses response_mode=form_post, so the callback to
            // /signin-apple is a cross-site POST. The default SameSite=Lax correlation
            // cookie is dropped by the browser on that POST ("Correlation failed").
            // Requires HTTPS (handled here via the ngrok tunnel).
            options.CorrelationCookie.SameSite = SameSiteMode.None;
            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;

            options.Scope.Add("email");
            options.Scope.Add("name");
        });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IFortuneService, FortuneService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddControllers();


//builder.Services.Configure<ImageSettings>(
//    builder.Configuration.GetSection("ImageSettings"));

builder.Services.AddDbContext<FinanceDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("FinanceDbContext"));
});

builder.Services.AddMudServices();
//builder.Services.AddOpenApi();
builder.Services.AddOpenApiDocument();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();

    if (app.Environment.IsDevelopment())
    {
        //app.MapOpenApi();

        app.UseOpenApi();
        app.UseSwaggerUi();

        // Create the database + tables if they don't exist yet.
        // Once you add EF migrations (dotnet ef migrations add InitialCreate)
        // this switches to Migrate() automatically.
        if (dbContext.Database.GetMigrations().Any())
        {
            await dbContext.Database.MigrateAsync();
        }
        else
        {
            await dbContext.Database.EnsureCreatedAsync();
        }

        // One-time import of wwwroot/expenses.csv. Does nothing once the table has rows.
        //var csvPath = Path.Combine(app.Environment.WebRootPath, "expenses.csv");
        //var imported = await FinanceDbSeeder.SeedFromCsvAsync(dbContext, csvPath, app.Logger);
        //var total = await dbContext.Expenses.CountAsync();

        //if (imported == 0 && total > 0)
        //{
        //    app.Logger.LogInformation(
        //        "Expenses table already contains {Total} rows, CSV import skipped.", total);
        //}
        //else
        //{
        //    app.Logger.LogInformation(
        //        "Database ready: {Imported} expenses imported from CSV, {Total} in total.", imported, total);
        //}
    }
    else if (!await dbContext.Database.CanConnectAsync())
    {
        throw new InvalidOperationException("Cannot connect to the FinanceDbContext database.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//Uncomment when launched!
//app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapControllers();

app.MapRazorComponents<FinanceDashboard.Components.App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(FinanceDashboard.Client._Imports).Assembly);

app.Run();

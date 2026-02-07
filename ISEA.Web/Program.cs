using ISEA.Application;
using ISEA.Application.Common.Interfaces;
using ISEA.Infrastructure;
using ISEA.Infrastructure.Data;
using ISEA.Infrastructure.Identity;
using ISEA.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Add Application and Infrastructure services
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add HTTP context accessor
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ISEA API",
        Version = "v1",
        Description = "International Scientific and Educational Association API"
    });
});

// Configure cookie authentication
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ISEA API v1");
        c.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        // Seed default user
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var defaultUser = await userManager.FindByEmailAsync("dostonbunyodovv@gmail.com");
        if (defaultUser != null)
        {
            // Reset password if user exists
            var token = await userManager.GeneratePasswordResetTokenAsync(defaultUser);
            await userManager.ResetPasswordAsync(defaultUser, token, "doston2006");
        }
        else
        {
            var user = new ApplicationUser
            {
                UserName = "dostonbunyodovv@gmail.com",
                Email = "dostonbunyodovv@gmail.com",
                FirstName = "Doston",
                LastName = "Bunyodov",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, "doston2006");
            if (!result.Succeeded)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError("Failed to create user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

app.Run();

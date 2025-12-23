using CookieAuthApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using CookieAuthApp.Repositories;
using CookieAuthApp.Services;

//Creates the application configuration
//Load the configuration from appsettings.json and environment variables
var builder = WebApplication.CreateBuilder(args);

//connect the database
var connString = builder.Configuration.GetConnectionString("LoginDbContext")
                 ?? throw new InvalidOperationException("Connection string 'LoginDbContext' not found.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connString, ServerVersion.AutoDetect(connString)));

// Add services to the container.
// Enable MVC pattern with controllers and views
builder.Services.AddControllersWithViews();


// COOKIE AUTH
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/user/login";
        options.LogoutPath = "/user/logout";
        options.AccessDeniedPath = "/user/AccessDenied";
    })
    .AddMicrosoftAccount(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Microsoft:ClientId"] ?? "";
        options.ClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"] ?? "";
        options.CallbackPath = "/signin-microsoft";
        options.SaveTokens = true;
    });

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();


//Build the application
//Before this line, we configure services and middleware
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//Redirect HTTP → HTTPS
//app.UseHttpsRedirection();

//Enables endpoint routing
//Required for controllers to work
app.UseRouting();


//
app.UseAuthentication(); 


//Authorization middleware
//Checks if the user is authorized to access certain resources
app.UseAuthorization();

//Serve static files (e.g., CSS, JavaScript, images)
app.MapStaticAssets();

//Define the default route for controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

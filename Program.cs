using library_management_system.Models.Members;
using library_management_system.Models.Books;
using library_management_system.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder();

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("url"));
});
builder.Services.AddScoped<IMembersRepository, MembersEFRepository>();
builder.Services.AddScoped<IBooksRepository, BooksEFRepository>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "BookNestAuth";
    options.DefaultSignInScheme = "BookNestAuth";
    options.DefaultChallengeScheme = "BookNestAuth";
}).AddCookie("BookNestAuth", options => {
    options.LoginPath = "/auth/login";
    options.AccessDeniedPath = "/accessdenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=SignIn}/{id?}"
    );
app.Run();
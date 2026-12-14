using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Buoi8Context") ?? throw new InvalidOperationException("Connection string 'Buoi8Context' not found.");

builder.Services.AddDbContext<Buoi8Context>(options => options.UseSqlServer(connectionString));

//add services for identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<Buoi8Context>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login"; // Đường dẫn đến trang đăng nhập
    options.AccessDeniedPath = "/Account/AccessDenied"; // Đường dẫn đến trang từ chối truy cập
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
//authentication user
app.UseAuthentication();
//authorization user
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
//Tạo role va tai khoan Admin khi chua co role va tai khoan Admin
using (var scope = app.Services.CreateScope())
{
    if (app.Environment.IsDevelopment())
    {
        var db = scope.ServiceProvider.GetRequiredService<Buoi8Context>();
        await db.Database.MigrateAsync();
    }

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    foreach (var roleName in new[] { "Admin", "User" })
    {
        var roleExists = await roleManager.RoleExistsAsync(roleName);
        if (!roleExists)
        {
            EnsureSuccess(await roleManager.CreateAsync(new IdentityRole(roleName)));
        }
    }
    // Tài khoản mẫu chỉ dành cho bài thực hành trên máy local.
    if (app.Environment.IsDevelopment() && await userManager.FindByEmailAsync("admin@example.com") == null)
    {
        var adminUser = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
        EnsureSuccess(await userManager.CreateAsync(adminUser, "Admin@123"));
        EnsureSuccess(await userManager.AddToRoleAsync(adminUser, "Admin"));
    }
}

app.Run();

static void EnsureSuccess(IdentityResult result)
{
    if (!result.Succeeded)
        throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
}

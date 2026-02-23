using Microsoft.AspNetCore.Session;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NHBackendAPIMigration.Services;
using NHBackendMigration;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.Repositories;
using NHBackendMigration.Repository;
using NHBackendMigration.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});
// Add services to the container.
//builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddDbContext<CommonDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("TravelCommonConnection")));
builder.Services.AddDbContext<HolidayDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("HolidayConnection")),
        ServiceLifetime.Scoped);
builder.Services.AddDbContext<ActivitiesDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("ActivitiesConnection")));
builder.Services.AddDbContext<StaycationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StaycationConnection")));
builder.Services.AddDbContext<VisaDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VisaConnection")));

builder.Services.AddDbContext<BlogDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("BlogConnection")));

builder.Services.AddDbContext<CouponDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("CouponConnection")));

builder.Services.AddDbContext<HotelDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("HotelConnection")));

builder.Services.AddSingleton<BlobStorageService>();
builder.Services.AddScoped<IBlogRepository, BlogRepository>();
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<IActivitiesRepository, ActivitiesRepository>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<IPackageRepository, PackageRepository>();
builder.Services.AddScoped<IStaycationRepository, StaycationRepository>();
builder.Services.AddScoped<IHotelRepository, HotelRepository>();

builder.Services.AddScoped<IVisaRepository, VisaRepository>();
builder.Services.AddScoped<CommonDbContext>();
builder.Services.AddSingleton<ImageUploadService>();

builder.Services.AddScoped<ICommonRepository, CommonRepository>();
builder.Services.AddScoped<IHomeRepository, HomeRepository>();

builder.Services.AddHostedService<DailyTaskService>();


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(480);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
builder.Services.AddDistributedMemoryCache();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

//app.Use(async (context, next) =>
//{
//    context.Session.SetString("AccessName", "ADMIN");
//    context.Session.SetString("EmployeeId", "1");
//    await next();
//});



app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<SessionMiddlewares>();


app.MapControllerRoute(
    name: "PackkageList",
    pattern: "/Package",
    defaults: new { controller = "Package", action = "Index" });


app.MapControllerRoute(
    name: "ActivityList",
    pattern: "/Activities",
    defaults: new { controller = "Activities", action = "Index" });

app.MapControllerRoute(
    name: "StaycationList",
    pattern: "/Staycation",
    defaults: new { controller = "Staycation", action = "Index" });

app.MapControllerRoute(
    name: "CouponList",
    pattern: "/Coupon",
    defaults: new { controller = "Coupon", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Logins}/{id?}");

app.Run();

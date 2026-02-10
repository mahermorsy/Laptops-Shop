using BusinessLayer;
using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

#region Database Configuration
// 1. قاعدة البيانات
builder.Services.AddDbContext<LapShopContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

#region Controllers and JSON Configuration
// 2. Controllers والـ JSON Options
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true; // ✅ إضافة
    });
#endregion

#region Dependency Injection
// 3. تسجيل الـ Services
builder.Services.AddScoped<ICategories, ClsCategories>();
builder.Services.AddScoped<IItems, ClsItems>();
builder.Services.AddScoped<IItemsTypes, ClsItemsTypes>();
builder.Services.AddScoped<IOS, clsOS>();
builder.Services.AddScoped<IItemImages, ClsItemsImages>();
builder.Services.AddScoped<IISaleInvoiceItem, ClsSalesInvoiceItmes>();
builder.Services.AddScoped<ISalesInvoice, ClsSalesInvoice>();
builder.Services.AddScoped<ISlidrers, ClsSliders>();
builder.Services.AddScoped<ISettings, ClsSettings>();
builder.Services.AddScoped<IAddtionalPages, ClsAdditionalPages>();
#endregion

#region Session and HttpContext
// 4. الجلسات والـ HttpContext
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // ✅ تحديد مدة الجلسة
    options.Cookie.HttpOnly = true; // ✅ أمان
    options.Cookie.IsEssential = true; // ✅ ضروري للـ GDPR
});
builder.Services.AddHttpContextAccessor();
#endregion

#region Identity Configuration
// 5. نظام الهوية
builder.Services.AddIdentity<ApplicationUsers, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true; // ✅ إضافة

    // Lockout settings (✅ حماية من محاولات الدخول المتكررة)
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true; // ✅ البريد فريد
})
.AddEntityFrameworkStores<LapShopContext>()
.AddDefaultTokenProviders();

// ✅ إعدادات الـ Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});
#endregion

#region Swagger Configuration
// 6. إعدادات Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Lap Shop API",
        Version = "v1",
        Description = "API for Lap Shop E-commerce", // ✅ إضافة
        TermsOfService = new Uri("https://itlegend.net/"),
        Contact = new OpenApiContact
        {
            Name = "Maher Samir",
            Url = new Uri("https://itlegend.net/"),
            Email = "Mahermorsy.mm12@gmail.com"
        }
    });

    // XML Documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    // ✅ إضافة JWT Authentication للـ Swagger (إذا كنت تستخدم JWT)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
});
#endregion

var app = builder.Build();

// ========== HTTP Request Pipeline ==========

#region Development Settings
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Lap Shop API v1");
        options.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler("/Home/Error"); // ✅ صفحة خطأ للـ Production
    app.UseHsts();
}
#endregion

// ⚠️ **ترتيب الـ Middleware مهم جداً!**
app.UseHttpsRedirection();

#region Static Files Configuration
// ✅ Static Files - يجب أن يكون قبل UseRouting
app.UseStaticFiles(); // للملفات في wwwroot

// ✅ إضافة مسار للصور المرفوعة (حل مشكلة 404)
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads")),
    RequestPath = "/Uploads"
});
#endregion

app.UseRouting();

// ✅ الترتيب الصحيح: UseSession قبل UseAuthentication
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

#region Routing Configuration
// Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Areas Route
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
#endregion

app.Run();
using ProjectMongoDB.Services;
using ProjectMongoDB.Settings;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// 1️⃣ Dengarkan semua IP (untuk akses jaringan lokal)
// =============================================
builder.WebHost.UseUrls("http://0.0.0.0:5222");

// =============================================
// 2️⃣ Konfigurasi MongoDB
// =============================================
builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDB")
);

// =============================================
// 3️⃣ Registrasi Services (DI Container)
// =============================================
builder.Services.AddSingleton<MongoDBService>();
builder.Services.AddSingleton<PembeliService>();
builder.Services.AddSingleton<LoginService>();
builder.Services.AddSingleton<ProdukService>();
builder.Services.AddSingleton<BahanService>();
builder.Services.AddSingleton<ProjectMongoDB.Services.LaporanService>();
builder.Services.AddSingleton<OrderService>();

// =============================================
// 4️⃣ Tambahkan MVC (Controller & View)
// =============================================
builder.Services.AddControllersWithViews();

// =============================================
// 5️⃣ Tambahkan SESSION (WAJIB untuk login role)
// =============================================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// =============================================
// 6️⃣ Swagger (opsional)
// =============================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// =============================================
// 7️⃣ Swagger Only for Development
// =============================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// =============================================
// 8️⃣ Middleware
// =============================================
app.UseStaticFiles();
app.UseRouting();

// MUST be before Authorization
app.UseSession();

app.UseAuthorization();

// =============================================
// 9️⃣ Routing Default
// =============================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// =============================================
// 🔟 Run App
// =============================================
app.Run();

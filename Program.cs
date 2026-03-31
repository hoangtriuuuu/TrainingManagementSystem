using TrainingManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TrainingManagementSystem.Filters.CurrentUserFilter>();
});

// Session configuration for mock auth
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register services as Scoped (per-request)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<BatchService>();
builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<AttendanceService>();
builder.Services.AddScoped<QuizService>();
builder.Services.AddScoped<CertificateService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://*:{port}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Middleware: inject CurrentUser into ViewData for all views
app.Use(async (context, next) =>
{
    // This is handled in the filter below
    await next();
});

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

// Redirect root to login if not authenticated
app.MapGet("/", context =>
{
    context.Response.Redirect("/Dashboard");
    return Task.CompletedTask;
});

app.Run();

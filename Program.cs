using SchoolManagementSystem.Data;
using SchoolManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register services for DI
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<StudentService>();
builder.Services.AddSingleton<TeacherService>();
builder.Services.AddSingleton<ClassService>();
builder.Services.AddSingleton<SubjectService>();
builder.Services.AddSingleton<AttendanceService>();
builder.Services.AddSingleton<ExamService>();
builder.Services.AddSingleton<AnnouncementService>();
builder.Services.AddSingleton<EventService>();
builder.Services.AddSingleton<ParentService>();

var app = builder.Build();

// Seed the in-memory database
InMemoryDatabase.SeedData();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();

using Microsoft.EntityFrameworkCore;
using Tic_Tac__Toe_Game_Application.Models;

var builder = WebApplication.CreateBuilder(args);

// ================= LOGGING =================
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Trace);

Console.WriteLine(">>> APP CONFIG START");

// ================= SERVICES =================
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
})
.AddJsonProtocol(options =>
{
    options.PayloadSerializerOptions.PropertyNamingPolicy = null;
});

Console.WriteLine(">>> SERVICES REGISTERED");

var app = builder.Build();

Console.WriteLine(">>> APP BUILT");

// ================= ERROR DISPLAY =================
app.UseDeveloperExceptionPage();

// ================= PIPELINE =================
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// ================= REQUEST ERROR LOGGER =================
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var msg = ex.ToString();
        File.AppendAllText("runtime-errors.txt", msg + Environment.NewLine);
        await context.Response.WriteAsync($"<pre>{msg}</pre>");
    }
});

// ================= ENDPOINTS =================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapHub<LobbyHub>("/lobbyHub");
app.MapHub<GameHub>("/gameHub");

Console.WriteLine(">>> APP RUNNING");

try
{
    app.Run();
}
catch (Exception ex)
{
    File.WriteAllText("startup-error.txt", ex.ToString());
    throw;
}

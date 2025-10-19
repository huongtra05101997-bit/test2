using Microsoft.EntityFrameworkCore; // thêm EF Core
using demo.Models; // thêm namespace chứa DbConfigContext

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(); //1.kích hoạt mô hình MVC

//2.Cấu hình DbContext (Entiry Framework)Cài gói NuGet Pomelo.EntityFrameworkCore.MySql
builder.Services.AddDbContext<DbConfigContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
    .LogTo(Console.WriteLine, LogLevel.Information) // bật log ra console
    .EnableSensitiveDataLogging() // hiển thị giá trị tham số SQL
);
//3.Build app
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();  //cho phép truy cập file trong wwwroot

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute( 
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); //định nghĩa route mặc định

app.Run();

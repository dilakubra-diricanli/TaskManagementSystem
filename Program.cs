using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

//CreateBuilder sayesinde hazırlıklar yapılır, yani altyapı oluşturulur.
//builder ise bizim nesnemiz


builder.Services.AddControllersWithViews();

//builder.Services uygulamada kullanılacak servisleri buraya kaydet.
//örnek verecek olursan bir restoranda garson ve aşçı çalışacak ama önce işe alınmalılar,
//bu işlemde de henüz kullanılmıyorlar sadece kayıt oluyorlar şeklinde düşünebiliriz.

//AddControllersWithViews() : MVC'yi kullanacağımızı söylüyor yani uygulamaya controller, view ve razor ekliyor.
//Razor: HTML içine doğrudan C# kodu yazılmasınnı sağlayan bir şablon aracıdır.


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
        }));

//<AppDbContext> hangi DbContext ekleneceğini belirtir. çünkü projede birden fazla DbContext olabilir.
//UseSqlServer derken EF Core'a veri tabanı olarak Sql Server kullan diyoruz.
//"DefaultConnection" ile appsettings.json dosyası içindeki bağlantı bilgisini kullanmayı sağlar. 

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
    {
        options.LoginPath="/Account/Login"; //giriş yapmamış kullanıcı buraya yönlendirilir.
        options.ExpireTimeSpan=TimeSpan.FromDays(7); // oturum 7 gün geçerli olacak şekilde ayarlandı.
    });

var app = builder.Build();

//bu işlemle uygulama build edilir yani çalıştırmaya başlanır.


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}


if (!app.Environment.IsDevelopment()) //uygulamanın hangi ortamda çalıştığını söyler
//eğer geliştirme ortamında değilse yani production ise bu kod çalışacak.
{
    app.UseExceptionHandler("/Home/Error"); //beklenmeyen hata alınırsa kullnıcı bu sayfaya yönlendirilir.
   
    app.UseHsts(); //HTTP Strict Transport Security: HTTPS https:// canlı sistemlerde güvenliği artırır.
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); //kimsin, sorusunu temsilen yazılır.
app.UseAuthorization();//yetkin var mı, sorusunu temsilen yazılır


app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

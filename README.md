# Task Management (Görev Yönetim Sistemi)

ASP.NET Core MVC ve Entity Framework Core ile geliştirilmiş, rol tabanlı bir görev yönetim web uygulaması. Kullanıcılar kendi görevlerini oluşturup takip edebilir; yöneticiler ise departmanlarındaki kullanıcıları yönetebilir ve onlara görev atayabilir. Bu projeyi MVC mimarisini, kimlik doğrulamayı, rol bazlı yetkilendirmeyi ve uygulamayı Docker ile çalıştırmayı öğrenmek için geliştirdim.

## Özellikler

- Kullanıcı kaydı ve girişi (cookie tabanlı oturum, 7 gün geçerli)
- Şifrelerin `PasswordHasher` ile hash'lenerek saklanması
- Görev oluşturma, listeleme ve tamamlandı / tamamlanmadı olarak işaretleme
- Üç farklı rol:
  | Rol | Yetkiler |
  |---|---|
  | **User** | Yalnızca kendi görevlerini görür ve yönetir. |
  | **Admin** | Kendi departmanındaki kullanıcıları ve görevleri görür, bu kullanıcıları düzenler ve onlara görev atar. SuperAdmin rolü veremez. |
  | **SuperAdmin** | Tüm kullanıcıları ve görevleri görür; rol ve departman atamalarını yapar. |
- Admin paneli: toplam kullanıcı, toplam görev, tamamlanan ve bekleyen görev sayıları ile son eklenen görevler
- Kullanıcı düzenleme (kullanıcı adı, rol, departman, şifre sıfırlama)
- Form doğrulama ve CSRF koruması (`ValidateAntiForgeryToken`)
- Docker Compose ile SQL Server ve uygulamanın birlikte çalıştırılması

## Kullanılan Teknolojiler

- .NET 10 / ASP.NET Core MVC
- Entity Framework Core 10 (SQL Server)
- Cookie Authentication
- Razor, Bootstrap 5, jQuery Validation
- Docker ve Docker Compose

## Proje Yapısı

```
├── Program.cs                 # Servislerin kaydı ve middleware sırası
├── Controllers/
│   ├── AccountController.cs   # Kayıt, giriş, çıkış
│   ├── TodoController.cs      # Görev listeleme, ekleme, durum değiştirme
│   ├── AdminController.cs     # Admin paneli, kullanıcı düzenleme, görev atama
│   └── HomeController.cs      # Ana sayfa ve hata sayfası
├── Models/
│   ├── User.cs, Todo.cs, Department.cs   # Veritabanı modelleri
│   └── *ViewModel.cs                     # Formlara özel modeller
├── Data/
│   └── AppDbContext.cs        # EF Core DbContext
├── Views/                     # Razor sayfaları
├── Migrations/                # EF Core migration dosyaları
├── wwwroot/                   # CSS, JS ve kütüphaneler
├── Dockerfile
└── docker-compose.yml
```

## Kurulum ve Çalıştırma

### Docker ile (önerilen)

Gereksinim: [Docker Desktop](https://www.docker.com/products/docker-desktop/)

1. Proje klasöründe `.env.example` dosyasını kopyalayıp adını `.env` yapın ve içine kendi SQL Server şifrenizi yazın:
   ```
   MSSQL_SA_PASSWORD=GucluBirSifre123!
   ```
   SQL Server şifresi en az 8 karakter olmalı; büyük harf, küçük harf, rakam ve sembol içermelidir.
2. Uygulamayı başlatın:
   ```bash
   docker compose up --build
   ```
3. Tarayıcıda `http://localhost:8080` adresini açın. Veritabanı ve tablolar ilk çalıştırmada migration'larla otomatik olarak oluşturulur.

### Docker olmadan (yalnızca veritabanı Docker'da)

1. Sadece SQL Server'ı başlatın:
   ```bash
   docker compose up -d sqlserver
   ```
2. `appsettings.json` içindeki `SIFRENIZI_GIRIN` kısmını `.env` dosyanızdaki şifreyle değiştirin. Bu değişikliği GitHub'a göndermeyin; isterseniz bağlantı cümlesini ortam değişkeniyle de verebilirsiniz:
   ```powershell
   $env:ConnectionStrings__DefaultConnection="Server=localhost,14333;Database=TodoAppDb;User Id=sa;Password=SIFRENIZ;TrustServerCertificate=True;"
   ```
3. Uygulamayı çalıştırın ve `http://localhost:5015` adresini açın:
   ```bash
   dotnet run
   ```

### İlk Yönetici ve Departmanları Oluşturma

Kayıt olan her kullanıcı varsayılan olarak `User` rolüyle oluşturulur ve uygulamada departman ekleme ekranı yoktur. Bu yüzden ilk SuperAdmin'i ve departmanları veritabanından elle tanımlamak gerekir:

1. Uygulamadan bir kullanıcıyla kayıt olun.
2. Aşağıdaki komutla bu kullanıcıyı SuperAdmin yapın ve birkaç departman ekleyin (`SIFRENIZ` ve `kullanici_adi` kısımlarını değiştirin):
   ```bash
   docker exec -it sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "SIFRENIZ" -C -d TodoAppDb -Q "UPDATE Users SET Role='SuperAdmin' WHERE Username='kullanici_adi'; INSERT INTO Departments (Name) VALUES ('Yazılım'), ('İnsan Kaynakları');"
   ```
3. Çıkış yapıp tekrar giriş yapın. Artık Admin panelinden diğer kullanıcılara rol ve departman atayabilirsiniz.

---

## Geliştirme Süreci ve Öğrendiklerim

Projeyi geliştirirken aldığım notların düzenlenmiş hali.

### 1. Uygulamanın Ayağa Kalkışı: `Program.cs`

- `WebApplication.CreateBuilder(args)` uygulamanın altyapısını hazırlar. Oluşan `builder` nesnesiyle servisler ve ayarlar tanımlanır.
- `builder.Services`, uygulamada kullanılacak servislerin kaydedildiği yerdir (Dependency Injection). Bunu bir restorana benzetiyorum: garson ve aşçı önce işe alınır, yani kaydedilir; ama henüz çalışmaya başlamamışlardır. İhtiyaç olduğunda, örneğin bir controller'ın constructor'ında istendiğinde, sistem tarafından hazır olarak verilirler.
- `AddControllersWithViews()` MVC yapısını kullanacağımızı belirtir. Uygulamaya controller, view ve Razor desteği ekler.
  - **Razor:** HTML içine doğrudan C# kodu yazmayı sağlayan şablon aracı. Örneğin `@if (User.Identity.IsAuthenticated)` ile giriş yapmış kullanıcıya farklı butonlar gösterdim.
- `builder.Build()` ile servis kayıtları tamamlanır ve uygulama nesnesi oluşturulur. `app.Run()` ise uygulamayı gerçekten çalıştırır ve gelen istekleri dinlemeye başlar.

### 2. Veritabanı Bağlantısı ve EF Core

- `AddDbContext<AppDbContext>` hangi DbContext'in kullanılacağını belirtir. Bir projede birden fazla DbContext olabileceği için tür açıkça yazılır.
- `UseSqlServer` EF Core'a veritabanı olarak SQL Server kullanacağını söyler.
- `GetConnectionString("DefaultConnection")` bağlantı bilgisini `appsettings.json` dosyasından okur. Docker'da ise aynı ayar `ConnectionStrings__DefaultConnection` ortam değişkeniyle verilir; ortam değişkenleri `appsettings.json` içindeki değeri ezer. Böylece şifreyi kodun içine yazmak zorunda kalmadım.
- `EnableRetryOnFailure` ile veritabanına bağlanılamazsa bağlantı 5 kereye kadar yeniden denenir. Docker'da SQL Server konteyneri uygulamadan daha geç hazır olduğu için bu ayar gerekli oldu.
- Uygulama her başladığında `db.Database.Migrate()` bekleyen migration'ları uygular; tabloları elle oluşturmaya gerek kalmaz.
- **İlişkiler:**
  - Bir kullanıcının birden fazla görevi olabilir. Bu yüzden `User` içinde `List<Todo> Todos` tanımladım (**one-to-many / bire çok** ilişki).
  - Bir departmanda birden fazla kullanıcı olabilir, ama bir kullanıcı en fazla bir departmana bağlıdır. `DepartmentId` alanını `int?` yaptım çünkü departmanı olmayan kullanıcılar da olabilir.
  - İlişkili verileri tek sorguda getirmek için `Include()` ve `ThenInclude()` kullandım. Örneğin görevi, görevin sahibini ve sahibinin departmanını birlikte çektim.
- Migration geçmişi: önce kullanıcı tablosunu oluşturdum (`InitialCreate`), sonra görev tablosunu ekledim (`AddTodoItemTable`), ardından kullanıcılara rol ve departman ekledim (`AddRoleAndDepartmentToUser`), en son kullanıcı adına benzersiz index ekledim (`UniqueUsername`).
- Index ve benzeri ayarları `OnModelCreating` metodunda **Fluent API** ile tanımladım:
  ```csharp
  modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
  ```

### 3. Kimlik Doğrulama ve Yetkilendirme

- Cookie tabanlı kimlik doğrulamayı `AddAuthentication(...).AddCookie(...)` ile ekledim:
  - `LoginPath = "/Account/Login"`: Giriş yapmamış kullanıcı bu sayfaya yönlendirilir.
  - `ExpireTimeSpan = TimeSpan.FromDays(7)`: Oturum 7 gün geçerli kalır.
- Middleware sırası önemli:
  - `UseAuthentication()` **"Kimsin?"** sorusunu cevaplar; isteği yapan kullanıcıyı tanır.
  - `UseAuthorization()` **"Yetkin var mı?"** sorusunu cevaplar.
  - Kullanıcıyı tanımadan yetkisini kontrol edemeyeceğimiz için `UseAuthentication()` her zaman önce gelir.
- Giriş başarılı olunca kullanıcının bilgilerini **claim** olarak cookie'ye ekledim (`NameIdentifier` = kullanıcı Id'si, `Name` = kullanıcı adı). Controller'larda `User.FindFirstValue(ClaimTypes.NameIdentifier)` ile giriş yapan kullanıcının Id'sine ulaştım.
- Rol kontrolünü her istekte veritabanından kullanıcının güncel rolünü okuyarak yaptım. Böylece bir kullanıcının rolü değiştirildiğinde tekrar giriş yapması gerekmeden yeni yetkileri geçerli olur.
- `TodoController` sınıfına `[Authorize]` attribute'u ekledim. Böylece giriş yapmamış biri görev sayfalarına girmeye çalıştığında otomatik olarak giriş sayfasına yönlendiriliyor.
- Bir görevin durumunu değiştirirken yalnızca giriş yapılıp yapılmadığına bakmak yetmiyor; görevin kime ait olduğu da kontrol edilmeli. İlk sürümde bu kontrol yoktu ve giriş yapan herhangi bir kullanıcı, görevin id'sini bilirse başkasının görevini değiştirebiliyordu (bu tür açıklara **IDOR - Insecure Direct Object Reference** deniyor). Düzeltmede listeleme ekranındaki kuralın aynısını uyguladım: SuperAdmin tüm görevleri, Admin kendi departmanındaki görevleri, User ise yalnızca kendi görevlerini değiştirebilir.
- Admin'in yalnızca kendi departmanını görmesi için sorguları `IQueryable` olarak başlatıp role göre `Where` ekledim. `IQueryable` sorgusu `ToList()` ya da `Count()` çağrılana kadar veritabanına gitmez, bu yüzden filtreler adım adım eklenebiliyor.

### 4. Şifre Güvenliği

- Şifreleri düz metin olarak değil, ASP.NET Core'un `PasswordHasher<User>` sınıfıyla hash'leyerek sakladım.
- Girişte `VerifyHashedPassword` ile girilen şifre veritabanındaki hash ile karşılaştırılır.
- Aynı kullanıcı adının iki kez alınmasını iki katmanda engelledim:
  1. **Kodda:** Kayıttan önce `AnyAsync` ile bu kullanıcı adının daha önce alınıp alınmadığını kontrol ediyorum. Kullanıcı adının başındaki ve sonundaki boşlukları da `Trim()` ile siliyorum; böylece `" ali"` ile `"ali"` farklı kullanıcı sayılmıyor.
  2. **Veritabanında:** `Username` sütununa benzersiz (unique) index ekledim. Tek başına koddaki kontrol yetmiyor: kayıt butonuna iki kez hızlıca basılırsa iki istek aynı anda kontrolden geçip ikisi de kaydedilebiliyor. Veritabanındaki index ikinci kaydı reddediyor; ben de bu durumda oluşan `DbUpdateException` hatasını yakalayıp kullanıcıya "Bu kullanıcı adı zaten kullanılıyor" mesajını gösteriyorum.
- Hatalı girişte "kullanıcı bulunamadı" ya da "şifre yanlış" diye ayrı mesajlar yerine tek bir mesaj ("Kullanıcı adı veya şifre hatalı.") gösterdim. Böylece hangi kullanıcı adlarının sistemde kayıtlı olduğu dışarıdan anlaşılamaz.

### 5. ViewModel Kullanımı ve Form Doğrulama

- Formlar için veritabanı modellerini doğrudan kullanmak yerine ayrı **ViewModel** sınıfları oluşturdum (`LoginViewModel`, `RegisterViewModel`, `EditUserViewModel`, `AssignTaskViewModel`). Böylece formda sadece gerekli alanlar bulunur; örneğin `ConfirmPassword` veritabanında tutulmaz ama kayıt formunda gerekir.
- Doğrulama kurallarını **Data Annotation**'larla yazdım:
  - `[Required]` zorunlu alan, `[StringLength]` / `[MinLength]` / `[MaxLength]` uzunluk sınırı
  - `[Compare("Password")]` iki şifrenin aynı olup olmadığını kontrol eder
  - `[Display(Name = "...")]` formda görünen etiket metnini belirler
- Controller'da `ModelState.IsValid` ile kurallara uyulup uyulmadığını kontrol ettim. Özel durumlarda (örneğin kullanıcı adı zaten alınmışsa) `ModelState.AddModelError` ile kendi hata mesajımı ekledim.
- `[ValidateAntiForgeryToken]` ile POST işlemlerini CSRF saldırılarına karşı korudum. Razor'daki `<form>` tag helper'ı gerekli token'ı forma otomatik ekliyor.

### 6. Controller'dan View'a Veri Gönderme

- Asıl veriyi `View(model)` ile, ek verileri (sayılar, açılır liste içerikleri) `ViewBag` ile gönderdim.
- Açılır listeler için `SelectList` kullandım: kullanıcı ve departman seçimlerinde değer olarak `Id`, görünen metin olarak ad kullanılıyor.
- `ViewBag` yalnızca o istek için geçerli. Form hatalı gönderildiğinde sayfayı tekrar gösterirken açılır listeyi yeniden doldurmazsam liste boş geliyordu; bu yüzden POST metodunda da `ViewBag` verilerini tekrar yükledim.
- İşlem sonrası başarı mesajlarını `TempData` ile gösterdim. `TempData` bir sonraki isteğe kadar saklandığı için `RedirectToAction` sonrasında da mesaj kaybolmuyor.

### 7. Hata Yönetimi ve Ortamlar

- `app.Environment.IsDevelopment()` uygulamanın hangi ortamda çalıştığını söyler.
- Geliştirme ortamında değilsek (production):
  - `UseExceptionHandler("/Home/Error")`: Beklenmeyen bir hata olursa kullanıcı hata ayrıntılarını değil, hata sayfasını görür.
  - `UseHsts()`: HTTP Strict Transport Security; tarayıcıya bu siteye her zaman HTTPS ile bağlanmasını söyler ve canlı sistemlerde güvenliği artırır.
- `UseHttpsRedirection()` HTTP ile gelen istekleri HTTPS'e yönlendirir.

### 8. Docker ile Çalıştırma

- **Dockerfile** iki aşamalı (multi-stage build):
  1. `sdk` imajında proje derlenir ve `dotnet publish` ile yayın dosyaları hazırlanır.
  2. Yalnızca çalıştırma için gereken, daha küçük `aspnet` imajına bu dosyalar kopyalanır. Böylece son imajda derleyici ve kaynak kod bulunmaz.
- **docker-compose.yml** ile iki konteyneri birlikte çalıştırdım: `sqlserver` (veritabanı) ve `web` (uygulama).
  - Konteynerler aynı ağda olduğu için uygulama veritabanına `localhost` yerine servis adıyla, yani `Server=sqlserver` ile bağlanıyor.
  - `14333:1433` port eşlemesiyle bilgisayarımdan da `localhost,14333` adresiyle veritabanına bağlanabiliyorum.
  - `volumes` ile veritabanı dosyalarını kalıcı hale getirdim; konteyner silinse bile veriler kaybolmuyor.
  - `depends_on` SQL Server konteynerinin önce başlatılmasını sağlar, ama veritabanının hazır olmasını beklemez. Bu yüzden `EnableRetryOnFailure` ayarı gerekli.
- Şifreyi `docker-compose.yml` içine yazmak yerine `.env` dosyasından okuttum. `.env` dosyası `.gitignore` ile GitHub'a gönderilmiyor, repoda yalnızca örnek dosya (`.env.example`) bulunuyor.
- `.dockerignore` ile `bin/`, `obj/` ve `.env` gibi dosyaların imaja kopyalanmasını engelledim.
- Kullandığım komutlar:
  - `docker compose up --build`: İmajı derleyip konteynerleri başlatır.
  - `docker compose up -d sqlserver`: Yalnızca veritabanını arka planda başlatır.
  - `docker compose down`: Konteynerleri durdurup kaldırır (veriler volume'da kalır).
  - `docker compose down -v`: Volume'u da siler, yani veritabanı sıfırlanır.

---

## Geliştirilebilecek Noktalar

- Rol kontrollerini `[Authorize(Roles = "...")]` attribute'larıyla yapmak
- Uygulama içinden departman ekleme ve ilk SuperAdmin'i otomatik oluşturma (seed data)
- Görev silme ve düzenleme, son tarih ve öncelik alanları
- Çıkış işlemini GET yerine POST isteğiyle yapmak

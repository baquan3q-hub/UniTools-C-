# UniTools - Chuyển database sang Supabase và đưa code lên GitHub

## 1. Codebase hiện tại đang dùng gì?

UniTools là ứng dụng ASP.NET Core MVC:

- Backend: C# / ASP.NET Core MVC.
- Database hiện tại: SQL Server LocalDB.
- ORM: Entity Framework Core.
- Auth: ASP.NET Core Identity.
- DbContext: `Data/ApplicationDbContext.cs`.
- Các bảng nghiệp vụ chính:
  - `GpaProfiles`
  - `PlannedCourses`
  - `StudyNotes`
  - `TrainingSemesters`
  - `TrainingCriteria`
- Các bảng đăng nhập là bảng mặc định của ASP.NET Identity:
  - `AspNetUsers`
  - `AspNetRoles`
  - `AspNetUserClaims`
  - `AspNetUserLogins`
  - `AspNetUserRoles`
  - `AspNetUserTokens`
  - `AspNetRoleClaims`

File SQL đã tạo:

```text
database/supabase_schema.sql
```

File cấu hình mẫu Supabase đã tạo:

```text
appsettings.Supabase.example.json
.env.supabase.example
```

SQL này dùng Supabase như PostgreSQL database cho ASP.NET Core Identity hiện tại. Nó không dùng Supabase Auth.

## 2. Tạo database trên Supabase

1. Vào Supabase, tạo project mới.
2. Mở `SQL Editor`.
3. Copy toàn bộ nội dung file:

```text
database/supabase_schema.sql
```

4. Paste vào SQL Editor và chạy.
5. Kiểm tra mục `Table Editor`, bạn sẽ thấy các bảng `AspNet...` và các bảng `GpaProfiles`, `PlannedCourses`, `StudyNotes`, `TrainingSemesters`, `TrainingCriteria`.

## 3. Kết nối ASP.NET Core với Supabase PostgreSQL

Project hiện tại đang dùng package SQL Server:

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.3" />
```

Để chạy trực tiếp với Supabase PostgreSQL, cần thêm provider PostgreSQL:

```powershell
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

Sau đó đổi trong `Program.cs` từ:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
```

thành:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
```

Và thêm using:

```csharp
using Npgsql.EntityFrameworkCore.PostgreSQL;
```

Nếu IDE báo using này không cần thiết thì có thể xóa, vì extension `UseNpgsql` thường tự nhận qua package.

## 4. Connection string Supabase

Trong production không nên lưu password database vào GitHub. Dùng biến môi trường:

```text
ConnectionStrings__DefaultConnection
```

Bạn có thể copy file mẫu:

```powershell
copy .env.supabase.example .env.local
```

Sau đó điền key thật vào `.env.local`. File `.env.local` đã được ignore, không commit lên GitHub.

Ví dụ connection string dạng PostgreSQL:

```text
Host=YOUR_SUPABASE_HOST;Port=5432;Database=postgres;Username=postgres;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true
```

Nếu dùng Supabase pooler, lấy connection string ở:

```text
Supabase Dashboard -> Project Settings -> Database -> Connection string
```

## 5. Lưu ý về `Database.Migrate()`

Trong `Program.cs` hiện có:

```csharp
dbContext.Database.Migrate();
```

Vì project chưa có migrations, nếu bạn đã chạy `database/supabase_schema.sql` thủ công thì database đã có bảng. Có thể giữ dòng này, nhưng cách sạch hơn khi deploy production là:

- Hoặc tạo EF migrations chính thức cho PostgreSQL.
- Hoặc bỏ auto migrate ở production và quản lý schema bằng SQL file.

Gợi ý an toàn:

```csharp
if (app.Environment.IsDevelopment())
{
    dbContext.Database.Migrate();
}
```

## 6. Đưa code lên GitHub

Nếu repo chưa có git:

```powershell
git init
git add .
git commit -m "Prepare Supabase schema and deployment docs"
```

Tạo repository mới trên GitHub, sau đó:

```powershell
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git
git push -u origin main
```

Nếu repo đã có git:

```powershell
git status
git add database/supabase_schema.sql docs/SUPABASE_GITHUB_DEPLOY.md
git commit -m "Add Supabase PostgreSQL schema"
git push
```

## 7. GitHub không phải nơi host app ASP.NET Core MVC

GitHub dùng để lưu source code. GitHub Pages không chạy được ASP.NET Core MVC server.

Để deploy web, nên dùng một nền tảng chạy .NET backend, ví dụ:

- Render
- Railway
- Azure App Service
- Fly.io
- VPS riêng

Các bước chung khi deploy:

1. Push code lên GitHub.
2. Tạo service trên nền tảng deploy.
3. Trỏ service tới GitHub repo.
4. Set environment variable:

```text
ConnectionStrings__DefaultConnection=Supabase PostgreSQL connection string
ASPNETCORE_ENVIRONMENT=Production
```

5. Build command thường là:

```powershell
dotnet publish -c Release
```

6. Start command thường là:

```powershell
dotnet UniTools.dll
```

## 8. Việc cần làm tiếp theo nếu muốn chạy Supabase thật

Checklist:

- Chạy `database/supabase_schema.sql` trên Supabase.
- Thêm package `Npgsql.EntityFrameworkCore.PostgreSQL`.
- Đổi `UseSqlServer` sang `UseNpgsql`.
- Đặt connection string bằng biến môi trường, không commit password.
- Build lại project.
- Push code lên GitHub.
- Deploy lên host .NET.

# Vì sao UniTools deploy lên Vercel bị lỗi?

## Kết luận ngắn

UniTools hiện là ứng dụng **ASP.NET Core MVC chạy bằng .NET**, không phải app Node.js/Next.js.

Vercel phù hợp với frontend/static site và serverless functions theo các runtime họ hỗ trợ như Node.js, Bun, Python, Rust, Go, Ruby, Wasm, Edge. Vercel không phải host phù hợp cho một ứng dụng ASP.NET Core MVC full server dùng `Controller`, `Razor View`, `Identity`, `Entity Framework Core` như UniTools.

Ảnh cấu hình Vercel của bạn đang cho thấy runtime là:

```text
Node.js Version 24.x
```

Trong khi project cần:

```text
dotnet / ASP.NET Core runtime
```

Vì vậy lỗi deploy không phải do UI setting, mà do **sai nền tảng deploy**.

## Nguyên nhân kỹ thuật

Project có file:

```text
UniTools.csproj
```

và target:

```xml
<TargetFramework>net10.0</TargetFramework>
```

App khởi động bằng:

```csharp
app.MapControllerRoute(...)
app.MapRazorPages()
app.Run()
```

Điều này yêu cầu một process .NET chạy liên tục để nhận request HTTP.

Vercel không chạy Docker container trực tiếp và không cung cấp runtime ASP.NET Core chính thức cho dạng app này. Vì vậy Vercel sẽ cố build theo hướng Node/static framework, dẫn tới fail.

## Vì sao không nên cố sửa bằng `vercel.json`?

Có thể tìm thấy một số community runtime cũ cho .NET trên Vercel, nhưng không phù hợp cho production:

- Không ổn định với ASP.NET Core MVC full app.
- Không phù hợp với Identity + EF Core + database connection lâu dài.
- Không chạy đúng mô hình web server liên tục như `dotnet UniTools.dll`.
- Dễ lỗi build/runtime và khó debug.

## Hướng deploy đúng

Giữ GitHub + Supabase, nhưng đổi nơi host app sang nền tảng chạy được .NET/Docker:

- Render
- Railway
- Fly.io
- Azure App Service
- VPS riêng

Repo đã được thêm file:

```text
Dockerfile
render.yaml
```

Bạn có thể deploy bằng Render theo Docker.

## Deploy lên Render

1. Push code lên GitHub.
2. Vào Render.
3. Chọn `New` -> `Web Service`.
4. Chọn GitHub repo UniTools.
5. Runtime chọn `Docker`.
6. Render sẽ tự đọc `Dockerfile`.
7. Thêm environment variable:

```text
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=Host=db.xlqrrtazefqybkkqnpiz.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=MAT_KHAU_DB;SSL Mode=Require;Trust Server Certificate=true
```

8. Deploy.

## Nếu vẫn muốn dùng Vercel

Chỉ nên dùng Vercel cho frontend riêng, ví dụ Next.js/React.

Khi đó kiến trúc phải đổi thành:

```text
Vercel frontend
-> gọi API backend .NET host ở Render/Azure/Railway
-> backend dùng Supabase PostgreSQL
```

Đây là refactor lớn, không phải sửa build setting là xong.

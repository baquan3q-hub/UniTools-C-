# 🎓 UniTools

**Bộ công cụ hỗ trợ học tập dành cho sinh viên đại học** — được xây dựng bằng ASP.NET Core MVC (.NET 10) với giao diện tiếng Việt.

UniTools tập hợp các tiện ích thiết yếu giúp sinh viên quản lý điểm số, lập kế hoạch học tập và theo dõi quá trình rèn luyện trong một ứng dụng web duy nhất.

---

## ✨ Tính năng chính

### 📊 Tính điểm & GPA
- **Tính điểm học phần** — Nhập điểm thành phần (chuyên cần, giữa kỳ, cuối kỳ…) và tự động quy đổi sang thang điểm chữ VNU & hệ 4.
- **Tính GPA học kỳ** — Tính GPA trung bình của một học kỳ dựa trên điểm và tín chỉ từng môn.
- **Tính GPA tích lũy** — Dự đoán GPA tích lũy mới sau khi thêm các môn học mới.
- **Tính GPA kỳ vọng** — Tính GPA cần đạt ở các tín chỉ còn lại để đạt mục tiêu GPA tốt nghiệp.

### 🎯 Hồ sơ GPA
- Lưu trữ GPA hiện tại, tín chỉ đã tích lũy, mục tiêu GPA và xếp loại mong muốn.
- Dữ liệu GPA được liên kết với các module khác (Dashboard, Kế hoạch môn học).

### 📅 Kế hoạch môn học
- Thêm/sửa/xóa các môn học dự kiến với thông tin: tín chỉ, điểm kỳ vọng, độ khó, trạng thái.
- Dự đoán GPA tích lũy nếu đạt điểm kỳ vọng.

### 📝 Ghi chú học tập
- Tạo, chỉnh sửa và quản lý ghi chú cá nhân.
- Hỗ trợ gắn tag, ghim ghi chú quan trọng và tìm kiếm nhanh.

### 🏅 Điểm rèn luyện
- Quản lý các tiêu chí rèn luyện theo từng học kỳ.
- Đánh dấu hoàn thành và đính kèm minh chứng (Google Drive / Google Docs).
- Thêm/sửa/xóa học kỳ linh hoạt.

### 💰 Tính học phí
- Tính nhanh học phí dựa trên số tín chỉ, đơn giá và phần trăm miễn giảm.

### 🔧 Công cụ lập trình
- Kiểm tra số nguyên tố
- Tính giai thừa (n!)
- Giải phương trình bậc 1 & bậc 2
- Tính chu vi & diện tích hình học (vuông, chữ nhật, tròn, tam giác)
- Tìm ƯCLN & BCNN
- Sắp xếp dãy số

### 📈 Dashboard tổng quan
- Hiển thị tổng hợp: GPA hiện tại, tiến độ mục tiêu, số môn sắp học, ghi chú.

---

## 🛠️ Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Ngôn ngữ | C# |
| Database | PostgreSQL (Supabase) |
| ORM | Entity Framework Core 10 + Npgsql |
| Authentication | ASP.NET Core Identity |
| Frontend | Razor Views, Bootstrap, jQuery |
| Containerization | Docker |
| Deployment | Render / Docker-capable host |

---

## 🚀 Bắt đầu nhanh

### Yêu cầu
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL (hoặc tài khoản [Supabase](https://supabase.com))

### Cài đặt

```bash
# Clone repository
git clone https://github.com/baquan3q-hub/UniTools-C-.git
cd UniTools-C-

# Tạo file cấu hình môi trường
cp .env.supabase.example .env.local
```

Cập nhật `.env.local` với connection string PostgreSQL của bạn:

```env
ConnectionStrings__DefaultConnection="Host=...;Port=5432;Database=postgres;Username=postgres;Password=...;SSL Mode=Require;Trust Server Certificate=true"
```

### Chạy ứng dụng

```bash
dotnet restore
dotnet run
```

Truy cập: `https://localhost:5001` hoặc `http://localhost:5000`

### Chạy với Docker

```bash
docker build -t unitools .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="..." unitools
```

---

## 📁 Cấu trúc dự án

```
UniTools/
├── Controllers/          # Các controller xử lý logic
│   ├── DashboardController.cs
│   ├── GradeController.cs
│   ├── GpaProfileController.cs
│   ├── PlannedCourseController.cs
│   ├── StudyNoteController.cs
│   ├── TrainingPointController.cs
│   ├── TuitionController.cs
│   ├── ProgrammingToolsController.cs
│   └── HomeController.cs
├── Models/               # Data models & ViewModels
├── Views/                # Razor views (UI)
├── Data/                 # DbContext & Migrations
├── ModelBinders/         # Custom model binders
├── Areas/Identity/       # ASP.NET Identity (Auth)
├── wwwroot/              # Static files (CSS, JS, images)
├── database/             # SQL schema
├── Program.cs            # Entry point & middleware
├── Dockerfile            # Docker deployment
└── render.yaml           # Render.com config
```

---

## 🤝 Đóng góp

Mọi đóng góp đều được hoan nghênh! Hãy tạo Issue hoặc Pull Request nếu bạn muốn cải thiện UniTools.

---

## 📄 License

Dự án này được phát triển cho mục đích học tập.

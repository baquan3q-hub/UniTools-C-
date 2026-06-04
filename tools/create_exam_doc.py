# -*- coding: utf-8 -*-
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor


OUT = Path(__file__).resolve().parents[1] / "Tai lieu on thi CSharp - UniTools.docx"


def set_font(style, name="Arial", size=10.5, bold=False, color="0F172A"):
    style.font.name = name
    style._element.rPr.rFonts.set(qn("w:eastAsia"), name)
    style.font.size = Pt(size)
    style.font.bold = bold
    style.font.color.rgb = RGBColor.from_string(color)


def shade_paragraph(paragraph, fill="F3F7F6"):
    p_pr = paragraph._p.get_or_add_pPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:fill"), fill)
    p_pr.append(shd)


def add_code(doc, text):
    p = doc.add_paragraph(style="CodeBlock")
    shade_paragraph(p)
    p.paragraph_format.left_indent = Inches(0.15)
    p.paragraph_format.right_indent = Inches(0.15)
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after = Pt(8)
    p.add_run(text)


def add_section(doc, title, paragraphs):
    doc.add_heading(title, level=1)
    for paragraph in paragraphs:
        doc.add_paragraph(paragraph)


def main():
    doc = Document()
    section = doc.sections[0]
    section.top_margin = Inches(0.65)
    section.bottom_margin = Inches(0.65)
    section.left_margin = Inches(0.75)
    section.right_margin = Inches(0.75)

    styles = doc.styles
    set_font(styles["Normal"])
    set_font(styles["Title"], size=24, bold=True)
    set_font(styles["Heading 1"], size=16, bold=True, color="0F5F50")
    set_font(styles["Heading 2"], size=13, bold=True)
    set_font(styles["Heading 3"], size=11, bold=True, color="0F5F50")
    code_style = styles.add_style("CodeBlock", 1)
    set_font(code_style, name="Consolas", size=9)

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run("UNI TOOLS")
    r.bold = True
    r.font.size = Pt(12)
    r.font.color.rgb = RGBColor.from_string("0F5F50")

    title = doc.add_paragraph(style="Title")
    title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    title.add_run("Tài liệu ôn thi C#\nqua dự án UniTools")

    sub = doc.add_paragraph()
    sub.alignment = WD_ALIGN_PARAGRAPH.CENTER
    sub.add_run(
        "Trọng tâm: ASP.NET Core MVC, Controller, Model, Entity Framework Core, "
        "Identity, LINQ và thuật toán C#"
    )

    note = doc.add_paragraph()
    note.alignment = WD_ALIGN_PARAGRAPH.CENTER
    note.add_run("Dùng để trình bày logic dự án và ôn kiến thức code C# trước khi thi.").italic = True

    doc.add_heading("Agenda học và trình bày", level=1)
    agenda = [
        "Kiến trúc tổng thể ASP.NET Core MVC của UniTools",
        "Luồng request: Browser -> Route -> Controller -> Model/DbContext -> View",
        "Cấu hình ứng dụng trong Program.cs",
        "Model, ViewModel, Entity và DbContext",
        "Controller, Action GET/POST và validation",
        "Entity Framework Core CRUD",
        "Identity, đăng nhập và phân quyền theo UserId",
        "Luồng tính GPA chuẩn VNU",
        "Luồng tính học phí",
        "Các thuật toán C# trong ProgrammingTools",
        "Câu trả lời mẫu khi thầy cô hỏi",
        "Checklist ôn thi nhanh",
    ]
    for item in agenda:
        doc.add_paragraph(item, style="List Number")

    add_section(
        doc,
        "1. Kiến trúc tổng thể",
        [
            "UniTools là website ASP.NET Core MVC. MVC gồm Model, View, Controller. "
            "Controller nhận request và xử lý logic C#; Model chứa dữ liệu; View Razor render HTML trả về trình duyệt.",
            "Các thư mục quan trọng: Controllers chứa logic request, Models chứa class dữ liệu, "
            "Views chứa Razor UI, Data chứa ApplicationDbContext, Program.cs cấu hình app.",
        ],
    )

    add_section(
        doc,
        "2. Luồng request trong web",
        [
            "Khi người dùng truy cập /Grade, route mặc định điều hướng tới GradeController.Index. "
            "Nếu là GET thì trả form; nếu là POST thì nhận dữ liệu form, tính toán và trả lại View kèm kết quả.",
            "Luồng chuẩn: Browser -> Routing Middleware -> Controller Action -> xử lý Model/DbContext -> return View(model) -> Razor render HTML.",
        ],
    )

    add_section(
        doc,
        "3. Program.cs cần nắm",
        [
            "Program.cs là điểm khởi động ứng dụng. File này đăng ký service, database, Identity, MVC, middleware và route.",
            "AddDbContext đăng ký ApplicationDbContext vào Dependency Injection. AddDefaultIdentity cấu hình đăng nhập. "
            "AddControllersWithViews bật MVC. UseAuthentication và UseAuthorization xử lý xác thực/phân quyền.",
        ],
    )
    add_code(
        doc,
        """var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");""",
    )

    doc.add_heading("4. Model, ViewModel và Entity", level=1)
    doc.add_paragraph(
        "Model là class C# mô tả dữ liệu. ViewModel là model chuyên phục vụ một màn hình/form. "
        "Entity là model được EF Core ánh xạ xuống bảng database."
    )
    doc.add_paragraph(
        "Ví dụ GradeCalculatorViewModel không nhất thiết là bảng database; nó gom dữ liệu form tính điểm và kết quả hiển thị."
    )
    add_code(
        doc,
        """public class GradeCalculatorViewModel
{
    public string CalculationType { get; set; } = "HocPhan";
    public List<GradeComponentInput> Components { get; set; } = new();
    public List<CourseGradeInput> Courses { get; set; } = new();
    public double CurrentGpa { get; set; }
    public int CompletedCredits { get; set; }
    public bool HasResult { get; set; }
}""",
    )

    doc.add_heading("5. ApplicationDbContext và EF Core", level=1)
    doc.add_paragraph(
        "ApplicationDbContext kế thừa IdentityDbContext, nên database vừa có bảng user của Identity, vừa có bảng riêng của UniTools."
    )
    add_code(
        doc,
        """public class ApplicationDbContext : IdentityDbContext
{
    public DbSet<GpaProfile> GpaProfiles { get; set; }
    public DbSet<PlannedCourse> PlannedCourses { get; set; }
    public DbSet<StudyNote> StudyNotes { get; set; }
    public DbSet<TrainingCriterion> TrainingCriteria { get; set; }
    public DbSet<TrainingSemester> TrainingSemesters { get; set; }
}""",
    )
    doc.add_paragraph("DbSet<T> đại diện cho một bảng. EF Core dùng LINQ để query, thêm, sửa, xóa dữ liệu.")

    doc.add_heading("6. Controller và Action Method", level=1)
    doc.add_paragraph("Controller là class kế thừa Controller. Action trả về IActionResult. GET hiển thị form, POST nhận dữ liệu form.")
    add_code(
        doc,
        """public IActionResult Index()
{
    return View(CreateDefaultModel());
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Index(GradeCalculatorViewModel model)
{
    EnsureRows(model);
    CalculateCourseGrade(model);
    return View(model);
}""",
    )
    doc.add_paragraph("ValidateAntiForgeryToken giúp chống request giả mạo khi submit form.")

    doc.add_heading("7. Luồng tính GPA chuẩn VNU", level=1)
    doc.add_paragraph(
        "GradeController có 4 chế độ: điểm học phần, GPA học kỳ, GPA tích lũy và GPA kỳ vọng. "
        "Code dùng if/else để chọn hàm xử lý theo CalculationType."
    )
    add_code(
        doc,
        """if (model.CalculationType == "HocPhan")
    CalculateCourseGrade(model);
else if (model.CalculationType == "HocKy")
    CalculateSemesterGpa(model);
else if (model.CalculationType == "TichLuy")
    CalculateCumulativeGpa(model);
else if (model.CalculationType == "KyVong")
    CalculateTargetGpa(model);""",
    )

    doc.add_heading("7.1. Tính điểm học phần", level=2)
    doc.add_paragraph(
        "Công thức: điểm cuối = tổng(điểm thành phần * phần trăm / 100). "
        "Trước khi tính, code kiểm tra tổng phần trăm phải bằng 100 và điểm nằm trong khoảng 0-10."
    )
    add_code(
        doc,
        """double finalScore = validComponents.Sum(x => x.Score * x.Percent / 100);
double roundedScore = RoundVnuScore(finalScore);
var vnuGrade = ConvertToVnuGrade(roundedScore);""",
    )

    doc.add_heading("7.2. Quy đổi VNU", level=2)
    rows = [
        ("9.0 - 10.0", "A+", "4.0"),
        ("8.5 - 8.9", "A", "3.7"),
        ("8.0 - 8.4", "B+", "3.5"),
        ("7.0 - 7.9", "B", "3.0"),
        ("6.5 - 6.9", "C+", "2.5"),
        ("5.5 - 6.4", "C", "2.0"),
        ("5.0 - 5.4", "D+", "1.5"),
        ("4.0 - 4.9", "D", "1.0"),
        ("Dưới 4.0", "F", "0"),
    ]
    table = doc.add_table(rows=1, cols=3)
    table.style = "Table Grid"
    header = table.rows[0].cells
    header[0].text = "Thang điểm 10"
    header[1].text = "Điểm chữ"
    header[2].text = "Điểm hệ 4"
    for score, letter, grade in rows:
        cells = table.add_row().cells
        cells[0].text = score
        cells[1].text = letter
        cells[2].text = grade

    doc.add_paragraph("Hàm ConvertToVnuGrade trả về tuple gồm điểm chữ và điểm hệ 4.")
    add_code(
        doc,
        """private (string Letter, double Grade4) ConvertToVnuGrade(double score)
{
    if (score >= 9.0) return ("A+", 4.0);
    if (score >= 8.5) return ("A", 3.7);
    if (score >= 8.0) return ("B+", 3.5);
    if (score >= 7.0) return ("B", 3.0);
    if (score >= 6.5) return ("C+", 2.5);
    if (score >= 5.5) return ("C", 2.0);
    if (score >= 5.0) return ("D+", 1.5);
    if (score >= 4.0) return ("D", 1.0);
    return ("F", 0);
}""",
    )

    doc.add_heading("7.3. GPA học kỳ", level=2)
    doc.add_paragraph(
        "Người dùng nhập điểm hệ 10 cho từng môn. Code quy đổi từng môn sang hệ 4 rồi tính trung bình có trọng số theo tín chỉ."
    )
    add_code(
        doc,
        """double semesterGpa =
    validCourses.Sum(x => ConvertToVnuGrade(RoundVnuScore(x.Grade10)).Grade4 * x.Credits)
    / totalCredits;""",
    )

    doc.add_heading("7.4. GPA tích lũy", level=2)
    doc.add_paragraph("GPA tích lũy mới kết hợp GPA hiện tại với điểm các môn mới.")
    add_code(
        doc,
        """double newGpa =
    ((model.CurrentGpa * model.CompletedCredits) +
    validCourses.Sum(x => ConvertToVnuGrade(RoundVnuScore(x.Grade10)).Grade4 * x.Credits))
    / totalCreditsAfter;""",
    )

    doc.add_heading("7.5. GPA kỳ vọng", level=2)
    doc.add_paragraph("Công thức tính GPA trung bình cần đạt ở phần tín chỉ còn lại để đạt mục tiêu toàn khóa.")
    add_code(
        doc,
        """double requiredGpa =
    ((model.TargetGpa * model.TotalCredits) -
    (model.CurrentGpa * model.CompletedCredits))
    / remainingCredits;""",
    )

    doc.add_heading("8. Luồng tính học phí", level=1)
    doc.add_paragraph("TuitionController nhận số tín chỉ, đơn giá tín chỉ và phần trăm miễn giảm. Code validation trước, sau đó tính tổng tiền.")
    add_code(
        doc,
        """model.TotalBeforeDiscount = model.Credits * model.PricePerCredit;
model.DiscountAmount = model.TotalBeforeDiscount * model.DiscountPercent / 100;
model.FinalAmount = model.TotalBeforeDiscount - model.DiscountAmount;""",
    )

    doc.add_heading("9. CRUD với Entity Framework Core", level=1)
    crud = [
        ("Create", "_context.StudyNotes.Add(note);\n_context.SaveChanges();"),
        ("Read", "_context.StudyNotes.Where(x => x.UserId == userId).ToList();"),
        ("Update", "existingNote.Title = note.Title;\nexistingNote.UpdatedAt = DateTime.Now;\n_context.SaveChanges();"),
        ("Delete", "_context.StudyNotes.Remove(note);\n_context.SaveChanges();"),
    ]
    for title, code in crud:
        doc.add_heading(title, level=2)
        add_code(doc, code)
    doc.add_paragraph("SaveChanges() là lệnh ghi thay đổi thật sự xuống database.")

    doc.add_heading("10. Identity và phân quyền", level=1)
    doc.add_paragraph("Các controller cá nhân như Dashboard, StudyNote, PlannedCourse dùng [Authorize], nghĩa là phải đăng nhập mới truy cập được.")
    add_code(
        doc,
        """[Authorize]
public class DashboardController : Controller
{
    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}""",
    )
    doc.add_paragraph("Mọi query đều lọc theo UserId để người dùng chỉ thấy dữ liệu của chính họ.")
    add_code(
        doc,
        """var notes = _context.StudyNotes
    .Where(x => x.UserId == userId)
    .ToList();""",
    )

    doc.add_heading("11. Thuật toán C# trong ProgrammingTools", level=1)
    algos = [
        (
            "Số nguyên tố",
            "Chỉ cần kiểm tra tới căn bậc hai. Dùng toán tử % để kiểm tra chia hết.",
            "for (int i = 2; i <= Math.Sqrt(number); i++)\n{\n    if (number % i == 0) divisors.Add(i);\n}",
        ),
        (
            "Giai thừa",
            "Dùng vòng lặp for. BigInteger tránh tràn số khi kết quả lớn.",
            "BigInteger result = 1;\nfor (int i = 1; i <= n; i++)\n{\n    result *= i;\n}",
        ),
        ("Phương trình bậc hai", "Delta < 0 vô nghiệm thực, bằng 0 nghiệm kép, lớn hơn 0 có hai nghiệm.", "double delta = b * b - 4 * a * c;"),
        (
            "ƯCLN Euclid",
            "Thuật toán Euclid lặp tới khi số dư bằng 0.",
            "while (b != 0)\n{\n    int r = a % b;\n    a = b;\n    b = r;\n}\nreturn a;",
        ),
        ("Sắp xếp", "Dùng LINQ để sắp xếp tăng/giảm.", "list.OrderBy(x => x);\nlist.OrderByDescending(x => x);"),
    ]
    for title, explanation, code in algos:
        doc.add_heading(title, level=2)
        doc.add_paragraph(explanation)
        add_code(doc, code)

    doc.add_heading("12. Dashboard và dự báo GPA", level=1)
    doc.add_paragraph(
        "DashboardController lấy hồ sơ GPA, môn học sắp tới và ghi chú của user. "
        "Sau đó tính số tín chỉ sắp học, GPA học kỳ dự kiến và GPA tích lũy dự kiến."
    )
    add_code(
        doc,
        """double expectedSemesterGpa = totalUpcomingCredits > 0
    ? upcomingCourses.Sum(x => x.ExpectedGrade4 * x.Credits) / totalUpcomingCredits
    : 0.0;

double predictedCumulativeGpa =
    ((gpaProfile.CurrentGpa * gpaProfile.CompletedCredits) +
    (expectedSemesterGpa * totalUpcomingCredits))
    / (gpaProfile.CompletedCredits + totalUpcomingCredits);""",
    )

    doc.add_heading("13. Câu trả lời mẫu khi thi", level=1)
    qa = [
        (
            "Web của em dùng kiến trúc gì?",
            "Web dùng ASP.NET Core MVC. Controller nhận request, Model chứa dữ liệu, View Razor hiển thị HTML. "
            "Dữ liệu được lưu bằng Entity Framework Core qua ApplicationDbContext.",
        ),
        (
            "Em tính GPA như thế nào?",
            "Em cho người dùng nhập điểm hệ 10 và số tín chỉ. Controller kiểm tra dữ liệu, làm tròn điểm hệ 10, "
            "quy đổi sang điểm chữ và điểm hệ 4 theo thang VNU. GPA là trung bình có trọng số: tổng điểm hệ 4 nhân tín chỉ chia tổng tín chỉ.",
        ),
        ("EF Core trong project dùng để làm gì?", "EF Core ánh xạ class C# thành bảng database. Em dùng DbSet để query bằng LINQ và dùng SaveChanges để lưu thay đổi."),
        ("Vì sao phải lọc UserId?", "Vì mỗi user chỉ được xem và sửa dữ liệu của chính mình. Lọc UserId giúp bảo mật dữ liệu cá nhân."),
        ("POST action khác GET action thế nào?", "GET hiển thị form hoặc danh sách. POST nhận dữ liệu form, validate, xử lý rồi lưu hoặc trả kết quả."),
    ]
    for question, answer in qa:
        doc.add_heading(question, level=2)
        doc.add_paragraph(answer)

    doc.add_heading("14. Checklist ôn thi C# nhanh", level=1)
    checklist = [
        "class, object, property { get; set; }",
        "List<T>, string?, double?, tuple",
        "if/else, for, while, foreach, try/catch",
        "LINQ: Where, Any, Sum, Count, FirstOrDefault, OrderBy, ToList",
        "Math.Sqrt, Math.Abs, Math.Round, Math.Clamp",
        "MVC: Controller, Action, Model, View, ViewBag, TempData",
        "EF Core: DbContext, DbSet, Add, Remove, SaveChanges",
        "Identity: [Authorize], UserId, ClaimTypes.NameIdentifier",
        "Validation dữ liệu đầu vào",
        "Công thức GPA có trọng số theo tín chỉ",
    ]
    for item in checklist:
        doc.add_paragraph(item, style="List Bullet")

    for doc_section in doc.sections:
        footer = doc_section.footer.paragraphs[0]
        footer.text = "UniTools - Tài liệu ôn thi C# | ASP.NET Core MVC"
        footer.alignment = WD_ALIGN_PARAGRAPH.CENTER

    doc.save(OUT)
    print(OUT)


if __name__ == "__main__":
    main()

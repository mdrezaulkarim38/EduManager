using EduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduManager.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<Accountant> Accountants => Set<Accountant>();
        public DbSet<OfficeAssistant> OfficeAssistants => Set<OfficeAssistant>();
        public DbSet<SchoolClass> Classes => Set<SchoolClass>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<TuitionFee> TuitionFees => Set<TuitionFee>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<Admission> Admissions => Set<Admission>();
        public DbSet<ClassRoutine> ClassRoutines => Set<ClassRoutine>();
        public DbSet<Exam> Exams => Set<Exam>();
        public DbSet<Result> Results => Set<Result>();
        public DbSet<Guardian> Guardians => Set<Guardian>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Notice> Notices => Set<Notice>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Assignment> Assignments => Set<Assignment>();
        public DbSet<AssignmentSubmission> AssignmentSubmissions => Set<AssignmentSubmission>();
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<Certificate> Certificates => Set<Certificate>();
        public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
        public DbSet<Institution> Institutions => Set<Institution>();
        public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<AcademicProgram> AcademicPrograms => Set<AcademicProgram>();
        public DbSet<AcademicTerm> AcademicTerms => Set<AcademicTerm>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<CourseEnrollment> CourseEnrollments => Set<CourseEnrollment>();
        public DbSet<GradingScheme> GradingSchemes => Set<GradingScheme>();
        public DbSet<SemesterResult> SemesterResults => Set<SemesterResult>();
        public DbSet<Batch> Batches => Set<Batch>();
        public DbSet<BatchFeePlan> BatchFeePlans => Set<BatchFeePlan>();
        public DbSet<MockTest> MockTests => Set<MockTest>();
        public DbSet<MockTestResult> MockTestResults => Set<MockTestResult>();
        public DbSet<BatchRoutine> BatchRoutines => Set<BatchRoutine>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Email).HasMaxLength(200);
                entity.Property(u => u.FullName).HasMaxLength(200);
                entity.Property(u => u.PasswordHash).HasMaxLength(500);
                entity.Property(u => u.Phone).HasMaxLength(20);
                entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(50);

                entity.HasOne(u => u.Institution)
                    .WithMany()
                    .HasForeignKey(u => u.InstitutionId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasOne(s => s.User)
                    .WithOne(u => u.Student)
                    .HasForeignKey<Student>(s => s.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.SchoolClass)
                    .WithMany(c => c.Students)
                    .HasForeignKey(s => s.ClassId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Institution>(entity =>
            {
                entity.Property(i => i.Name).HasMaxLength(200).IsRequired();
                entity.Property(i => i.Address).HasMaxLength(500);
                entity.Property(i => i.Phone).HasMaxLength(20);
                entity.Property(i => i.Email).HasMaxLength(200);
                entity.Property(i => i.Website).HasMaxLength(200);
                entity.Property(i => i.LogoPath).HasMaxLength(500);
                entity.Property(i => i.Type).HasConversion<string>().HasMaxLength(50);

                entity.HasOne(i => i.CurrentAcademicYear)
                    .WithMany()
                    .HasForeignKey(i => i.CurrentAcademicYearId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<AcademicYear>(entity =>
            {
                entity.HasIndex(a => a.Name).IsUnique();
                entity.Property(a => a.Name).HasMaxLength(100).IsRequired();
                entity.Property(a => a.Description).HasMaxLength(300);
            });

            modelBuilder.Entity<SchoolClass>(entity =>
            {
                entity.Property(c => c.Name).HasMaxLength(150).IsRequired();
                entity.Property(c => c.Section).HasMaxLength(50);
                entity.Property(c => c.Description).HasMaxLength(500);

                entity.HasOne(c => c.AcademicYear)
                    .WithMany()
                    .HasForeignKey(c => c.AcademicYearId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.HasOne(t => t.User)
                    .WithOne(u => u.Teacher)
                    .HasForeignKey<Teacher>(t => t.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Accountant>(entity =>
            {
                entity.HasOne(a => a.User)
                    .WithOne(u => u.Accountant)
                    .HasForeignKey<Accountant>(a => a.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OfficeAssistant>(entity =>
            {
                entity.HasOne(o => o.User)
                    .WithOne(u => u.OfficeAssistant)
                    .HasForeignKey<OfficeAssistant>(o => o.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(p => p.Student)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(p => p.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.CollectedBy)
                    .WithMany(a => a.CollectedPayments)
                    .HasForeignKey(p => p.CollectedById)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<TuitionFee>(entity =>
            {
                entity.HasOne(t => t.Student)
                    .WithMany()
                    .HasForeignKey(t => t.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasOne(a => a.Student)
                    .WithMany(s => s.Attendances)
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasOne(s => s.SchoolClass)
                    .WithMany(c => c.Subjects)
                    .HasForeignKey(s => s.ClassId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(s => s.Teacher)
                    .WithMany(t => t.Subjects)
                    .HasForeignKey(s => s.TeacherId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Admission>(entity =>
            {
                entity.HasOne(a => a.Class)
                    .WithMany()
                    .HasForeignKey(a => a.ClassId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(a => a.Student)
                    .WithMany()
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<ClassRoutine>(entity =>
            {
                entity.HasOne(r => r.Class)
                    .WithMany()
                    .HasForeignKey(r => r.ClassId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Subject)
                    .WithMany()
                    .HasForeignKey(r => r.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(r => r.Teacher)
                    .WithMany()
                    .HasForeignKey(r => r.TeacherId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Exam>(entity =>
            {
                entity.HasOne(e => e.Class)
                    .WithMany()
                    .HasForeignKey(e => e.ClassId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Subject)
                    .WithMany()
                    .HasForeignKey(e => e.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Result>(entity =>
            {
                entity.HasOne(r => r.Student)
                    .WithMany(s => s.Results)
                    .HasForeignKey(r => r.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Exam)
                    .WithMany(e => e.Results)
                    .HasForeignKey(r => r.ExamId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(r => new { r.StudentId, r.ExamId }).IsUnique();
            });

            modelBuilder.Entity<Guardian>(entity =>
            {
                entity.HasOne(g => g.Student)
                    .WithMany(s => s.Guardians)
                    .HasForeignKey(g => g.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasOne(m => m.Sender)
                    .WithMany()
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Receiver)
                    .WithMany()
                    .HasForeignKey(m => m.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.RelatedStudent)
                    .WithMany()
                    .HasForeignKey(m => m.RelatedStudentId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Notice>(entity =>
            {
                entity.HasOne(n => n.Author)
                    .WithMany()
                    .HasForeignKey(n => n.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasOne(e => e.Organizer)
                    .WithMany()
                    .HasForeignKey(e => e.OrganizerId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Assignment>(entity =>
            {
                entity.HasOne(a => a.Subject)
                    .WithMany()
                    .HasForeignKey(a => a.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(a => a.Class)
                    .WithMany()
                    .HasForeignKey(a => a.ClassId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(a => a.Teacher)
                    .WithMany()
                    .HasForeignKey(a => a.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AssignmentSubmission>(entity =>
            {
                entity.HasOne(s => s.Assignment)
                    .WithMany(a => a.Submissions)
                    .HasForeignKey(s => s.AssignmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Student)
                    .WithMany(s => s.AssignmentSubmissions)
                    .HasForeignKey(s => s.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Expense>(entity =>
            {
                entity.HasOne(e => e.RecordedBy)
                    .WithMany()
                    .HasForeignKey(e => e.RecordedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Document>(entity =>
            {
                entity.HasOne(d => d.Student)
                    .WithMany(s => s.Documents)
                    .HasForeignKey(d => d.StudentId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Certificate>(entity =>
            {
                entity.HasOne(c => c.Student)
                    .WithMany(s => s.Certificates)
                    .HasForeignKey(c => c.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SystemSetting>(entity =>
            {
                entity.HasIndex(s => s.Key).IsUnique();
                entity.Property(s => s.Key).HasMaxLength(200);
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasIndex(d => d.Code).IsUnique();
                entity.Property(d => d.Name).HasMaxLength(200).IsRequired();
                entity.Property(d => d.Code).HasMaxLength(50).IsRequired();
                entity.Property(d => d.Description).HasMaxLength(500);

                entity.HasOne(d => d.HeadOfDepartment)
                    .WithMany()
                    .HasForeignKey(d => d.HeadOfDepartmentId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<AcademicProgram>(entity =>
            {
                entity.HasIndex(p => p.Code).IsUnique();
                entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Code).HasMaxLength(50).IsRequired();
                entity.Property(p => p.Description).HasMaxLength(500);
                entity.Property(p => p.DegreeType).HasConversion<string>().HasMaxLength(50);

                entity.HasOne(p => p.Department)
                    .WithMany(d => d.Programs)
                    .HasForeignKey(p => p.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AcademicTerm>(entity =>
            {
                entity.Property(t => t.Name).HasMaxLength(150).IsRequired();
                entity.Property(t => t.Description).HasMaxLength(500);
                entity.Property(t => t.TermType).HasConversion<string>().HasMaxLength(50);

                entity.HasOne(t => t.AcademicYear)
                    .WithMany()
                    .HasForeignKey(t => t.AcademicYearId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasIndex(c => c.Code).IsUnique();
                entity.Property(c => c.Code).HasMaxLength(50).IsRequired();
                entity.Property(c => c.Name).HasMaxLength(200).IsRequired();
                entity.Property(c => c.Description).HasMaxLength(500);
                entity.Property(c => c.CreditHours).HasPrecision(5, 2);

                entity.HasOne(c => c.Department)
                    .WithMany(d => d.Courses)
                    .HasForeignKey(c => c.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Program)
                    .WithMany(p => p.Courses)
                    .HasForeignKey(c => c.ProgramId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Enrollments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Program)
                    .WithMany()
                    .HasForeignKey(e => e.ProgramId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AcademicYear)
                    .WithMany()
                    .HasForeignKey(e => e.AcademicYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.StudentId, e.ProgramId, e.AcademicYearId }).IsUnique();
            });

            modelBuilder.Entity<CourseEnrollment>(entity =>
            {
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

                entity.HasOne(e => e.Enrollment)
                    .WithMany(en => en.CourseEnrollments)
                    .HasForeignKey(e => e.EnrollmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Enrollments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AcademicTerm)
                    .WithMany()
                    .HasForeignKey(e => e.AcademicTermId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.EnrollmentId, e.CourseId, e.AcademicTermId }).IsUnique();
            });

            modelBuilder.Entity<GradingScheme>(entity =>
            {
                entity.HasIndex(g => g.Grade).IsUnique();
                entity.Property(g => g.Grade).HasMaxLength(10).IsRequired();
                entity.Property(g => g.GradePoint).HasPrecision(4, 2);
                entity.Property(g => g.MinPercentage).HasPrecision(5, 2);
                entity.Property(g => g.MaxPercentage).HasPrecision(5, 2);
            });

            modelBuilder.Entity<SemesterResult>(entity =>
            {
                entity.Property(r => r.MarksObtained).HasPrecision(9, 2);
                entity.Property(r => r.Grade).HasMaxLength(10);
                entity.Property(r => r.GradePoint).HasPrecision(4, 2);
                entity.Property(r => r.Remarks).HasMaxLength(500);

                entity.HasOne(r => r.Student)
                    .WithMany(s => s.SemesterResults)
                    .HasForeignKey(r => r.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Course)
                    .WithMany()
                    .HasForeignKey(r => r.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.AcademicTerm)
                    .WithMany()
                    .HasForeignKey(r => r.AcademicTermId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(r => new { r.StudentId, r.CourseId, r.AcademicTermId }).IsUnique();
            });

            modelBuilder.Entity<Batch>(entity =>
            {
                entity.Property(b => b.Name).HasMaxLength(150).IsRequired();
                entity.Property(b => b.Room).HasMaxLength(50);
                entity.Property(b => b.StartTime).HasConversion<TimeSpan>();
                entity.Property(b => b.EndTime).HasConversion<TimeSpan>();

                entity.HasOne(b => b.Teacher)
                    .WithMany()
                    .HasForeignKey(b => b.TeacherId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(b => b.Subject)
                    .WithMany()
                    .HasForeignKey(b => b.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(b => b.AcademicYear)
                    .WithMany()
                    .HasForeignKey(b => b.AcademicYearId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<BatchFeePlan>(entity =>
            {
                entity.Property(f => f.Name).HasMaxLength(150).IsRequired();
                entity.Property(f => f.Amount).HasPrecision(18, 2);
                entity.Property(f => f.Description).HasMaxLength(500);

                entity.HasOne(f => f.Batch)
                    .WithMany(b => b.FeePlans)
                    .HasForeignKey(f => f.BatchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<MockTest>(entity =>
            {
                entity.Property(m => m.Title).HasMaxLength(200).IsRequired();
                entity.Property(m => m.Description).HasMaxLength(500);
                entity.Property(m => m.TotalMarks).HasPrecision(9, 2);
                entity.Property(m => m.PassMarks).HasPrecision(9, 2);

                entity.HasOne(m => m.Batch)
                    .WithMany(b => b.MockTests)
                    .HasForeignKey(m => m.BatchId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Subject)
                    .WithMany()
                    .HasForeignKey(m => m.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<MockTestResult>(entity =>
            {
                entity.Property(r => r.MarksObtained).HasPrecision(9, 2);
                entity.Property(r => r.Grade).HasMaxLength(10);
                entity.Property(r => r.Remarks).HasMaxLength(500);

                entity.HasOne(r => r.MockTest)
                    .WithMany(m => m.Results)
                    .HasForeignKey(r => r.MockTestId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Student)
                    .WithMany(s => s.MockTestResults)
                    .HasForeignKey(r => r.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(r => new { r.MockTestId, r.StudentId }).IsUnique();
            });

            modelBuilder.Entity<BatchRoutine>(entity =>
            {
                entity.Property(r => r.DayOfWeek).HasMaxLength(20).IsRequired();
                entity.Property(r => r.RoomNumber).HasMaxLength(50);

                entity.HasOne(r => r.Batch)
                    .WithMany(b => b.Routines)
                    .HasForeignKey(r => r.BatchId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Subject)
                    .WithMany()
                    .HasForeignKey(r => r.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(r => r.Teacher)
                    .WithMany()
                    .HasForeignKey(r => r.TeacherId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(n => n.RecipientType).HasMaxLength(50).IsRequired();
                entity.Property(n => n.RecipientName).HasMaxLength(200);
                entity.Property(n => n.RecipientPhone).HasMaxLength(20);
                entity.Property(n => n.RecipientEmail).HasMaxLength(200);
                entity.Property(n => n.Channel).HasMaxLength(20).IsRequired();
                entity.Property(n => n.Subject).HasMaxLength(300).IsRequired();
                entity.Property(n => n.Body).HasMaxLength(2000);
                entity.Property(n => n.Status).HasMaxLength(50).IsRequired();

                entity.HasOne(n => n.RelatedStudent)
                    .WithMany()
                    .HasForeignKey(n => n.RelatedStudentId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(n => n.Guardian)
                    .WithMany()
                    .HasForeignKey(n => n.GuardianId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}

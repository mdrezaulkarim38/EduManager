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
        }
    }
}

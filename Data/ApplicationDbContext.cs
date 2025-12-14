using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ELearn.Api.Models;

namespace ELearn.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Module> Modules { get; set; } = null!;
        public DbSet<Lesson> Lessons { get; set; } = null!;
        public DbSet<LessonContent> LessonContents { get; set; } = null!;
        public DbSet<Quiz> Quizzes { get; set; } = null!;
        public DbSet<Question> Questions { get; set; } = null!;
        public DbSet<Option> Options { get; set; } = null!;
        public DbSet<QuizResult> QuizResults { get; set; } = null!;
        public DbSet<QuizAttempt> QuizAttempts { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;
        public DbSet<LessonProgress> LessonProgresses { get; set; } = null!;
        public DbSet<Certificate> Certificates { get; set; } = null!;
        public DbSet<CertificateTemplate> CertificateTemplates { get; set; } = null!;
        public DbSet<CertificateField> CertificateFields { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure schema for all entities
            modelBuilder.HasDefaultSchema("elearn");

            // Configure table names to match Prisma naming (lowercase)
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Category>().ToTable("categories");
            modelBuilder.Entity<Course>().ToTable("courses");
            modelBuilder.Entity<Module>().ToTable("modules");
            modelBuilder.Entity<Lesson>().ToTable("lessons");
            modelBuilder.Entity<LessonContent>().ToTable("lesson_contents");
            modelBuilder.Entity<Quiz>().ToTable("quizzes");
            modelBuilder.Entity<Question>().ToTable("questions");
            modelBuilder.Entity<Option>().ToTable("options");
            modelBuilder.Entity<QuizResult>().ToTable("quiz_results");
            modelBuilder.Entity<QuizAttempt>().ToTable("quiz_attempts");
            modelBuilder.Entity<Enrollment>().ToTable("enrollments");
            modelBuilder.Entity<LessonProgress>().ToTable("lesson_progress");
            modelBuilder.Entity<Certificate>().ToTable("certificates");
            modelBuilder.Entity<CertificateTemplate>().ToTable("certificate_templates");
            modelBuilder.Entity<CertificateField>().ToTable("certificate_fields");
            modelBuilder.Entity<Notification>().ToTable("notifications");

            // Configure column names to match the actual database schema (PascalCase)
            modelBuilder.Entity<User>()
                .Property(u => u.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<User>()
                .Property(u => u.FirstName).HasColumnName("firstName");
            modelBuilder.Entity<User>()
                .Property(u => u.LastName).HasColumnName("lastName");
            modelBuilder.Entity<User>()
                .Property(u => u.Email).HasColumnName("email");
            modelBuilder.Entity<User>()
                .Property(u => u.Password).HasColumnName("password");
            modelBuilder.Entity<User>()
                .Property(u => u.Role).HasColumnName("role");
            modelBuilder.Entity<User>()
                .Property(u => u.Avatar).HasColumnName("avatar");
            modelBuilder.Entity<User>()
                .Property(u => u.Bio).HasColumnName("bio");
            modelBuilder.Entity<User>()
                .Property(u => u.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<User>()
                .Property(u => u.UpdatedAt).HasColumnName("updatedAt");
            // Map role as plain text (no enum) to match what EF sends
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasColumnName("role")
                .HasColumnType("text")
                .HasDefaultValue("student");

            // Map IsActive and IsDeleted properties to match database schema
            modelBuilder.Entity<User>()
                .Property(u => u.IsActive)
                .HasColumnName("isActive")
                .HasDefaultValue(true);
            
            modelBuilder.Entity<User>()
                .Property(u => u.IsDeleted)
                .HasColumnName("is_deleted")
                .HasDefaultValue(false);

            // Ignore properties that don't exist in the database
            modelBuilder.Entity<User>()
                .Ignore(u => u.DateOfBirth);
            modelBuilder.Entity<User>()
                .Ignore(u => u.PhoneNumber);

            // User configurations
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Category configurations
            modelBuilder.Entity<Category>()
                .Property(c => c.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Category>()
                .Property(c => c.Name).HasColumnName("name");
            modelBuilder.Entity<Category>()
                .Property(c => c.Description).HasColumnName("description");
            modelBuilder.Entity<Category>()
                .Property(c => c.Image).HasColumnName("image");
            modelBuilder.Entity<Category>()
                .Property(c => c.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Category>()
                .Property(c => c.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Category>()
                .Property(c => c.IsDeleted).HasColumnName("is_deleted");

            // Course configurations
            modelBuilder.Entity<Course>()
                .Property(c => c.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Course>()
                .Property(c => c.Title).HasColumnName("title");
            modelBuilder.Entity<Course>()
                .Property(c => c.Description).HasColumnName("description");
            modelBuilder.Entity<Course>()
                .Property(c => c.Image).HasColumnName("image");
            modelBuilder.Entity<Course>()
                .Property(c => c.Difficulty).HasColumnName("difficulty");
            modelBuilder.Entity<Course>()
                .Property(c => c.Duration).HasColumnName("duration");
            modelBuilder.Entity<Course>()
                .Property(c => c.Price).HasColumnName("price");
            modelBuilder.Entity<Course>()
                .Property(c => c.IsPublished).HasColumnName("isPublished");
            modelBuilder.Entity<Course>()
                .Property(c => c.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Course>()
                .Property(c => c.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Course>()
                .Property(c => c.Level).HasColumnName("level");
            modelBuilder.Entity<Course>()
                .Property(c => c.Language).HasColumnName("language");
            modelBuilder.Entity<Course>()
                .Property(c => c.ThumbnailUrl).HasColumnName("thumbnailUrl");
            modelBuilder.Entity<Course>()
                .Property(c => c.VideoUrl).HasColumnName("videoUrl");
            modelBuilder.Entity<Course>()
                .Property(c => c.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<Course>()
                .Property(c => c.InstructorId).HasColumnName("instructorId");
            modelBuilder.Entity<Course>()
                .Property(c => c.CategoryId).HasColumnName("categoryId");
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(u => u.CreatedCourses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Module configurations
            modelBuilder.Entity<Module>()
                .Property(m => m.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Module>()
                .Property(m => m.Title).HasColumnName("title");
            modelBuilder.Entity<Module>()
                .Property(m => m.Description).HasColumnName("description");
            modelBuilder.Entity<Module>()
                .Property(m => m.OrderIndex).HasColumnName("orderIndex");
            modelBuilder.Entity<Module>()
                .Property(m => m.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Module>()
                .Property(m => m.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Module>()
                .Property(m => m.CourseId).HasColumnName("courseId");
            modelBuilder.Entity<Module>()
                .HasOne(m => m.Course)
                .WithMany(c => c.Modules)
                .HasForeignKey(m => m.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lesson configurations
            modelBuilder.Entity<Lesson>()
                .Property(l => l.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Lesson>()
                .Property(l => l.Title).HasColumnName("title");
            modelBuilder.Entity<Lesson>()
                .Property(l => l.Description).HasColumnName("description");
            modelBuilder.Entity<Lesson>()
                .Property(l => l.OrderIndex).HasColumnName("orderIndex");
            modelBuilder.Entity<Lesson>()
                .Property(l => l.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Lesson>()
                .Property(l => l.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Lesson>()
                .Property(l => l.ModuleId).HasColumnName("moduleId");
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Module)
                .WithMany(m => m.Lessons)
                .HasForeignKey(l => l.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            // LessonContent configurations
            modelBuilder.Entity<LessonContent>()
                .Property(lc => lc.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<LessonContent>()
                .Property(lc => lc.Type).HasColumnName("type");
            modelBuilder.Entity<LessonContent>()
                .Property(lc => lc.Url).HasColumnName("url");
            modelBuilder.Entity<LessonContent>()
                .Property(lc => lc.Description).HasColumnName("description");
            modelBuilder.Entity<LessonContent>()
                .Property(lc => lc.OrderIndex).HasColumnName("orderIndex");
            modelBuilder.Entity<LessonContent>()
                .Property(lc => lc.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<LessonContent>()
                .Property(lc => lc.LessonId).HasColumnName("lessonId");
            modelBuilder.Entity<LessonContent>()
                .HasOne(lc => lc.Lesson)
                .WithMany(l => l.Contents)
                .HasForeignKey(lc => lc.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Quiz configurations
            modelBuilder.Entity<Quiz>()
                .Property(q => q.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Quiz>()
                .Property(q => q.Title).HasColumnName("title");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.Description).HasColumnName("description");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.PassingScore).HasColumnName("passingScore");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.ShuffleQuestions).HasColumnName("shuffleQuestions");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.AllowRetake).HasColumnName("allowRetake");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.Duration).HasColumnName("duration");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.IsPublished).HasColumnName("isPublished");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.CourseId).HasColumnName("courseId");
            modelBuilder.Entity<Quiz>()
                .Property(q => q.ModuleId).HasColumnName("moduleId");

            modelBuilder.Entity<Quiz>()
                .HasOne(q => q.Course)
                .WithMany(c => c.Quizzes)
                .HasForeignKey(q => q.CourseId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Quiz>()
                .HasOne(q => q.Module)
                .WithMany()
                .HasForeignKey(q => q.ModuleId)
                .OnDelete(DeleteBehavior.SetNull);

            // Question configurations
            modelBuilder.Entity<Question>()
                .Property(q => q.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Question>()
                .Property(q => q.QuestionText).HasColumnName("questionText");
            modelBuilder.Entity<Question>()
                .Property(q => q.Type).HasColumnName("type");
            modelBuilder.Entity<Question>()
                .Property(q => q.QuestionType).HasColumnName("questionType");
            modelBuilder.Entity<Question>()
                .Property(q => q.Points).HasColumnName("points");
            modelBuilder.Entity<Question>()
                .Property(q => q.OrderIndex).HasColumnName("orderIndex");
            modelBuilder.Entity<Question>()
                .Property(q => q.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Question>()
                .Property(q => q.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Question>()
                .Property(q => q.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<Question>()
                .Property(q => q.QuizId).HasColumnName("quizId");

            modelBuilder.Entity<Question>()
                .HasOne(q => q.Quiz)
                .WithMany(q => q.Questions)
                .HasForeignKey(q => q.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            // Option configurations
            modelBuilder.Entity<Option>()
                .Property(o => o.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Option>()
                .Property(o => o.OptionText).HasColumnName("optionText");
            modelBuilder.Entity<Option>()
                .Property(o => o.IsCorrect).HasColumnName("isCorrect");
            modelBuilder.Entity<Option>()
                .Property(o => o.OrderIndex).HasColumnName("orderIndex");
            modelBuilder.Entity<Option>()
                .Property(o => o.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Option>()
                .Property(o => o.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Option>()
                .Property(o => o.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<Option>()
                .Property(o => o.QuestionId).HasColumnName("questionId");

            modelBuilder.Entity<Option>()
                .HasOne(o => o.Question)
                .WithMany(q => q.Options)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Enrollment configurations
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.UserId, e.CourseId })
                .IsUnique();

            // QuizResult configurations
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.Score).HasColumnName("score");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.TotalQuestions).HasColumnName("totalQuestions");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.CorrectAnswers).HasColumnName("correctAnswers");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.Attempts).HasColumnName("attempts");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.Passed).HasColumnName("passed");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.CompletedAt).HasColumnName("completedAt");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.MaxScore).HasColumnName("maxScore");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.Percentage).HasColumnName("percentage");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.AttemptNumber).HasColumnName("attemptNumber");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.QuizId).HasColumnName("quizId");
            modelBuilder.Entity<QuizResult>()
                .Property(qr => qr.UserId).HasColumnName("userId");

            modelBuilder.Entity<QuizResult>()
                .HasOne(qr => qr.Quiz)
                .WithMany(q => q.Results)
                .HasForeignKey(qr => qr.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuizResult>()
                .HasOne(qr => qr.User)
                .WithMany(u => u.QuizResults)
                .HasForeignKey(qr => qr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // QuizAttempt configurations
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.UserId).HasColumnName("userId");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.QuizId).HasColumnName("quizId");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.Score).HasColumnName("score");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.MaxScore).HasColumnName("maxScore");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.Percentage).HasColumnName("percentage");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.Passed).HasColumnName("passed");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.AttemptNumber).HasColumnName("attemptNumber");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<QuizAttempt>()
                .Property(qa => qa.IsDeleted).HasColumnName("is_deleted");

            modelBuilder.Entity<QuizAttempt>()
                .HasOne(qa => qa.Quiz)
                .WithMany()
                .HasForeignKey(qa => qa.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuizAttempt>()
                .HasOne(qa => qa.User)
                .WithMany(u => u.QuizAttempts)
                .HasForeignKey(qa => qa.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Certificate configurations
            modelBuilder.Entity<Certificate>()
                .Property(c => c.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Certificate>()
                .Property(c => c.CertificateNumber).HasColumnName("certificateNumber");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.RecipientName).HasColumnName("recipientName");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.CourseTitle).HasColumnName("courseTitle");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.IssueDate).HasColumnName("issueDate");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.ExpiryDate).HasColumnName("expiryDate");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.VerificationCode).HasColumnName("verificationCode");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.PdfUrl).HasColumnName("pdfUrl");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.IsValid).HasColumnName("isValid");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.UserId).HasColumnName("userId");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.CourseId).HasColumnName("courseId");
            modelBuilder.Entity<Certificate>()
                .Property(c => c.TemplateId).HasColumnName("templateId");
            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.User)
                .WithMany(u => u.Certificates)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.Course)
                .WithMany()
                .HasForeignKey(c => c.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Certificate>()
                .HasIndex(c => c.CertificateNumber)
                .IsUnique();

            // Notification configurations
            modelBuilder.Entity<Notification>()
                .Property(n => n.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<Notification>()
                .Property(n => n.Title).HasColumnName("title");
            modelBuilder.Entity<Notification>()
                .Property(n => n.Message).HasColumnName("message");
            modelBuilder.Entity<Notification>()
                .Property(n => n.Type).HasColumnName("type");
            modelBuilder.Entity<Notification>()
                .Property(n => n.IsRead).HasColumnName("isRead");
            modelBuilder.Entity<Notification>()
                .Property(n => n.ReadAt).HasColumnName("readAt");
            modelBuilder.Entity<Notification>()
                .Property(n => n.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<Notification>()
                .Property(n => n.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<Notification>()
                .Property(n => n.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<Notification>()
                .Property(n => n.UserId).HasColumnName("userId");
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // LessonProgress configurations
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.IsCompleted).HasColumnName("isCompleted");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.Progress).HasColumnName("progress");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.CompletedAt).HasColumnName("completedAt");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.UserId).HasColumnName("userId");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.LessonId).HasColumnName("lessonId");
            modelBuilder.Entity<LessonProgress>()
                .Property(lp => lp.EnrollmentId).HasColumnName("enrollmentId");
            modelBuilder.Entity<LessonProgress>()
                .HasOne(lp => lp.User)
                .WithMany(u => u.ProgressRecords)
                .HasForeignKey(lp => lp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LessonProgress>()
                .HasOne(lp => lp.Lesson)
                .WithMany(l => l.ProgressRecords)
                .HasForeignKey(lp => lp.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LessonProgress>()
                .HasOne(lp => lp.Enrollment)
                .WithMany(e => e.LessonProgresses)
                .HasForeignKey(lp => lp.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LessonProgress>()
                .HasIndex(lp => new { lp.UserId, lp.LessonId })
                .IsUnique();

            // CertificateTemplate configurations
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.Name).HasColumnName("name");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.TemplateHtml).HasColumnName("templateHtml");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.Description).HasColumnName("description");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.PreviewImage).HasColumnName("previewImage");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.IsActive).HasColumnName("isActive");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.IsDefault).HasColumnName("isDefault");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.TemplateUrl).HasColumnName("templateUrl");
            modelBuilder.Entity<CertificateTemplate>()
                .Property(ct => ct.CourseId).HasColumnName("courseId");
            modelBuilder.Entity<CertificateTemplate>()
                .HasOne(ct => ct.Course)
                .WithMany()
                .HasForeignKey(ct => ct.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // CertificateField configurations
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.Id)
                .HasColumnName("id")
                .HasConversion(
                    v => v.ToString(),
                    v => Guid.Parse(v));
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.Name).HasColumnName("name");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.Type).HasColumnName("type");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.Placeholder).HasColumnName("placeholder");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.PositionX).HasColumnName("positionX");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.PositionY).HasColumnName("positionY");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.Width).HasColumnName("width");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.Height).HasColumnName("height");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.FontFamily).HasColumnName("fontFamily");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.FontSize).HasColumnName("fontSize");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.FontColor).HasColumnName("fontColor");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.IsRequired).HasColumnName("isRequired");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.CreatedAt).HasColumnName("createdAt");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.UpdatedAt).HasColumnName("updatedAt");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.IsDeleted).HasColumnName("is_deleted");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.FieldType).HasColumnName("fieldType");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.FieldName).HasColumnName("fieldName");
            modelBuilder.Entity<CertificateField>()
                .Property(cf => cf.TemplateId).HasColumnName("templateId");
            modelBuilder.Entity<CertificateField>()
                .HasOne(cf => cf.Template)
                .WithMany(t => t.Fields)
                .HasForeignKey(cf => cf.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
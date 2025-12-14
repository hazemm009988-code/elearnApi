using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELearn.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "elearn");

            migrationBuilder.CreateTable(
                name: "categories",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    image = table.Column<string>(type: "text", nullable: true),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    firstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    lastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", maxLength: 50, nullable: false, defaultValue: "student"),
                    avatar = table.Column<string>(type: "text", nullable: true),
                    bio = table.Column<string>(type: "text", nullable: true),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    isActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "courses",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    image = table.Column<string>(type: "text", nullable: true),
                    difficulty = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    duration = table.Column<int>(type: "integer", nullable: false),
                    price = table.Column<decimal>(type: "numeric", nullable: false),
                    isPublished = table.Column<bool>(type: "boolean", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    level = table.Column<string>(type: "text", nullable: false),
                    language = table.Column<string>(type: "text", nullable: false),
                    thumbnailUrl = table.Column<string>(type: "text", nullable: true),
                    videoUrl = table.Column<string>(type: "text", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    instructorId = table.Column<string>(type: "text", nullable: false),
                    categoryId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courses", x => x.id);
                    table.ForeignKey(
                        name: "FK_courses_categories_categoryId",
                        column: x => x.categoryId,
                        principalSchema: "elearn",
                        principalTable: "categories",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_courses_users_instructorId",
                        column: x => x.instructorId,
                        principalSchema: "elearn",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    message = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    isRead = table.Column<bool>(type: "boolean", nullable: false),
                    readAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    userId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_notifications_users_userId",
                        column: x => x.userId,
                        principalSchema: "elearn",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "certificate_templates",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    templateHtml = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    previewImage = table.Column<string>(type: "text", nullable: true),
                    isActive = table.Column<bool>(type: "boolean", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    isDefault = table.Column<bool>(type: "boolean", nullable: false),
                    templateUrl = table.Column<string>(type: "text", nullable: true),
                    courseId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_certificate_templates", x => x.id);
                    table.ForeignKey(
                        name: "FK_certificate_templates_courses_courseId",
                        column: x => x.courseId,
                        principalSchema: "elearn",
                        principalTable: "courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "enrollments",
                schema: "elearn",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Progress = table.Column<int>(type: "integer", nullable: false),
                    EnrolledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    CourseId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_enrollments_courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "elearn",
                        principalTable: "courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_enrollments_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "elearn",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "modules",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    orderIndex = table.Column<int>(type: "integer", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    courseId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modules", x => x.id);
                    table.ForeignKey(
                        name: "FK_modules_courses_courseId",
                        column: x => x.courseId,
                        principalSchema: "elearn",
                        principalTable: "courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "certificate_fields",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    placeholder = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    positionX = table.Column<int>(type: "integer", nullable: false),
                    positionY = table.Column<int>(type: "integer", nullable: false),
                    width = table.Column<int>(type: "integer", nullable: false),
                    height = table.Column<int>(type: "integer", nullable: false),
                    fontFamily = table.Column<string>(type: "text", nullable: true),
                    fontSize = table.Column<int>(type: "integer", nullable: true),
                    fontColor = table.Column<string>(type: "text", nullable: true),
                    isRequired = table.Column<bool>(type: "boolean", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fieldType = table.Column<string>(type: "text", nullable: false),
                    fieldName = table.Column<string>(type: "text", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    templateId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_certificate_fields", x => x.id);
                    table.ForeignKey(
                        name: "FK_certificate_fields_certificate_templates_templateId",
                        column: x => x.templateId,
                        principalSchema: "elearn",
                        principalTable: "certificate_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "certificates",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    certificateNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    recipientName = table.Column<string>(type: "text", nullable: false),
                    courseTitle = table.Column<string>(type: "text", nullable: false),
                    issueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    verificationCode = table.Column<string>(type: "text", nullable: true),
                    pdfUrl = table.Column<string>(type: "text", nullable: true),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    isValid = table.Column<bool>(type: "boolean", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    userId = table.Column<string>(type: "text", nullable: false),
                    courseId = table.Column<string>(type: "text", nullable: false),
                    templateId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_certificates", x => x.id);
                    table.ForeignKey(
                        name: "FK_certificates_certificate_templates_templateId",
                        column: x => x.templateId,
                        principalSchema: "elearn",
                        principalTable: "certificate_templates",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_certificates_courses_courseId",
                        column: x => x.courseId,
                        principalSchema: "elearn",
                        principalTable: "courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_certificates_users_userId",
                        column: x => x.userId,
                        principalSchema: "elearn",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lessons",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ContentUrl = table.Column<string>(type: "text", nullable: true),
                    ContentText = table.Column<string>(type: "text", nullable: true),
                    Duration = table.Column<int>(type: "integer", nullable: false),
                    orderIndex = table.Column<int>(type: "integer", nullable: false),
                    IsPreview = table.Column<bool>(type: "boolean", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    moduleId = table.Column<string>(type: "text", nullable: false),
                    CourseId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lessons", x => x.id);
                    table.ForeignKey(
                        name: "FK_lessons_courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "elearn",
                        principalTable: "courses",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_lessons_modules_moduleId",
                        column: x => x.moduleId,
                        principalSchema: "elearn",
                        principalTable: "modules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "quizzes",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    passingScore = table.Column<int>(type: "integer", nullable: false),
                    shuffleQuestions = table.Column<bool>(type: "boolean", nullable: false),
                    allowRetake = table.Column<bool>(type: "boolean", nullable: false),
                    duration = table.Column<int>(type: "integer", nullable: true),
                    isPublished = table.Column<bool>(type: "boolean", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    courseId = table.Column<string>(type: "text", nullable: true),
                    moduleId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quizzes", x => x.id);
                    table.ForeignKey(
                        name: "FK_quizzes_courses_courseId",
                        column: x => x.courseId,
                        principalSchema: "elearn",
                        principalTable: "courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_quizzes_modules_moduleId",
                        column: x => x.moduleId,
                        principalSchema: "elearn",
                        principalTable: "modules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "lesson_contents",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    url = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    orderIndex = table.Column<int>(type: "integer", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    lessonId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_contents", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_contents_lessons_lessonId",
                        column: x => x.lessonId,
                        principalSchema: "elearn",
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lesson_progress",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    isCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    progress = table.Column<int>(type: "integer", nullable: false),
                    completedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    userId = table.Column<string>(type: "text", nullable: false),
                    lessonId = table.Column<string>(type: "text", nullable: false),
                    enrollmentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_progress", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_progress_enrollments_enrollmentId",
                        column: x => x.enrollmentId,
                        principalSchema: "elearn",
                        principalTable: "enrollments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_progress_lessons_lessonId",
                        column: x => x.lessonId,
                        principalSchema: "elearn",
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_progress_users_userId",
                        column: x => x.userId,
                        principalSchema: "elearn",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "questions",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    questionText = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    questionType = table.Column<string>(type: "text", nullable: false),
                    points = table.Column<int>(type: "integer", nullable: false),
                    orderIndex = table.Column<int>(type: "integer", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    quizId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_questions", x => x.id);
                    table.ForeignKey(
                        name: "FK_questions_quizzes_quizId",
                        column: x => x.quizId,
                        principalSchema: "elearn",
                        principalTable: "quizzes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "quiz_attempts",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    userId = table.Column<string>(type: "text", nullable: false),
                    quizId = table.Column<string>(type: "text", nullable: false),
                    score = table.Column<int>(type: "integer", nullable: false),
                    maxScore = table.Column<int>(type: "integer", nullable: false),
                    percentage = table.Column<int>(type: "integer", nullable: false),
                    passed = table.Column<bool>(type: "boolean", nullable: false),
                    attemptNumber = table.Column<int>(type: "integer", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quiz_attempts", x => x.id);
                    table.ForeignKey(
                        name: "FK_quiz_attempts_quizzes_quizId",
                        column: x => x.quizId,
                        principalSchema: "elearn",
                        principalTable: "quizzes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_quiz_attempts_users_userId",
                        column: x => x.userId,
                        principalSchema: "elearn",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "quiz_results",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    score = table.Column<int>(type: "integer", nullable: false),
                    totalQuestions = table.Column<int>(type: "integer", nullable: false),
                    correctAnswers = table.Column<int>(type: "integer", nullable: false),
                    attempts = table.Column<int>(type: "integer", nullable: false),
                    passed = table.Column<bool>(type: "boolean", nullable: false),
                    completedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    maxScore = table.Column<int>(type: "integer", nullable: false),
                    percentage = table.Column<int>(type: "integer", nullable: false),
                    attemptNumber = table.Column<int>(type: "integer", nullable: false),
                    quizId = table.Column<string>(type: "text", nullable: false),
                    userId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quiz_results", x => x.id);
                    table.ForeignKey(
                        name: "FK_quiz_results_quizzes_quizId",
                        column: x => x.quizId,
                        principalSchema: "elearn",
                        principalTable: "quizzes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_quiz_results_users_userId",
                        column: x => x.userId,
                        principalSchema: "elearn",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "options",
                schema: "elearn",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    optionText = table.Column<string>(type: "text", nullable: false),
                    isCorrect = table.Column<bool>(type: "boolean", nullable: false),
                    orderIndex = table.Column<int>(type: "integer", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    questionId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_options", x => x.id);
                    table.ForeignKey(
                        name: "FK_options_questions_questionId",
                        column: x => x.questionId,
                        principalSchema: "elearn",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_certificate_fields_templateId",
                schema: "elearn",
                table: "certificate_fields",
                column: "templateId");

            migrationBuilder.CreateIndex(
                name: "IX_certificate_templates_courseId",
                schema: "elearn",
                table: "certificate_templates",
                column: "courseId");

            migrationBuilder.CreateIndex(
                name: "IX_certificates_certificateNumber",
                schema: "elearn",
                table: "certificates",
                column: "certificateNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_certificates_courseId",
                schema: "elearn",
                table: "certificates",
                column: "courseId");

            migrationBuilder.CreateIndex(
                name: "IX_certificates_templateId",
                schema: "elearn",
                table: "certificates",
                column: "templateId");

            migrationBuilder.CreateIndex(
                name: "IX_certificates_userId",
                schema: "elearn",
                table: "certificates",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_courses_categoryId",
                schema: "elearn",
                table: "courses",
                column: "categoryId");

            migrationBuilder.CreateIndex(
                name: "IX_courses_instructorId",
                schema: "elearn",
                table: "courses",
                column: "instructorId");

            migrationBuilder.CreateIndex(
                name: "IX_enrollments_CourseId",
                schema: "elearn",
                table: "enrollments",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_enrollments_UserId_CourseId",
                schema: "elearn",
                table: "enrollments",
                columns: new[] { "UserId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lesson_contents_lessonId",
                schema: "elearn",
                table: "lesson_contents",
                column: "lessonId");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_progress_enrollmentId",
                schema: "elearn",
                table: "lesson_progress",
                column: "enrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_progress_lessonId",
                schema: "elearn",
                table: "lesson_progress",
                column: "lessonId");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_progress_userId_lessonId",
                schema: "elearn",
                table: "lesson_progress",
                columns: new[] { "userId", "lessonId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lessons_CourseId",
                schema: "elearn",
                table: "lessons",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_lessons_moduleId",
                schema: "elearn",
                table: "lessons",
                column: "moduleId");

            migrationBuilder.CreateIndex(
                name: "IX_modules_courseId",
                schema: "elearn",
                table: "modules",
                column: "courseId");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_userId",
                schema: "elearn",
                table: "notifications",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_options_questionId",
                schema: "elearn",
                table: "options",
                column: "questionId");

            migrationBuilder.CreateIndex(
                name: "IX_questions_quizId",
                schema: "elearn",
                table: "questions",
                column: "quizId");

            migrationBuilder.CreateIndex(
                name: "IX_quiz_attempts_quizId",
                schema: "elearn",
                table: "quiz_attempts",
                column: "quizId");

            migrationBuilder.CreateIndex(
                name: "IX_quiz_attempts_userId",
                schema: "elearn",
                table: "quiz_attempts",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_quiz_results_quizId",
                schema: "elearn",
                table: "quiz_results",
                column: "quizId");

            migrationBuilder.CreateIndex(
                name: "IX_quiz_results_userId",
                schema: "elearn",
                table: "quiz_results",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_quizzes_courseId",
                schema: "elearn",
                table: "quizzes",
                column: "courseId");

            migrationBuilder.CreateIndex(
                name: "IX_quizzes_moduleId",
                schema: "elearn",
                table: "quizzes",
                column: "moduleId");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                schema: "elearn",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "certificate_fields",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "certificates",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "lesson_contents",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "lesson_progress",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "notifications",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "options",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "quiz_attempts",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "quiz_results",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "certificate_templates",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "enrollments",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "lessons",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "questions",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "quizzes",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "modules",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "courses",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "categories",
                schema: "elearn");

            migrationBuilder.DropTable(
                name: "users",
                schema: "elearn");
        }
    }
}

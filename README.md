# ELearn API Backend

A comprehensive e-learning platform backend API built with .NET 8.0 and PostgreSQL.

## 🚀 Features

- **User Management**: Registration, authentication, and role-based access control
- **Course Management**: Create, update, and manage courses with categories
- **Enrollment System**: Student enrollment and progress tracking
- **Content Management**: Lessons, modules, and lesson content organization
- **Quiz System**: Interactive quizzes with questions and results
- **Certificate Generation**: Automated certificate creation upon course completion
- **Real-time Notifications**: User notifications for course updates
- **JWT Authentication**: Secure token-based authentication
- **Swagger Documentation**: Interactive API documentation

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL and pgAdmin)
- [Node.js](https://nodejs.org/) (for Prisma migrations)
- [Git](https://git-scm.com/)

## 🏗️ Architecture

- **Framework**: .NET 8.0 Web API
- **Database**: PostgreSQL with Entity Framework Core
- **ORM**: Entity Framework Core with PostgreSQL driver
- **Authentication**: JWT Bearer tokens
- **Validation**: FluentValidation
- **Auto Mapping**: AutoMapper
- **Documentation**: Swagger/OpenAPI
- **Containerization**: Docker support

## 🛠️ Setup Instructions

### 1. Clone the Repository

```bash
git clone <repository-url>
cd elearn/ELearn.Api
```

### 2. Start the Database Infrastructure

From the root project directory (`elearn/`), start the Docker containers:

```bash
cd ../  # Go to root directory if you're in ELearn.Api
docker-compose up -d
```

This will start:
- **PostgreSQL** on port 5432
- **pgAdmin** on port 8080

### 3. Database Configuration

The application uses PostgreSQL with the following default configuration:

```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=elearn_db;Username=elearn_user;Password=elearn_password"
  }
}
```

### 4. Apply Database Migrations

The backend uses Entity Framework Core for database migrations. Run the following commands:

```bash
# Install EF Core tools if not already installed
dotnet tool install --global dotnet-ef

# Apply migrations
dotnet ef database update
```

Alternatively, you can use the Prisma setup from the frontend directory:

```bash
cd ../elearn  # Go to frontend directory
npx prisma migrate dev --name init
```

### 5. Build and Run the API

```bash
# Build the project
dotnet build

# Run the API
dotnet run
```

The API will start on `http://localhost:5278` by default.

### 6. Verify the Setup

Test the API endpoints:

```bash
# Health check
curl http://localhost:5278/health

# Swagger documentation
curl http://localhost:5278/swagger/v1/swagger.json
```

## 🔧 Configuration

### Environment Variables

The API uses the following environment variables:

```bash
# Database
DATABASE_URL=postgresql://elearn_user:elearn_password@localhost:5432/elearn_db

# JWT Configuration
JWT_SECRET=your-super-secret-jwt-key-that-should-be-at-least-32-characters-long
JWT_ISSUER=ELearn.Api
JWT_AUDIENCE=ELearn.Users
JWT_EXPIRE_MINUTES=60

# Email Configuration (optional)
EMAIL_HOST=smtp.gmail.com
EMAIL_PORT=587
EMAIL_USER=your-email@gmail.com
EMAIL_PASS=your-app-password

# File Upload Configuration
MAX_FILE_SIZE=10485760
ALLOWED_FILE_TYPES=.pdf,.doc,.docx,.mp4,.avi,.mov

# API Configuration
API_BASE_URL=http://localhost:5278
CORS_ORIGINS=http://localhost:4200,http://localhost:3000
ASPNETCORE_ENVIRONMENT=Development
```

### JWT Configuration

Update the JWT settings in `appsettings.json`:

```json
{
  "Jwt": {
    "Key": "your-super-secret-jwt-key-that-should-be-at-least-32-characters-long",
    "Issuer": "ELearn.Api",
    "Audience": "ELearn.Users",
    "ExpireMinutes": 60
  }
}
```

## 📚 API Documentation

Once the API is running, you can access:

- **Swagger UI**: http://localhost:5278/
- **Swagger JSON**: http://localhost:5278/swagger/v1/swagger.json

## 🔐 Authentication

The API uses JWT Bearer token authentication. To authenticate:

1. **Register** a new user: `POST /api/Auth/register`
2. **Login** to get JWT token: `POST /api/Auth/login`
3. **Use the token** in the Authorization header: `Bearer {your-jwt-token}`

### Available Roles

- **admin**: Full system access
- **instructor**: Course creation and management
- **student**: Course enrollment and learning

## 📊 Database Schema

The database includes the following main entities:

- **Users**: User accounts with roles
- **Categories**: Course categories
- **Courses**: Course information
- **Modules**: Course modules/sections
- **Lessons**: Individual lessons
- **LessonContent**: Lesson materials
- **Enrollments**: Student enrollments
- **Quizzes**: Course quizzes
- **Questions**: Quiz questions
- **Certificates**: Generated certificates
- **Notifications**: User notifications

## 🧪 Testing

Run the unit tests:

```bash
dotnet test
```

## 🐳 Docker Support

The project includes Docker support for the database infrastructure. The main API can also be containerized:

```bash
# Build Docker image
docker build -t elearn-api .

# Run container
docker run -p 5278:5278 elearn-api
```

## 🚨 Troubleshooting

### Common Issues

#### 1. Database Connection Failed

**Symptoms**: API fails to start with database connection errors

**Solution**:
```bash
# Check if PostgreSQL is running
docker ps

# Check database logs
docker logs elearn-postgres

# Verify connection string in appsettings.json
```

#### 2. Port Already in Use

**Symptoms**: API fails to bind to port 5278

**Solution**:
```bash
# Run on different port
dotnet run --urls "http://localhost:5279"
```

#### 3. Migration Errors

**Symptoms**: Database migration fails

**Solution**:
```bash
# Reset migrations (WARNING: This will delete all data)
dotnet ef database drop -f
dotnet ef database update

# Or use Prisma
cd ../elearn
npx prisma migrate reset
```

#### 4. JWT Authentication Issues

**Symptoms**: 401 Unauthorized errors

**Solution**:
- Verify JWT configuration in `appsettings.json`
- Check token expiration
- Ensure proper role claims

### Database Access

Access pgAdmin at http://localhost:8080:
- **Email**: admin@example.com
- **Password**: admin
- **Server connection**: `elearn-postgres:5432`
- **Database**: `elearn_db`
- **Username**: `elearn_user`
- **Password**: `elearn_password`

## 📝 Development Guidelines

### Code Structure

```
ELearn.Api/
├── Controllers/          # API endpoints
├── Models/              # Entity models
├── DTOs/                # Data Transfer Objects
├── Services/            # Business logic
├── Data/                # Database context
├── Middleware/          # Custom middleware
├── Helpers/             # Utility classes
└── Program.cs           # Application entry point
```

### Best Practices

1. **Use DTOs** for request/response models
2. **Implement validation** using FluentValidation
3. **Follow RESTful conventions** for API endpoints
4. **Use dependency injection** for services
5. **Handle exceptions** gracefully
6. **Log important operations**
7. **Use async/await** for database operations

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 📞 Support

For issues and questions:
- Create an issue in the repository
- Check the troubleshooting section
- Review the API documentation

---

**Happy coding! 🚀**
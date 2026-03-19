# School Management System

A comprehensive web-based School Management System built with ASP.NET Core MVC that provides role-based access for administrators, teachers, students, and parents.

## Features

### User Roles & Authentication

- **Cookie-based Authentication** with role-based access control
- **Admin**: Full system access and management
- **Teacher**: Manage classes, exams, attendance, and sick leave approvals
- **Student**: View personal information, grades, and announcements
- **Parent**: View child's information, apply for sick leaves, and track approvals

### Core Functionality

- **Student Management**: Add, edit, view, and manage student records
- **Teacher Management**: Teacher profiles with subject and department information
- **Parent Management**: Parent accounts with phone validation (10-digit numbers)
- **Class Management**: Organize students into classes
- **Subject Management**: Manage academic subjects
- **Exam Management**: Create exams and manage student marks
- **Attendance Tracking**: Monitor student attendance
- **Sick Leave System**: Parents can apply for sick leaves, teachers can approve/reject
- **Announcements**: System-wide announcements for all users
- **Events Management**: School events and calendar
- **User Profiles**: Personal profile management for all users

### Technical Features

- **Responsive Design**: Mobile-friendly Bootstrap-based UI
- **In-Memory Database**: Quick setup and testing
- **Form Validation**: Client and server-side validation
- **Search & Filtering**: Advanced search capabilities
- **Pagination**: Efficient data browsing
- **Role-based Authorization**: Secure access control

## Technology Stack

- **Framework**: ASP.NET Core MVC
- **Authentication**: Cookie-based authentication
- **Frontend**: Bootstrap 5, Font Awesome icons
- **Database**: In-Memory Database (for development)
- **Language**: C#
- **IDE**: Visual Studio / Visual Studio Code

## Getting Started

### Prerequisites

- .NET 6.0 or later
- Visual Studio 2022 or Visual Studio Code

### Installation

1. Clone the repository:

```bash
git clone https://github.com/yourusername/school-management-system.git
cd school-management-system
```

2. Build the project:

```bash
dotnet build
```

3. Run the application:

```bash
dotnet run
```

4. Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

### Default Login Credentials

The system uses role-based password prefixes for security:

- **Admin**: Username: `admin`, Password: `admin123` (must start with "admin")
- **Teacher**: Username: `teacher1`, Password: `teacher123` (must start with "teacher")
- **Student**: Username: `student1`, Password: `student123` (must start with "student")
- **Parent**: Username: `parent1`, Password: `parent123` (must start with "parent")

## Project Structure

```
SchoolManagementSystem/
├── Controllers/          # MVC Controllers
├── Models/              # Data models and ViewModels
├── Views/               # Razor views
├── Services/            # Business logic services
├── Filters/             # Custom authorization filters
├── Data/                # In-memory database
├── wwwroot/             # Static files (CSS, JS, images)
└── Program.cs           # Application entry point
```

## Key Features Explained

### Authentication System

- Cookie-based authentication with secure HttpOnly cookies
- Role-based authorization using custom `AuthorizeSession` attribute
- Password validation with role-specific prefixes

### Student Management

- Complete CRUD operations for student records
- Class assignment and parent linking
- Search and filter capabilities

### Sick Leave System

- Parents can apply for sick leaves for their children
- Teachers can view, approve, or reject leave applications
- Complete audit trail of leave requests

### Exam Management

- Teachers can create exams for their subjects
- Mark entry and grade management
- Student performance tracking

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Contact

Your Name - your.email@example.com

Project Link: [https://github.com/yourusername/school-management-system](https://github.com/yourusername/school-management-system)

## Acknowledgments

- ASP.NET Core MVC framework
- Bootstrap for responsive design
- Font Awesome for icons
- Microsoft documentation and community

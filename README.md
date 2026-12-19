# MVC_Day02

## 1. Project overview

This is an ASP.NET Core MVC project that uses Entity Framework Core and SQL Server.

The project is organized around these data areas:

- **Students**: list, details, add, edit, and delete students.
- **Departments**: list, details, and add departments.
- **Courses**: the `Course` model, repository, and course routes are included for course CRUD support. The current solution does not contain a `CourseController` or course views yet.

The application also includes an AJAX department filter on the student list.

## 2. Architecture after refactoring

The project uses the **Repository Pattern**.

Repository interfaces and implementations are in the `/Repositories` folder:

- `IStudentRepository` and `StudentRepository`
- `IDepartmentRepository` and `DepartmentRepository`
- `ICourseRepository` and `CourseRepository`

The repositories receive `DigitalDbContext` through their constructors. The old `StudentBL` and `DepartmentBL` classes were removed.

Dependency Injection is configured in `Program.cs`:

```csharp
builder.Services.AddDbContext<DigitalDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
```

Controllers receive repository interfaces in their constructors. This is better than using `new XxxBL()` because:

- The controller does not create its own database or business object.
- Database access can be replaced or mocked in tests.
- Service lifetimes are managed by ASP.NET Core.
- The code has clearer separation of responsibilities.

## 3. Custom routes

The routes are defined in `Program.cs` before the default route.

| Route | Example URL | Target |
|---|---|---|
| `students` | `/students` | `Student/ShowAll` |
| `students/{id:int}` | `/students/5` | `Student/ShowDetails` |
| `departments` | `/departments` | `Department/ShowAll` |
| `departments/{id:int}` | `/departments/2` | `Department/ShowDetails` |
| `courses` | `/courses` | `Course/ShowAll` |
| `courses/{id:int}` | `/courses/3` | `Course/ShowDetails` |
| `courses/{id:int?}` | `/courses` or `/courses/3` | `Course/ShowDetails` |
| `result/{studentId:int}/{courseId:int}` | `/result/5/3` | `Student/StudentCourseResult` |
| `{controller=Student}/{action=ShowAll}/{id?}` | `/Student/Edit/5` | Default conventional route |

Unknown URLs are handled by `UseStatusCodePagesWithReExecute("/Home/NotFoundPage")`, which displays the custom 404 page.

## 4. Connection string security

Do not commit real passwords or production connection strings to source control. There are three common approaches:

### User Secrets for development

Store the connection string outside `appsettings.json`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=Digital;Trusted_Connection=True;TrustServerCertificate=True"
```

### Environment Variables

Set the nested configuration key with double underscores:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=.;Database=Digital;Trusted_Connection=True;TrustServerCertificate=True"
```

### Azure Key Vault

Register Key Vault configuration during startup:

```csharp
builder.Configuration.AddAzureKeyVault(
	new Uri(builder.Configuration["KeyVaultUri"]!),
	new DefaultAzureCredential());
```

Then store a secret named `ConnectionStrings--DefaultConnection` in Key Vault.

This project currently reads `ConnectionStrings:DefaultConnection` from `appsettings.json`. For real development or production use, User Secrets, environment variables, or Azure Key Vault is safer.

## 5. AJAX

AJAX lets a page request data from the server without refreshing the whole page.

Three reasons to use AJAX in MVC applications are:

1. No full page reload, so the page feels faster.
2. Less data is transferred because only the needed HTML or data is returned.
3. It supports instant validation, filtering, and live search.

In this project, `Views/Student/ShowAll.cshtml` has a department dropdown. When the selection changes, jQuery sends a GET request to:

```text
Student/GetByDepartment?departmentId=2
```

`StudentController.GetByDepartment(int departmentId)` returns the `_StudentsTable.cshtml` partial. The script replaces the `#studentsTable` element with the returned HTML. Selecting `All` sends department ID `0` and shows all students.

## 6. How to run the project

1. Set the `DefaultConnection` connection string in `appsettings.json`, User Secrets, an environment variable, or Azure Key Vault.
2. Open a terminal in the solution folder.
3. Apply the EF Core migrations:

   ```powershell
   dotnet ef database update
   ```

   You can also run `Update-Database` from the Visual Studio Package Manager Console.

4. Run the project:

   ```powershell
   dotnet run
   ```

5. Open the URL shown by ASP.NET Core, for example `/students`.

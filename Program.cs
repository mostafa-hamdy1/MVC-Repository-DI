using Microsoft.EntityFrameworkCore;
using MVC_Day02.Data.DbContexts;
using MVC_Day02.Repositories;

namespace MVC_Day02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<DigitalDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Handles /students and displays all students.
            app.MapControllerRoute(
                name: "students-list",
                pattern: "students",
                defaults: new { controller = "Student", action = "ShowAll" });

            // Handles /students/5 and displays one student.
            app.MapControllerRoute(
                name: "student-details",
                pattern: "students/{id:int}",
                defaults: new { controller = "Student", action = "ShowDetails" });

            // Handles /departments and displays all departments.
            app.MapControllerRoute(
                name: "departments-list",
                pattern: "departments",
                defaults: new { controller = "Department", action = "ShowAll" });

            // Handles /departments/5 and displays one department.
            app.MapControllerRoute(
                name: "department-details",
                pattern: "departments/{id:int}",
                defaults: new { controller = "Department", action = "ShowDetails" });

            // Handles /courses and displays all courses.
            app.MapControllerRoute(
                name: "courses-list",
                pattern: "courses",
                defaults: new { controller = "Course", action = "ShowAll" });

            // Handles /courses/5 and displays one course.
            app.MapControllerRoute(
                name: "course-details",
                pattern: "courses/{id:int}",
                defaults: new { controller = "Course", action = "ShowDetails" });

            // Handles /courses and /courses/5 with an optional integer id.
            app.MapControllerRoute(
                name: "courses-optional-id",
                pattern: "courses/{id:int?}",
                defaults: new { controller = "Course", action = "ShowDetails" });

            // Handles /result/5/3 and displays a student's result for a course.
            app.MapControllerRoute(
                name: "student-course-result",
                pattern: "result/{studentId:int}/{courseId:int}",
                defaults: new { controller = "Student", action = "StudentCourseResult" });

            // Handles conventional controller/action URLs with an optional id.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=ShowAll}/{id?}");

            app.Run();
        }
    }
}

using CodeFirstDemo.Data;
using CodeFirstDemo.DTOs.Student;
using CodeFirstDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstDemo.Endpoints
{
    public class StudentEndpoints
    {
        public static void RegisterEndpoints(WebApplication app)
        {
            app.MapGet("/students", async (SchoolDbContext context) =>
            {
                var students = await context.Students.Select(s => new StudentListDto
                {
                    Name = s.Name,
                    Email = s.Email
                }).ToListAsync();

                return Results.Ok(students);
            });

            app.MapGet("/students/gammal", async (SchoolDbContext context) =>
            {
                var students = await context.Students.ToListAsync();

                var studentList = new List<StudentListDto>();

                foreach (var s in students)
                {
                    var student = new StudentListDto();

                    student.Name = s.Name;
                    student.Email = s.Email;

                    studentList.Add(student);
                }


                return Results.Ok(studentList);
            });

            app.MapGet("/students/search", async (SchoolDbContext context, string name) =>
            {
                var students = await context.Students.Where(s => s.Name == name).ToListAsync();

                return students;
            });

            app.MapGet("/students/{id}", async (SchoolDbContext context, int id) =>
            {
                var student = await context.Students.FirstOrDefaultAsync(s => s.Id == id);

                if (student == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(student);
            });

            app.MapPost("/students", async (SchoolDbContext context, Student student) =>
            {
                context.Students.Add(student);
                await context.SaveChangesAsync();

                return student;
            });
        }

    }
}

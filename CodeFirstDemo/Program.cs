
using CodeFirstDemo.Data;
using CodeFirstDemo.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace CodeFirstDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<SchoolDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options.Theme = ScalarTheme.BluePlanet;
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapGet("/students", (SchoolDbContext context) =>
            {
                var students = context.Students.ToList();

                return Results.Ok(students);
            });

            app.MapGet("/students/search", (SchoolDbContext context, string name) =>
            {
                var students = context.Students.Where(s => s.Name == name).ToList();

                return students;
            });

            app.MapGet("/students/{id}", (SchoolDbContext context, int id) =>
            {
                var student = context.Students.FirstOrDefault(s => s.Id == id);

                if(student == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(student);
            });

            app.MapPost("/students", (SchoolDbContext context, Student student) => 
            {
                context.Students.Add(student);
                context.SaveChanges();

                return student;
            });

            app.Run();
        }
    }
}

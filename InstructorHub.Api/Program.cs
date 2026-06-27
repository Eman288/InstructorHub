
using InstructorHub.Application.Interfaces;
using InstructorHub.Application.Services;
using InstructorHub.Application.Services.ServicesInterfaces;
using InstructorHub.Infrastructure.Persistence;
using InstructorHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Instructor_Hub
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // connect the DbContext with the api
            builder.Services.AddDbContext<ApplicationDbContext>(
                options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

             #region // Connect the reposiories with the interfaces


                builder.Services.AddScoped<ICoursesRepository, CoursesRepository>();
                builder.Services.AddScoped<IUsersRepository, UserssRepository>();
                builder.Services.AddScoped<ICoursesInstructorsRepository, CoursesInstructorsRepository>();
            #endregion

            #region // Connect the Services with the interfaces


            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<ICoursesInstructorsService, CourseInstructorService>();
            #endregion


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

using InstructorHub.Domain.Entities;
using InstructorHub.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InstructorHub.Application.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace InstructorHub.Infrastructure.Repositories
{
    public class CoursesRepository : ICoursesRepository
    {
        private ApplicationDbContext _db;

        public CoursesRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        #region The CRUD Operations
            public async Task CreateCourseAsync(Course courseData, int instructorId)
            {
                await _db.Courses.AddAsync(courseData);
                await _db.SaveChangesAsync();
            }

            Task<bool> ICoursesRepository.DeleteCourse()
            {
                throw new NotImplementedException();
            }

            Task<List<Course>> ICoursesRepository.GetAllCourses()
            {
                throw new NotImplementedException();
            }

            Task<List<Course>> ICoursesRepository.GetCoursesByInstuctor()
            {
                throw new NotImplementedException();
            }

            Task<Course> ICoursesRepository.UpdateCourseByCourseId(int courseId, int instructorId)
            {
                throw new NotImplementedException();
            }
        #endregion
    }
}

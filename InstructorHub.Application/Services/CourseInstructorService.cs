using InstructorHub.Application.DTOs;
using InstructorHub.Application.Interfaces;
using InstructorHub.Application.Services.ServicesInterfaces;
using InstructorHub.Domain.Entities;
using InstructorHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstructorHub.Application.Services
{
    public class CourseInstructorService : ICoursesInstructorsService
    {
        private readonly ICoursesInstructorsRepository _coursesInstructorsRepository;

        public CourseInstructorService(ICoursesInstructorsRepository coursesInstructorsRepository)
        {
            _coursesInstructorsRepository = coursesInstructorsRepository;
        }
        public async Task<ReponseCourseInstructorData> CreateCourseInstructorAsync(CreateCourseInstructorDto createCourseInstructorDto)
        {
            // check if there is courseInstructor with the same userId, courseId and role
            DataCourseInstructorDto dataCourseInstructorDto = new DataCourseInstructorDto
            {
                CourseId = createCourseInstructorDto.CourseId,
                UserId = createCourseInstructorDto.UserId,
                UserRole = (int)createCourseInstructorDto.UserRole
            };
            // if there is return an Error message
            if (_coursesInstructorsRepository.GetCourseInstructorIdAsync(dataCourseInstructorDto) == null)
            {
                return new ReponseCourseInstructorData
                {
                    CourseInstructor = null,
                    ResponseData = new ResponseData
                    {
                        Message = "CreateCourseInstructor => ther is already a courseInstructor with the same userid, courseid and role",
                        IsSuccess = false
                    }
                };
            }
            // if not then add the courseInstructor to the database
            CourseInstructor courseInstructor = new CourseInstructor
            {
                Course = createCourseInstructorDto.Course,
                CourseId = createCourseInstructorDto.CourseId,
                Instructor = createCourseInstructorDto.Instructor,
                InstructorId = createCourseInstructorDto.UserId,
                CourseRole = (int)createCourseInstructorDto.UserRole
            };
            await _coursesInstructorsRepository.AddCourseInstructorAsync(courseInstructor);
            return new ReponseCourseInstructorData
            {
                CourseInstructor = courseInstructor,
                ResponseData = new ResponseData
                {
                    Message = "The CourseInstructor was added Seccessfully",
                    IsSuccess = true
                }
            };
        }
    }
}

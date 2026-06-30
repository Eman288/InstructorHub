using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InstructorHub.Application.DTOs;
using InstructorHub.Application.Interfaces;
using InstructorHub.Application.Services.ServicesInterfaces;
using InstructorHub.Domain.Entities;
using InstructorHub.Domain.Enums;
using InstructorHub.Infrastructure.Repositories;

namespace InstructorHub.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICoursesRepository _courseRepository;
        private readonly ICoursesInstructorsService _coursesInstructorsService;
        private readonly IUsersRepository _userRepository;

        public CourseService(ICoursesRepository courseRepository, IUsersRepository usersRepository, ICoursesInstructorsService coursesInstructorsRepository)
        {
            _courseRepository = courseRepository;
            _userRepository = usersRepository;
            _coursesInstructorsService = coursesInstructorsRepository;
        }

        public async Task<ResponseCourseDto> CreateCourseAsync(CreateCourseDto courseDto)
        {
            // A madeup user id just until i finish the authorization code
            Guid userId = Guid.Parse("8b7d6c62-78c9-40cb-ae9d-f07b2fb5a80d");

            // check if the user exist in the database
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new ResponseCourseDto
                {
                    id = null,
                    CourseDescription = "",
                    CourseTitle = "",
                    ReturnData = new ResponseData
                    {
                        IsSuccess = false,
                        Message = "CourseService => " +
                        "CreateCourseAsync: The User must be signed in to create the course. there is no user signed in"
                    }
                };

            }
            /*
             * if the user exist:
             * check if there is a course with the same name and IS created by the same user
             */
            var oldCourse = await _courseRepository.GetCourseByTitleAsync(courseDto.CourseTitle, userId);
            if (oldCourse != null)
            {
                return new ResponseCourseDto
                {
                    id = null,
                    CourseDescription = "",
                    CourseTitle = "",
                    ReturnData = new ResponseData
                    {
                        IsSuccess = false,
                        Message = "CourseService => " +
                        "CreateCourseAsync: There is a course created by the same user with the same title already"
                    }
                };
                
            }
            
            // create the course
            var newCourse = new Course
            {
                CourseId = Guid.NewGuid(),
                Title = courseDto.CourseTitle,
                Description = courseDto.CourseDescription,
                CreatedAt = DateTime.UtcNow,
                InstructorId = userId,
                Instructor = user
            };

            // Add the course
            await _courseRepository.AddAsync(newCourse);

            // create the courseInstructor object and add the data THEN create the course and add the courseInstructor to the courseInstructor list in the newCourse
            CreateCourseInstructorDto courseInstructor = new CreateCourseInstructorDto
            {
                Course = newCourse,
                CourseId = newCourse.CourseId,
                Instructor = user,
                UserId = user.UserId,
                UserRole = UserEnums.UserRoles.Instructor
            };

            // add the CourseInstructor to the database
            var response = await _coursesInstructorsService.CreateCourseInstructorAsync(courseInstructor);

            // cheack the response
            if (!response.ResponseData.IsSuccess)
            {
                return new ResponseCourseDto
                {
                    id = newCourse.CourseId,
                    CourseDescription = newCourse.Description,
                    CourseTitle = newCourse.Title,
                    ReturnData = response.ResponseData
                };
            }
            if (response.CourseInstructor == null)
            {
                return new ResponseCourseDto
                {
                    id = newCourse.CourseId,
                    CourseDescription = newCourse.Description,
                    CourseTitle = newCourse.Title,
                    ReturnData = response.ResponseData
                };
            }

            // connect the courseInstructor to the course and the user
            newCourse.CourseInstructors.Add(response.CourseInstructor);
            user.CourseInstructors.Add(response.CourseInstructor);

            // save the changes
            await _courseRepository.SaveChangesAsync();

            // Return with success

            return new ResponseCourseDto
            {
                id = newCourse.CourseId,
                CourseDescription = newCourse.Description,
                CourseTitle = newCourse.Title,
                ReturnData = new ResponseData
                {
                    IsSuccess = true,
                    Message = "CourseService => " +
                        "CreateCourseAsync: The Course Was created successfully"
                }
            };

        }

        public async Task<ResponseData> DeleteCourseAsync(Guid courseId)
        {
            // get the course by the course id
            var course = await _courseRepository.GetCourseByIdAsync(courseId);
            if (course == null)
            {
                return new ResponseData
                {
                    Message = "CourseService => DeleteCourseAsync: there is no course with this id",
                    IsSuccess = false
                };
            }

            // check if the current logged in user is the user that created the course
            Guid userId = Guid.Parse("8b7d6c62-78c9-40cb-ae9d-f07b2fb5a80d"); // just a default user

            if (course.InstructorId !=  userId)
            {
                return new ResponseData()
                {
                    Message = "CourseService => DeleteCourseAsync: You can't delete this course as you don't heve permissions",
                    IsSuccess = false
                };
            }

            // delete the course
            _courseRepository.Delete(course);

            return new ResponseData()
            {
                Message = "CourseService => DeleteCourseAsync: the course was deleted successfully",
                IsSuccess = true
            };
        }

        public async Task<ResponseAllCoursesDto> GetAllCoursesAsync()
        {
            // check if the user has permissions to call it  // not_done

            // get all the courses
            var courses = await _courseRepository.GetAllCoursesAsync();

            return new ResponseAllCoursesDto
            {
                Courses = courses,
                ResponseData = new ResponseData
                {
                    Message = "CourseService => GetAllCoursesAsync: the fetch was complete",
                    IsSuccess = true
                }
            };

        }

    }
}

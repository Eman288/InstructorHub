using InstructorHub.Application.DTOs;
using InstructorHub.Application.Services;
using InstructorHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Instructor_Hub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        #region CRUD Operations
        [HttpPost("CreateCourse")]
        public async Task<IActionResult> CreateCourse(CreateCourseDto courseDto)
        {
            try
            {
                var response = await _courseService.CreateCourseAsync(courseDto);
                if (!response.ReturnData.IsSuccess)
                {
                    return BadRequest(response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeleteCourse/{courseId}")]
        public async Task<IActionResult> DeleteCourse(Guid courseId)
        {
            try
            {
                var respond = await _courseService.DeleteCourseAsync(courseId);

                if (!respond.IsSuccess)
                {
                    return BadRequest(respond.Message);
                }
                return Ok(respond.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAllCourses")]
        public async Task<IActionResult> GetAllCourses()
        {
            try
            {
                var respond = await _courseService.GetAllCoursesAsync();

                if (!respond.ResponseData.IsSuccess)
                {
                    return BadRequest(respond.ResponseData.Message);
                }
                return Ok(respond.Courses);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion



        // GET api/<CoursesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CoursesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<CoursesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        
    }
}

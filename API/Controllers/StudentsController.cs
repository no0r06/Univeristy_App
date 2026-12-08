using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.BLL.Dto;
using UMS.BLL.Services;
using UMS.BLL.ApiResults;
namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            IEnumerable<StudentResponseDto> students;
            try
            {
                var response = await _studentService.GetAllStudents();
                return StatusCode((int)response.Status, response);  
            } catch(Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllStudentByID(int id)
        {
            StudentResponseDto student;
            try
            {
                var response = await _studentService.GetStudentById(id);
                return StatusCode((int)response.Status, response);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> addStudent(StudentRequestDto studentRequestDto)
        {
            StudentResponseDto student;
            try
            {
                var response = await _studentService.AddStudent(studentRequestDto);
                return StatusCode((int)response.Status, response);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}

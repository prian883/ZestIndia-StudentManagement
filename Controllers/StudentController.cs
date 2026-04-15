using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZestIndia.StudentManagement.Models;
using ZestIndia.StudentManagement.Services.Interfaces;

namespace ZestIndia.StudentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllStudents());

        [HttpPost]
        public async Task<IActionResult> Add(Student student)
        {
            await _service.AddStudent(student);
            return Ok("Student Added");
        }

        [HttpPut]
        public async Task<IActionResult> Update(Student student)
        {
            await _service.UpdateStudent(student);
            return Ok("Student Updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteStudent(id);
            return Ok("Student Deleted");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI_v2.Models;
using StudentManagementAPI_v2.Services;

namespace StudentManagementAPI_v2.Controllers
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

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAll();
            return Ok(students);
        }

        // ADD
        [HttpPost]
        public async Task<IActionResult> Add(Student student)
        {
            var result = await _service.Add(student);
            return Ok(result);
        }

        // UPDATE
        [HttpPut]
        public async Task<IActionResult> Update(Student student)
        {
            var result = await _service.Update(student);
            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            return result ? Ok() : NotFound();
        }
    }
}
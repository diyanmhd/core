using anas.Models;
using anas.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace anas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentservice;
        public StudentController(IStudentService studentservice)
        {
            _studentservice = studentservice;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _studentservice.GetAll();
            return Ok(students);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = _studentservice.GetById(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost]
        public IActionResult Add(Student student)
        {
            _studentservice.Add(student);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Student student)
        {
            var existingStudent = _studentservice.GetById(student.Id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            _studentservice.Update(student);
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingStudent = _studentservice.GetById(id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            _studentservice.Delete(id);
            return Ok();
        }
    }
}

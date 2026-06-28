using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentDBContext _context;

        public StudentController(StudentDBContext context)
        {
            _context = context;
        }

        // GET — api/student
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAll()
        {
            return Ok(await _context.Students.ToListAsync());
        }

        // GET — api/student/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound("Student not found!");
            return Ok(student);
        }

        // POST — api/student
        [HttpPost]
        public async Task<ActionResult<Student>> Add(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // PUT — api/student/1
        [HttpPut("{id}")]
        public async Task<ActionResult<Student>> Update(int id, Student updated)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound("Student not found!");
            student.Name = updated.Name;
            student.Age = updated.Age;
            student.Email = updated.Email;
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // DELETE — api/student/1
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound("Student not found!");
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok("Student deleted!");
        }
    }
}
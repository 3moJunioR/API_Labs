using Lab01.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Courses 
        [HttpGet]
        public IActionResult getCourses()
        {
            var courses = _context.Courses.ToList();
            if (courses.Count == 0) return NotFound("Coures is empty");
            else return Ok(courses);
        }
        // GETById: api/Courses/id
        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            var course = _context.Courses.Find(id);

            if (course == null)
            {
                return NotFound(); 
            }

            return Ok(course); 
        }

        // GETByName: api/Courses/name

        [HttpGet("{name:alpha}")]
        public IActionResult courseByName(string name)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Crs_name == name);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course); 
        }

        // DELETE: api/Courses/id
        [HttpDelete("{id}")]
        public IActionResult delCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
            {
                return NotFound("Course not found");
            }
            else
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
                return Ok("Course deleted successfully");

                //  var UpdatedList=_context.Courses.ToList();
                //  return Ok(UpdatedList);
            }

        }
        // put(id, course)
        [HttpPut("{id}")]
        public IActionResult put(int id, Course course)
        {
            if (id != course.ID)
            {
                return BadRequest();
            }
            var existingCourse = _context.Courses.Any(c => c.ID == id);
            if (!existingCourse)
            {
                return NotFound();
            }
            _context.Entry(course).State = EntityState.Modified;
            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "Error updating data");
            }

            return Ok(new { message = "تم بنجاح", data = existingCourse });
        }
        //create course
        [HttpPost]
        public IActionResult post(Course course)
        {
            if (course == null) { return BadRequest(); }
            _context.Courses.Add(course);
            _context.SaveChanges();
            return CreatedAtAction(nameof(getById), new { id = course.ID }, course);
        }
    } 
}
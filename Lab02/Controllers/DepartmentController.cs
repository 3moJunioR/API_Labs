using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly ITIDbContext _context;

        public DepartmentController(ITIDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> GetDepartments()
        {
            var depts = await _context.Departments
                .Select(d => new DepartmentDTO
                {
                    Dept_Id = d.Dept_Id,
                    Dept_Name = d.Dept_Name,
                    StudentsCount = _context.Students.Count(s => s.Dept_Id == d.Dept_Id)
                }).ToListAsync();

            return Ok(depts);
        }
        // GET: api/Department/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetDeptById(int id)
        {
            var dept = await _context.Departments
                .Include(d => d.Students)
                .FirstOrDefaultAsync(d => d.Dept_Id == id);

            if (dept == null)
            {
                return NotFound(new { message = "القسم ده مش موجود يا هبدسة" });
            }

            var dto = new DepartmentDTO
            {
                Dept_Id = dept.Dept_Id,
                Dept_Name = dept.Dept_Name,
                StudentsCount = dept.Students.Count,
                StudentNames = dept.Students.Select(s => s.St_Fname + " " + s.St_Lname).ToList()
            };
            return Ok(dto);
        }
    }
}
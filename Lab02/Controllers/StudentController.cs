using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DTOs;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using AutoMapper;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ITIDbContext _context;
      //  private readonly IMapper _mapper;
        public StudentController(ITIDbContext context)  // ,Mapper mapper)
        {
            _context = context;

           // _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> GetStuds(int page = 1, int pageSize = 10, string search = "")
        {
            var query = _context.Students
                .Include(s => s.Department)
                .Include(s => s.Supervisor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.St_Fname.Contains(search) ||
                                         s.St_Lname.Contains(search) ||
                                         s.St_Address.Contains(search));
            }

                  var totaalCount = await query.CountAsync();
                  var data = await query
               .OrderBy(s => s.St_Id)
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .Select(s => new StudentDTO
         {
             St_Id = s.St_Id,
             FullName = (s.St_Fname ?? "")+" "+(s.St_Lname ?? ""),
             Address = s.St_Address ?? "No Address",
             Age = s.St_Age ?? 0,
             DepartmentName = s.Department!=null?s.Department.Dept_Name:"No Dept",
             SupervisorName = s.Supervisor!=null?s.Supervisor.St_Fname:"  No Super"
         })
         .ToListAsync();
         //   var stdos= _mapper.Map<List<StudentDTO>>(data);
            return Ok(new { TotaalCount = totaalCount, Data = data });
        }
            [HttpGet("{id}")]
        public async Task<ActionResult> StuById(int id)
        {
            var s = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Supervisor)
                .FirstOrDefaultAsync(s => s.St_Id == id);

            if (s == null) return NotFound();

            var dto = new StudentDTO
            {
                St_Id = s.St_Id,
                FullName = (s.St_Fname ?? "") + " " + (s.St_Lname ?? ""),
                Address = s.St_Address,
                Age = s.St_Age,
                DepartmentName = s.Department?.Dept_Name??"Non",
                SupervisorName = s.Supervisor?.St_Fname??"Non"
            };

            return Ok(dto);
        }
        // POST: api/Student
        //[HttpPost]
        //public async Task<ActionResult> AddStudent(StudentDTO stuDto)
        //{
        //    var student = new Student
        //    {
        //        St_Fname = stuDto.FullName.Split(' ')[0],
        //        St_Address = stuDto.Address,
        //        St_Age = stuDto.Age,
        //        Dept_Id = 1
        //    };
        //    _context.Students.Add(student);
        //    await _context.SaveChangesAsync();
        //    return Ok(new { message = "Student added successfully", id = student.St_Id });
        //}
        // DELETE: api/Student/5
        //[HttpDelete("{id}")]
        //public async Task<ActionResult> DeleteStudent(int id)
        //{
        //    var student = await _context.Students.FindAsync(id);
        //    if (student == null) return NotFound();
        //    _context.Students.Remove(student);
        //    await _context.SaveChangesAsync();
        //    return Ok(new { message = "Student deleted" });
        //}
    }
}
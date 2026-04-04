using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using System.Net.Mime;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces(MediaTypeNames.Application.Json)]
    public class StudentController : ControllerBase
    {
        private readonly IUnitOfWork _uniofwork;

        public StudentController(IUnitOfWork uniofwork)
        {
            _uniofwork = uniofwork;
        }

        /// <summary>
        /// Get a paginated list of students with optional search.
        /// </summary>
        /// <param name="page">Page number.</param>
        /// <param name="pageSize">Number of items per page (default is 10).</param>
        /// <param name="search">Search by name or address.</param>
        /// <response code="200">Returns the list of students successfully.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> GetStuds(int page = 1, int pageSize = 10, string search = "")
        {
            var query = _uniofwork.Students.GetQueryable()
                .Include(s => s.Department)
                .Include(s => s.Supervisor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.St_Fname.Contains(search) ||
                                         s.St_Lname.Contains(search) ||
                                         s.St_Address.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderBy(s => s.St_Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentDTO
                {
                    St_Id = s.St_Id,
                    FullName = (s.St_Fname ?? "") + " " + (s.St_Lname ?? ""),
                    Address = s.St_Address ?? "No Address",
                    Age = s.St_Age ?? 0,
                    DepartmentName = s.Department != null ? s.Department.Dept_Name : "No Dept",
                    SupervisorName = s.Supervisor != null ? s.Supervisor.St_Fname : " No Super"
                })
                .ToListAsync();

            return Ok(new { TotalCount = totalCount, Data = data });
        }

        /// <summary>
        /// Get student details by their unique ID.
        /// </summary>
        /// <param name="id">The unique ID of the student.</param>
        /// <response code="200">Returns the student details.</response>
        /// <response code="404">If the student ID is not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentDTO))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> StuById(int id)
        {
            var s = await _uniofwork.Students.GetQueryable()
                .Include(s => s.Department)
                .Include(s => s.Supervisor)
                .FirstOrDefaultAsync(s => s.St_Id == id);

            if (s == null) return NotFound(new { message = "Student not found." });

            var dto = new StudentDTO
            {
                St_Id = s.St_Id,
                FullName = (s.St_Fname ?? "") + " " + (s.St_Lname ?? ""),
                Address = s.St_Address,
                Age = s.St_Age,
                DepartmentName = s.Department?.Dept_Name ?? "Non",
                SupervisorName = s.Supervisor?.St_Fname ?? "Non"
            };

            return Ok(dto);
        }
    }
}
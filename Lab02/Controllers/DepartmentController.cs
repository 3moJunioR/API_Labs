using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Interfaces;
using System.Net.Mime;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces(MediaTypeNames.Application.Json)]
    public class DepartmentController : ControllerBase
    {
        private readonly IUnitOfWork _uniofwork;

        public DepartmentController(IUnitOfWork uniofwork)
        {
            _uniofwork = uniofwork;
        }

        /// <summary>
        /// Get a list of all departments with the total number of students in each.
        /// </summary>
        /// <response code="200">Returns the list of departments successfully.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK,Type=typeof(IEnumerable<DepartmentDTO>))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetDepartments()
        {
            var depts = await _uniofwork.Departments.GetQueryable()
                .Select(d => new DepartmentDTO
                {
                    Dept_Id = d.Dept_Id,
                    Dept_Name = d.Dept_Name,
                    Dept_Desc = d.Dept_Desc,
                    StudentsCount = d.Students.Count
                }).ToListAsync();

            return Ok(depts);
        }

        /// <summary>
        /// Get specific department details and its students by ID.
        /// </summary>
        /// <param name="id">The unique ID of the department.</param>
        /// <response code="200">Returns the department details.</response>
        /// <response code="404">If the department ID was not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DepartmentDTO))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetDeptById(int id)
        {
            var dept = await _uniofwork.Departments.GetQueryable()
                .Include(d => d.Students)
                .FirstOrDefaultAsync(d => d.Dept_Id == id);

            if (dept == null)
            {
                return NotFound(new { message = "Department not found." });
            }

            var dto = new DepartmentDTO
            {
                Dept_Id = dept.Dept_Id,
                Dept_Name = dept.Dept_Name,
                Dept_Desc = dept.Dept_Desc,
                StudentsCount = dept.Students.Count,
                StudentNames = dept.Students.Select(s => (s.St_Fname ?? "") + " " + (s.St_Lname ?? "")).ToList()
            };

            return Ok(dto);
        }
    }
}
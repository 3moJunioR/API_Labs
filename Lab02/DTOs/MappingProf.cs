using AutoMapper;
using WebApplication1.Models;
using WebApplication1.DTOs;
namespace WebApplication1.DTOs
{
    public class MappingProf:Profile
    {
        public MappingProf()
        { 
            CreateMap<Student,StudentDTO>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.St_Fname} {src.St_Lname}"))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Dept_Name))
                .ForMember(dest => dest.SupervisorName, opt => opt.MapFrom(src => src.Supervisor.St_Fname));
            CreateMap<Department, DepartmentDTO>()
                .ForMember(dest => dest.StudentsCount, opt => opt.MapFrom(src => src.Students.Count));

        }
    }
}

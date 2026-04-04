namespace WebApplication1.DTOs
{
    
        public class DepartmentDTO
        {
            public int Dept_Id { get; set; }
            public string Dept_Name { get; set; }
            public string Dept_Desc { get; set; }
            public int StudentsCount { get; set; }
          public List<string> StudentNames { get; set; } 
            = new List<string>();
    }
    
}

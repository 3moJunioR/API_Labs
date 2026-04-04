using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Department
    {
        [Key]
        public int Dept_Id { get; set; }
        [StringLength(50)]
        public string Dept_Name { get; set; }
        [StringLength(100)]
        public string Dept_Desc { get; set; }
        [StringLength(50)]
        public string Dept_Location { get; set; }
        public int? Dept_Manager { get; set; }
        public DateTime? Manager_hiredate { get; set; }
        //nav prob to stus which is related to this dept
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();

    }
}

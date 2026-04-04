using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Student
    {
        [Key]
        public int St_Id { get; set; }

        [StringLength(50)]
        public string St_Fname { get; set; }

        [StringLength(10)]
        public string St_Lname { get; set; }

        [StringLength(100)]
        public string St_Address { get; set; }

        public int? St_Age { get; set; }

        public int? Dept_Id { get; set; }

        public int? St_super { get; set; }
        // Nav prob to dept which is related to this student
        [ForeignKey("Dept_Id")]
        public virtual Department Department { get; set; }

        [ForeignKey("St_super")]
        public virtual Student Supervisor { get; set; }
    }
}

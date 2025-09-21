using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02_of_EfCore.Models
{
    public class Department
    {
        [Key]
        public int ID { get; set; }

        [Required,MaxLength(100)]
        public string Name { get; set; }

        //1:1 Instructor with Depratment "Manage"
        [ForeignKey(nameof(manager))]
        public int Ins_Id { get; set; }

        public Instructor manager { get; set; }

        [Column(TypeName ="date")]
        public DateTime HiringDate { get; set; }

        //1:M Student with Department 

        public ICollection<Student> Students { get; set; }

        //1:M instructor With Department "Belong"
        public ICollection<Instructor>Instructors { get; set; } =new HashSet<Instructor>();



    }
}

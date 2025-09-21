using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02_of_EfCore.Models
{
    //Data Annotation
    [Table("Stud_Course")]
    public class Stud_Course
    {
        [ForeignKey(nameof(Student))]
        public int Stud_ID { get; set; }   
        public Student Student { get; set; }

        [ForeignKey(nameof(Course))]

        public int Course_ID { get; set; }
        public Course Course { get; set; }

        public int Grade { get; set; }

    }
}

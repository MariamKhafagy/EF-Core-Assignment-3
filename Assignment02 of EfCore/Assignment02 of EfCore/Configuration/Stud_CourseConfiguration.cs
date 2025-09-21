using Assignment02_of_EfCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02_of_EfCore.Configuration
{
    public class Stud_CourseConfiguration:IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(EntityTypeBuilder<Stud_Course> SC)
        {
            SC.ToTable("Stud_Course");

            SC.HasKey(sc => new { sc.Stud_ID, sc.Course_ID });

            SC.HasOne(sc => sc.Student)
                .WithMany()
                .HasForeignKey(sc => sc.Stud_ID);

            SC.HasOne(sc => sc.Course)
                .WithMany()
                .HasForeignKey(sc => sc.Course_ID);
        
        
        }

    }
}

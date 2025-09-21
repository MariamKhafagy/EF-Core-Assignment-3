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
    public class Course_InstConfiguration :IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> CI)
        {

            CI.ToTable("Course_Inst");
            CI.HasKey(ci => new { ci.inst_ID, ci.Course_ID });

            CI.HasOne(ci => ci.Instructor)
                .WithMany()
                .HasForeignKey(ci => ci.inst_ID);

            CI.HasOne(ci => ci.Course)
                .WithMany()
                .HasForeignKey(ci => ci.Course_ID);



          
        
        }
    }
}

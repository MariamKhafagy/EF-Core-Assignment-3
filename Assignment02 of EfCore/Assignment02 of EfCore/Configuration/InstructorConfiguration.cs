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
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructor");

          builder.HasOne( i=>i.LearnInDepartment)
                .WithMany( d=>d.Instructors)
                .HasForeignKey( i =>i.Dept_ID)
                .OnDelete(DeleteBehavior.Restrict);
        
        }
    }
}

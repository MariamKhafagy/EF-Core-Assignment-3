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
    public class CourseConfiguration:IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> D)
        {
            D.ToTable("Courses");

            //Primary key
            D.HasKey( c=>c.ID);

            D.Property(c => c.ID)
                .HasColumnName("CourseId")
                .UseIdentityColumn(1, 1);

            //Name Coulmn
            D.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("varchar")
                .HasDefaultValue("Untitled Course");

            // Description Column
            D.Property( c=>c.Description)
                .HasMaxLength(200)
                .HasColumnType("varchar");

            //Top_Id Column
            D.Property(c => c.Top_ID)
                .HasColumnName("TopicId")
                .HasColumnType("int");

            D.HasOne( E=>E.topic)
                .WithMany(d =>d.Courses)
                .HasForeignKey(e => e.Top_ID)
                .OnDelete(DeleteBehavior.NoAction);
        
        }
    }
}

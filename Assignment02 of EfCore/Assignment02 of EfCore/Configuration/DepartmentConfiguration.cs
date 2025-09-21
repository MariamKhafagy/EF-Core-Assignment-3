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
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {
            D.HasOne(E => E.manager)
             .WithOne()
             .HasForeignKey<Department>(d => d.Ins_Id)
             .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

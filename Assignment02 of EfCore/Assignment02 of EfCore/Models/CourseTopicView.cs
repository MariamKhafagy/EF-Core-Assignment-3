using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02_of_EfCore.Models
{
    public class CourseTopicView
    {
        public int CourseId { get; set; }

        public int TopicId { get; set; }
         
        public string TopicName { get; set; }
    }
}

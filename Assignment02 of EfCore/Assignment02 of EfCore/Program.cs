using Assignment02_of_EfCore.Context;

namespace Assignment02_of_EfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITIDbContext context = new ITIDbContext();
            foreach (var item in context.courseTopicViews)
            {
                Console.WriteLine($"{item.CourseId} \n {item.TopicId} \n {item.TopicName}" );
            } 
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignment02_of_EfCore.Migrations
{
    /// <inheritdoc />
    public partial class CourseTopicView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view CourseTopicView
                                      with Encryption
                                      as
                                      select
                                      C.CourseId, 
                                      T.ID AS TopicId, 
                                      T.Name AS TopicName
                                      From Courses C , Topics T
                                      where C.TopicId=T.ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View CourseTopicView");
        }
    }
}

public class AddCourseAccessDto
{
    public int UserId{get;set;}
    public int CourseId{get;set;}
    public DateTime GrantedAt{get;set;}
    public DateTime RevokedAt{get;set;}
    public bool IsActive{get;set;}
}
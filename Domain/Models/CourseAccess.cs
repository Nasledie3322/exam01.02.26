 namespace Domain.Entities;

 public class CourseAccess
{
    public int Id { get; set; }
    public int UserId { get; set; }
  public int CourseId { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public bool IsActive { get; set; }
    public User User { get; set; }
    public Course Course { get; set; }
}
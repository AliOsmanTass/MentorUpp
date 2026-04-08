namespace Domain.DTOs;

public class MentorApplicationStatusDto
{
    public bool HasApplication { get; set; }
    public string ApplicationStatus { get; set; } = "None";
    public bool RequiresRelogin { get; set; }
    public string Message { get; set; } = string.Empty;
}
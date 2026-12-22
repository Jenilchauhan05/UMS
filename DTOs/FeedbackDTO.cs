namespace UMS.DTOs;

public class CreateFeedbackDTO
{
    public string FacultyId { get; set; } = "";
    public string SubjectId { get; set; } = "";
    public string? SemesterId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}

public record FeedbackOptionDTO(string SemesterId, string FacultyId, string FacultyName,
    string SubjectId, string SubjectName);

public record ResponseFeedbackDTO(int FeedbackId, string StudentId, string StudentName,
    string FacultyId, string FacultyName, string SubjectId, string SubjectName, string SemesterId,
    int Rating, string? Comment, DateTimeOffset CreatedAt);

public record FeedbackSummaryDTO(string FacultyId, string FacultyName, string SubjectId, string SubjectName,
    double AverageRating, int Count)
{
    public List<string> Comments { get; set; } = [];
}

namespace AgriOfficerApi.Entities;

public class Recommendation
{
    public int Id { get; set; }
    public int OfficerId { get; set; }
    public int FarmerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
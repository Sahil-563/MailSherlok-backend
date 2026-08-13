namespace MailSherlock.Domain.Entities;

public class BrazeSegment
{
    public int Id { get; set; }

    public string SegmentId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateTime LastSyncedAt { get; set; }
}

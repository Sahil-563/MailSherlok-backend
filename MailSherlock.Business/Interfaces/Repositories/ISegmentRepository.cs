namespace MailSherlock.Business.Interfaces.Repositories;

public interface ISegmentRepository
{
    Task SaveSegmentsMetaDataAsync(List<BrazeSegment> segments);
}

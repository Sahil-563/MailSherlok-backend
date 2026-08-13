namespace MailSherlock.Business.Services;

public class SegmentService(IBrazeClient brazeClient, ISegmentRepository segmentRepository, IUnitOfWork unitOfWork) : ISegmentService
{
    public async Task<List<SegmentResponseDto>> GetSegmentsAsync(CancellationToken ct = default)
    {
        var segments =  await brazeClient.GetSegmentsAsync(ct);

        await AddSegmentMetaData(segments);

        return segments;
    }

    private async Task AddSegmentMetaData(List<SegmentResponseDto> segments)
    {
        var entities = segments.Select(segment => new BrazeSegment
        {
            SegmentId = segment.Id,
            Name = segment.Name,
            LastSyncedAt = DateTime.UtcNow
        }).ToList();

        await unitOfWork.BeginTransactionAsync();
        try
        {
            await segmentRepository.SaveSegmentsMetaDataAsync(entities);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }

    }
}

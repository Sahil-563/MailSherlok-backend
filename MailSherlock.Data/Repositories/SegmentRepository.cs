namespace MailSherlock.Data.Repositories;

public class SegmentRepository(AppDbContext _dbContext) : ISegmentRepository
{
    public async Task SaveSegmentsMetaDataAsync(List<BrazeSegment> segments)
    {

        var brazeSegmentIds = segments.Select(x => x.SegmentId).ToList();

        var existingSegments = await _dbContext.BrazeSegments.AsNoTracking()
                                .Where(x => brazeSegmentIds.Contains(x.SegmentId))
                                .ToDictionaryAsync(x => x.SegmentId);

        var recordsToAdd = new List<BrazeSegment>();
        var recordsToUpdate = new List<BrazeSegment>();

        foreach (var segment in segments)
        {
            if (existingSegments.TryGetValue(segment.SegmentId, out var existing))
            {
                existing.Name = segment.Name;
                existing.LastSyncedAt = segment.LastSyncedAt;

                recordsToUpdate.Add(existing);
            }
            else
            {
                recordsToAdd.Add(segment);
            }
        }

        await _dbContext.BrazeSegments.AddRangeAsync(recordsToAdd);

        _dbContext.BrazeSegments.UpdateRange(recordsToUpdate);
    }
}

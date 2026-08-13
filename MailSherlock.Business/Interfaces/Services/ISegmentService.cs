namespace MailSherlock.Business.Interfaces.Services;

public interface ISegmentService
{
    Task<List<SegmentResponseDto>> GetSegmentsAsync(CancellationToken ct = default);
}

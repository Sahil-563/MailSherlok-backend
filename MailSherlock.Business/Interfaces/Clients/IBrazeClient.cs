using MailSherlock.Business.Dtos;

namespace MailSherlock.Business.Interfaces.Clients;

public interface IBrazeClient
{
    Task<List<SegmentResponseDto>> GetSegmentsAsync(CancellationToken ct = default);
}

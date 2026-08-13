namespace MailSherlock.Infrastructure.Braze;

public class BrazeClient(HttpClient httpClient,
    ILogger<BrazeClient> logger) : IBrazeClient
{

    public async Task<List<SegmentResponseDto>> GetSegmentsAsync(CancellationToken ct = default)
    {
        try
        {
            logger.LogInformation("Fetching segments from Braze.");

            BrazeSegmentListResponseDto response = await httpClient.GetFromJsonAsync<BrazeSegmentListResponseDto>(BrazeEndpointConstants.SegmentsList.Endpoint, ct) 
                                                    ?? new BrazeSegmentListResponseDto();

            List<SegmentResponseDto> segments = response.Segments.Select(res => new SegmentResponseDto
            {
                Id = res.Id,
                Name = res.Name
            }).ToList();

            logger.LogInformation("Successfully fetched {Count} segments from Braze.", segments.Count);

            return segments;
        }

        catch (Exception ex)
        {
            logger.LogError(ex, "Error while fetching segment list from Braze.");

            throw;
        }
    }
}
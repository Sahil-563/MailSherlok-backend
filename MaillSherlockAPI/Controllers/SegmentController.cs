namespace MailSherlock.API.Controllers;

[Route("api")]
[ApiController]
public class SegmentController(ISegmentService segmentService) : ControllerBase
{
    [HttpGet("segments/list")]
    public async Task<IActionResult> GetSegments(CancellationToken ct = default)
    {
        List<SegmentResponseDto> segments = await segmentService.GetSegmentsAsync(ct);
        return Ok(segments);
    }
}

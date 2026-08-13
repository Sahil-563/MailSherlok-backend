using System.Text.Json.Serialization;

namespace MailSherlock.Infrastructure.Dtos;

public class BrazeSegmentDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("analytics_tracking_enabled")]
    public bool AnalyticsTrackingEnabled { get; set; }

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];
}

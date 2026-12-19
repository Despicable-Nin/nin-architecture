namespace espasyo.API.Entities;

public class PrecinctMetadata
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? Population { get; set; }
    public decimal? AreaKm2 { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Description { get; set; }
    public string? ContactInfo { get; set; }

    public PrecinctMetadata() { }
}

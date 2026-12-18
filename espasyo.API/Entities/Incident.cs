namespace espasyo.API.Entities;

public class Incident
{
    public Guid Id { get; private set; }
    public string? CaseId { get; private set; }
    public string? Address { get; private set; }
    public string? SanitizedAddress { get; private set; }
    public string Severity { get; set; } = string.Empty;
    public string CrimeType { get; set; } = string.Empty;
    public string Motive { get; set; } = string.Empty;
    public Guid PrecinctId { get; set; }
    public string? AdditionalInformation { get; set; }
    public string Weather { get; set; } = string.Empty;
    public DateTimeOffset TimeStamp { get; private set; }

    public Precinct? Precinct { get; set; }

    protected Incident() { }

    public Incident(
        string? caseId,
        string? address,
        string severity,
        string crimeType,
        string motive,
        string weather,
        string? additionalInformation,
        DateTimeOffset timeStamp)
    {
        Id = Guid.NewGuid();
        CaseId = caseId;
        Address = address;
        Severity = severity ?? string.Empty;
        CrimeType = crimeType ?? string.Empty;
        Motive = motive ?? string.Empty;
        Weather = weather ?? string.Empty;
        AdditionalInformation = additionalInformation;
        TimeStamp = timeStamp;
    }

    public void ChangeLatLong(double? lat, double? lng)
    {
        // Stored separately — not mapped to DTO
    }

    public void SanitizeAddress(string? newAddress)
    {
        SanitizedAddress = newAddress;
    }
}

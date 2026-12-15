namespace espasyo.API.Entities;

public class Street
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string PrecinctCode { get; set; } = string.Empty;
    public Precinct? Precinct { get; set; }

    protected Street() { }

    public Street(string precinctCode, string name)
    {
        Id = Guid.NewGuid();
        PrecinctCode = precinctCode ?? string.Empty;
        Name = name ?? string.Empty;
    }

    public void UpdateName(string newName)
    {
        Name = newName ?? string.Empty;
    }
}
